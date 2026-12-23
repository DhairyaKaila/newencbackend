using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ENC.API.Configurations;
using ENC.API.Interfaces.Data;

namespace ENC.API.Data.Initialization
{
    public class StoredProcedureDeploymentService : IStoredProcedureDeploymentService
    {
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ILogger<StoredProcedureDeploymentService> _logger;
        private readonly DatabaseInitializationOptions _options;
        private readonly string _storedProceduresPath;
        private readonly IWebHostEnvironment _environment;

        // Expected stored procedure names for verification
        private static readonly string[] ExpectedStoredProcedures = new[]
        {
            // Construction Site (5)
            "SP_MST_ConstructionSite_Insert",
            "SP_MST_ConstructionSite_Update",
            "SP_MST_ConstructionSite_Delete",
            "SP_MST_ConstructionSite_SelectAll_WithLimit",
            "SP_MST_ConstructionSite_Search_WithLimit",
            
            // Material (6)
            "SP_MST_Material_Insert",
            "SP_MST_Material_Update",
            "SP_MST_Material_Delete",
            "SP_MST_Material_SelectAll_WithLimit",
            "SP_MST_Material_Search_WithLimit",
            "SP_MST_Material_SelectList_WithLimit",
            
            // Unit (6)
            "SP_MST_Unit_Insert",
            "SP_MST_Unit_Update",
            "SP_MST_Unit_Delete",
            "SP_MST_Unit_SelectAll_WithLimit",
            "SP_MST_Unit_Search_WithLimit",
            "SP_MST_Unit_SelectList_WithLimit",
            
            // Vendor (6)
            "SP_MST_Vendor_Insert",
            "SP_MST_Vendor_Update",
            "SP_MST_Vendor_Delete",
            "SP_MST_Vendor_SelectAll_WithLimit",
            "SP_MST_Vendor_Search_WithLimit",
            "SP_MST_Vendor_SelectList_WithLimit",
            
            // Material Receipt (6)
            "SP_OPE_MaterialReceipt_Insert",
            "SP_OPE_MaterialReceipt_Update",
            "SP_OPE_MaterialReceipt_Delete",
            "SP_OPE_MaterialReceipt_SelectAll_WithLimit",
            "SP_OPE_MaterialReceipt_Search_WithLimit",
            "SP_OPE_MaterialReceipt_SelectById",
            "SP_OPE_MaterialReceipt_SelectByIds",

            // Analysis (3)
            "SP_analysis_sitetotal",
            "SP_analysis_sitevendortotal",
            "SP_analysis_vendorwise",
            
            // User Authentication (3)
            "SP_SEC_User_Insert",
            "SP_SEC_User_Login",
            "SP_SEC_User_SelectByUsername"
        };

        public StoredProcedureDeploymentService(
            IDbConnectionFactory connectionFactory,
            ILogger<StoredProcedureDeploymentService> logger,
            IOptions<DatabaseInitializationOptions> options,
            IWebHostEnvironment environment)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
            _environment = environment ?? throw new ArgumentNullException(nameof(environment));
            _storedProceduresPath = Path.Combine(_environment.ContentRootPath, "Database", "StoredProcedures");
        }

        public async Task DeployAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Starting stored procedure deployment");

            // Discover all SQL files
            var sqlFiles = DiscoverSqlFiles();
            _logger.LogInformation("Found {Count} stored procedure SQL files", sqlFiles.Count);

            if (sqlFiles.Count == 0)
            {
                _logger.LogWarning("No stored procedure SQL files found");
                return;
            }

            // Verify expected count
            if (sqlFiles.Count != ExpectedStoredProcedures.Length)
            {
                _logger.LogWarning("Expected {Expected} stored procedure files but found {Actual}. " +
                    "This may indicate missing or extra files.", 
                    ExpectedStoredProcedures.Length, sqlFiles.Count);
            }

            // Validate each file
            foreach (var file in sqlFiles)
            {
                await ValidateSqlFileAsync(file, cancellationToken);
            }

            // Deploy each stored procedure
            var deployedCount = 0;
            foreach (var file in sqlFiles)
            {
                await DeploySingleProcedureAsync(file, cancellationToken);
                deployedCount++;
            }

            _logger.LogInformation("Deployed {Count} stored procedures", deployedCount);

            // Verify deployment
            await VerifyDeploymentAsync(cancellationToken);
        }

        private List<string> DiscoverSqlFiles()
        {
            if (!Directory.Exists(_storedProceduresPath))
            {
                _logger.LogWarning("Stored procedures directory not found: {Path}", _storedProceduresPath);
                return new List<string>();
            }

            var files = Directory.GetFiles(_storedProceduresPath, "*.sql", SearchOption.AllDirectories)
                .OrderBy(f => Path.GetFileName(f))
                .ToList();

            return files;
        }

        private async Task ValidateSqlFileAsync(string filePath, CancellationToken cancellationToken)
        {
            var content = await File.ReadAllTextAsync(filePath, cancellationToken);
            var fileName = Path.GetFileName(filePath);

            // Check for CREATE OR ALTER PROCEDURE
            if (!content.Contains("CREATE OR ALTER PROCEDURE", StringComparison.OrdinalIgnoreCase) &&
                !content.Contains("CREATE PROCEDURE", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("File {FileName} does not contain CREATE PROCEDURE statement", fileName);
            }

            // Check for unexpected GO statements (should be handled by executor)
            var goCount = Regex.Matches(content, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase).Count;
            if (goCount > 0)
            {
                _logger.LogDebug("File {FileName} contains {Count} GO statements (will be split during execution)", fileName, goCount);
            }

            // Check for USE statements
            if (content.Contains("USE ", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("File {FileName} contains USE statement - this may cause issues", fileName);
            }

            // Verify exactly one procedure definition
            var createMatches = Regex.Matches(content, @"CREATE\s+(OR\s+ALTER\s+)?PROCEDURE", RegexOptions.IgnoreCase);
            if (createMatches.Count != 1)
            {
                _logger.LogWarning("File {FileName} contains {Count} CREATE PROCEDURE statements (expected 1)", fileName, createMatches.Count);
            }

            // Extract procedure name for verification
            var procNameMatch = Regex.Match(content, @"CREATE\s+(?:OR\s+ALTER\s+)?PROCEDURE\s+(\[?\w+\]?\.)?\[?(\w+)\]?", RegexOptions.IgnoreCase);
            if (procNameMatch.Success)
            {
                var procName = procNameMatch.Groups[2].Value;
                if (!ExpectedStoredProcedures.Contains(procName))
                {
                    _logger.LogWarning("File {FileName} contains unexpected procedure name: {ProcName}", fileName, procName);
                }
            }
        }

        private async Task DeploySingleProcedureAsync(string filePath, CancellationToken cancellationToken)
        {
            var content = await File.ReadAllTextAsync(filePath, cancellationToken);
            var fileName = Path.GetFileName(filePath);

            _logger.LogDebug("Deploying stored procedure from: {FileName}", fileName);

            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            // Split by GO and execute each batch
            var batches = SplitScriptByGo(content);

            foreach (var batch in batches)
            {
                if (string.IsNullOrWhiteSpace(batch))
                {
                    continue;
                }

                using var command = new SqlCommand(batch, sqlConnection);
                command.CommandType = CommandType.Text;
                command.CommandTimeout = 120;

                try
                {
                    await command.ExecuteNonQueryAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to deploy stored procedure from {FileName}: {Error}", fileName, ex.Message);
                    throw;
                }
            }

            _logger.LogDebug("Successfully deployed: {FileName}", fileName);
        }

        private async Task VerifyDeploymentAsync(CancellationToken cancellationToken)
        {
            _logger.LogDebug("Verifying stored procedure deployment");

            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            var missingProcedures = new List<string>();

            foreach (var expectedProc in ExpectedStoredProcedures)
            {
                var checkScript = @"
                    SELECT COUNT(*) FROM INFORMATION_SCHEMA.ROUTINES
                    WHERE ROUTINE_SCHEMA = 'dbo' 
                    AND ROUTINE_NAME = @ProcName
                    AND ROUTINE_TYPE = 'PROCEDURE'";

                using var command = new SqlCommand(checkScript, sqlConnection);
                command.CommandType = CommandType.Text;
                command.Parameters.AddWithValue("@ProcName", expectedProc);

                try
                {
                    var result = await command.ExecuteScalarAsync(cancellationToken);
                    if (result is int count && count == 0)
                    {
                        missingProcedures.Add(expectedProc);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to verify stored procedure {ProcName}", expectedProc);
                    throw;
                }
            }

            if (missingProcedures.Count > 0)
            {
                _logger.LogError("Missing {Count} stored procedures after deployment: {Procedures}", 
                    missingProcedures.Count, string.Join(", ", missingProcedures));
                throw new InvalidOperationException(
                    $"Stored procedure deployment incomplete. Missing: {string.Join(", ", missingProcedures)}");
            }

            _logger.LogInformation("All {Count} expected stored procedures verified successfully", ExpectedStoredProcedures.Length);
        }

        private static List<string> SplitScriptByGo(string script)
        {
            var batches = new List<string>();
            var lines = script.Split(new[] { '\r', '\n' }, StringSplitOptions.None);
            var currentBatch = new List<string>();

            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (string.Equals(trimmed, "GO", StringComparison.OrdinalIgnoreCase))
                {
                    if (currentBatch.Count > 0)
                    {
                        batches.Add(string.Join("\n", currentBatch));
                        currentBatch.Clear();
                    }
                }
                else
                {
                    currentBatch.Add(line);
                }
            }

            if (currentBatch.Count > 0)
            {
                batches.Add(string.Join("\n", currentBatch));
            }

            return batches;
        }
    }
}