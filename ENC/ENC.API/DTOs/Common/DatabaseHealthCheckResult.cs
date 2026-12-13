namespace ENC.API.DTOs.Common
{
    public class DatabaseHealthCheckResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Database { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ExpectedTables { get; set; }
        public int AvailableTables { get; set; }
        public List<string>? MissingTables { get; set; }
        public int ExpectedStoredProcedures { get; set; }
        public int AvailableStoredProcedures { get; set; }
        public int ExpectedMigrations { get; set; }
        public int AppliedMigrations { get; set; }
        public string InitializationStatus { get; set; } = string.Empty;
    }
}