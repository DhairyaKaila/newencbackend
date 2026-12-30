using System.Text;

namespace ENC.API.Data
{
    /// <summary>
    /// Splits a MySQL script into individual statements so each can be executed
    /// as its own command. Understands stored program bodies (BEGIN...END),
    /// strings, quoted identifiers, comments and DELIMITER directives.
    /// DELIMITER lines are consumed but never emitted as SQL.
    /// </summary>
    public static class SqlScriptSplitter
    {
        private static readonly HashSet<string> CompoundEndKeywords = new(StringComparer.Ordinal)
        {
            "IF", "WHILE", "LOOP", "REPEAT"
        };

        public static IReadOnlyList<string> Split(string script)
        {
            var statements = new List<string>();
            if (string.IsNullOrWhiteSpace(script))
            {
                return statements;
            }

            var current = new StringBuilder();
            var stack = new List<string>(); // "BEGIN" or "CASE"
            var delimiter = ";";
            var inRoutine = false;
            var createPending = false;
            var pendingEnd = false; // saw END; waiting for next word to decide if it pops the stack

            var i = 0;
            var n = script.Length;

            while (i < n)
            {
                var c = script[i];

                // ---- DELIMITER directive (only at start of a line) ----
                if ((i == 0 || script[i - 1] == '\n') && IsDelimiterDirective(script, i, out var newDelimiter, out var directiveEnd))
                {
                    delimiter = newDelimiter;
                    i = directiveEnd;
                    continue;
                }

                // ---- comments ----
                if (c == '-' && i + 1 < n && script[i + 1] == '-' && (i + 2 >= n || char.IsWhiteSpace(script[i + 2]) || script[i + 2] == '\n'))
                {
                    while (i < n && script[i] != '\n') { current.Append(script[i]); i++; }
                    continue;
                }
                if (c == '#')
                {
                    while (i < n && script[i] != '\n') { current.Append(script[i]); i++; }
                    continue;
                }
                if (c == '/' && i + 1 < n && script[i + 1] == '*')
                {
                    var end = script.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    end = end < 0 ? n : end + 2;
                    current.Append(script, i, end - i);
                    i = end;
                    continue;
                }

                // ---- strings / quoted identifiers ----
                if (c == '\'' || c == '"' || c == '`')
                {
                    var quote = c;
                    current.Append(c);
                    i++;
                    while (i < n)
                    {
                        var q = script[i];
                        current.Append(q);
                        i++;
                        if (q == '\\' && quote != '`' && i < n)
                        {
                            current.Append(script[i]);
                            i++;
                            continue;
                        }
                        if (q == quote)
                        {
                            if (i < n && script[i] == quote) // doubled-quote escape
                            {
                                current.Append(script[i]);
                                i++;
                                continue;
                            }
                            break;
                        }
                    }
                    continue;
                }

                // ---- pending END resolution ----
                // END was seen; the next word decides: IF/WHILE/LOOP/REPEAT means a
                // compound close (never pushed), CASE means END CASE (pop CASE),
                // anything else means a bare END that pops BEGIN/CASE-expression.
                if (pendingEnd && (char.IsLetter(c) || c == '_'))
                {
                    var start = i;
                    while (i < n && (char.IsLetterOrDigit(script[i]) || script[i] == '_' || script[i] == '$'))
                    {
                        i++;
                    }
                    var word = script.Substring(start, i - start);
                    current.Append(word);
                    var upper = word.ToUpperInvariant();

                    if (CompoundEndKeywords.Contains(upper))
                    {
                        // END IF / END WHILE / ... — compound close, nothing was pushed
                    }
                    else if (upper == "CASE" && stack.Count > 0 && stack[^1] == "CASE")
                    {
                        stack.RemoveAt(stack.Count - 1); // END CASE
                    }
                    else
                    {
                        Pop(stack); // bare END
                    }
                    pendingEnd = false;
                    continue;
                }
                if (pendingEnd && !char.IsWhiteSpace(c))
                {
                    // Non-word char after END (e.g. ';', ')', ',') => bare END
                    Pop(stack);
                    pendingEnd = false;
                    // fall through and process this char normally
                }

                // ---- identifier / keyword tracking ----
                if (char.IsLetter(c) || c == '_')
                {
                    var start = i;
                    while (i < n && (char.IsLetterOrDigit(script[i]) || script[i] == '_' || script[i] == '$'))
                    {
                        i++;
                    }
                    var word = script.Substring(start, i - start);
                    current.Append(word);
                    var upper = word.ToUpperInvariant();

                    if (upper == "CREATE")
                    {
                        createPending = true;
                    }
                    else if (createPending && (upper == "PROCEDURE" || upper == "FUNCTION" || upper == "TRIGGER" || upper == "EVENT"))
                    {
                        inRoutine = true;
                        createPending = false;
                    }
                    else if (upper == "BEGIN" && (inRoutine || stack.Count > 0))
                    {
                        stack.Add("BEGIN");
                    }
                    else if (upper == "CASE")
                    {
                        stack.Add("CASE");
                    }
                    else if (upper == "END")
                    {
                        pendingEnd = true;
                    }
                    continue;
                }

                // ---- statement delimiter ----
                if (stack.Count == 0 && delimiter.Length > 0 && i + delimiter.Length <= n
                    && string.CompareOrdinal(script, i, delimiter, 0, delimiter.Length) == 0)
                {
                    FlushStatement(current, statements);
                    i += delimiter.Length;
                    inRoutine = false;
                    createPending = false;
                    pendingEnd = false;
                    continue;
                }

                current.Append(c);
                i++;
            }

            // Trailing END with nothing after it => bare END
            if (pendingEnd)
            {
                Pop(stack);
            }
            FlushStatement(current, statements);
            return statements;
        }

        private static void Pop(List<string> stack)
        {
            if (stack.Count > 0)
            {
                stack.RemoveAt(stack.Count - 1);
            }
        }

        private static bool IsDelimiterDirective(string script, int i, out string delimiter, out int endIndex)
        {
            delimiter = ";";
            endIndex = i;
            const string keyword = "DELIMITER";
            if (i + keyword.Length > script.Length)
            {
                return false;
            }
            if (string.Compare(script, i, keyword, 0, keyword.Length, StringComparison.OrdinalIgnoreCase) != 0)
            {
                return false;
            }
            var j = i + keyword.Length;
            if (j < script.Length && (char.IsLetterOrDigit(script[j]) || script[j] == '_'))
            {
                return false; // e.g. DELIMITERX
            }
            var lineEnd = script.IndexOf('\n', j);
            if (lineEnd < 0) lineEnd = script.Length;
            var rest = script.Substring(j, lineEnd - j).Trim();
            if (rest.Length > 0)
            {
                delimiter = rest;
            }
            endIndex = lineEnd < script.Length ? lineEnd + 1 : lineEnd;
            return true;
        }

        private static void FlushStatement(StringBuilder current, List<string> statements)
        {
            var text = current.ToString();
            current.Clear();
            if (HasExecutableContent(text))
            {
                statements.Add(text.Trim());
            }
        }

        private static bool HasExecutableContent(string sql)
        {
            // Strip comments and whitespace; anything left means real SQL.
            var i = 0;
            while (i < sql.Length)
            {
                var c = sql[i];
                if (c == '-' && i + 1 < sql.Length && sql[i + 1] == '-')
                {
                    while (i < sql.Length && sql[i] != '\n') i++;
                    continue;
                }
                if (c == '#')
                {
                    while (i < sql.Length && sql[i] != '\n') i++;
                    continue;
                }
                if (c == '/' && i + 1 < sql.Length && sql[i + 1] == '*')
                {
                    var end = sql.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    i = end < 0 ? sql.Length : end + 2;
                    continue;
                }
                if (!char.IsWhiteSpace(c))
                {
                    return true;
                }
                i++;
            }
            return false;
        }
    }
}
