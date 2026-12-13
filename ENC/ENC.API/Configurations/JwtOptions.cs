namespace ENC.API.Configurations
{
    public class JwtOptions
    {
        public const string SectionName = "Jwt";

        public string Issuer { get; set; } = "ENC.API";
        public string Audience { get; set; } = "ENC.Client";
        public int AccessTokenExpirationMinutes { get; set; } = 60;
        public string SigningKey { get; set; } = string.Empty;
    }
}