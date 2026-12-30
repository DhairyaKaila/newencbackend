using MySqlConnector;

namespace ENC.API.Data
{
    /// <summary>
    /// Helpers for business errors raised by MySQL stored procedures.
    /// Procedures signal errors as: SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|message'.
    /// MySQL reports these as error number 1644 with the ENC error code embedded in the message.
    /// </summary>
    public static class EncDbErrors
    {
        private const int SignalErrorNumber = 1644;

        public static bool IsBusinessError(MySqlException ex)
        {
            return ex.Number == SignalErrorNumber && TryGetCode(ex.Message, out _);
        }

        public static bool HasCode(MySqlException ex, int code)
        {
            return IsBusinessError(ex) && TryGetCode(ex.Message, out var c) && c == code;
        }

        public static bool InRange(MySqlException ex, int min, int max)
        {
            return IsBusinessError(ex) && TryGetCode(ex.Message, out var c) && c >= min && c <= max;
        }

        public static bool TryGetCode(string? message, out int code)
        {
            code = 0;
            if (string.IsNullOrEmpty(message))
            {
                return false;
            }

            var span = message.AsSpan().TrimStart();
            for (var start = 0; start < span.Length; start++)
            {
                if (!char.IsDigit(span[start]))
                {
                    continue;
                }

                var digits = 0;
                while (start + digits < span.Length && char.IsDigit(span[start + digits]))
                {
                    digits++;
                }

                if (digits > 0 && start + digits < span.Length && span[start + digits] == '|'
                    && int.TryParse(span.Slice(start, digits), out code))
                {
                    return true;
                }

                start += digits;
            }

            code = 0;
            return false;
        }

        /// <summary>Returns the message text without the leading 'NNNNN|' error-code prefix.</summary>
        public static string GetMessage(MySqlException ex)
        {
            var message = ex.Message ?? string.Empty;
            if (TryGetCode(message, out _))
            {
                var separatorIndex = message.IndexOf('|');
                if (separatorIndex >= 0 && separatorIndex + 1 < message.Length)
                {
                    return message[(separatorIndex + 1)..].Trim();
                }
            }

            return message;
        }
    }
}
