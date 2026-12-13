namespace ENC.API.Configurations
{
    public class DatabaseInitializationOptions
    {
        public const string SectionName = "DatabaseInitialization";

        public bool Enabled { get; set; } = true;
        public bool CreateDatabaseIfMissing { get; set; } = true;
        public bool InitializeSchema { get; set; } = true;
        public bool ApplyMigrations { get; set; } = true;
        public bool DeployStoredProcedures { get; set; } = true;
        public int CommandTimeoutSeconds { get; set; } = 120;
        public int LockTimeoutSeconds { get; set; } = 60;
    }
}