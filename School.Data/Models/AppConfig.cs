namespace School.Data.Models
{
    public class AppConfig : IAppConfig
    {
        public string AuthAppUrl { get; set; } = string.Empty;
        public string VerifyUrl { get; set; } = string.Empty;
        public string TenantConnectionString { get; set; } = string.Empty;
        public string MasterConnectionString { get; set; } = string.Empty;
        public static string? FilePath { get; set; } = string.Empty;
        public static string? DefaultUserPassword { get; set; } = string.Empty;
    }

    public interface IAppConfig
    {
        public string AuthAppUrl { get; set; }
        public string VerifyUrl { get; set; }
        public string TenantConnectionString { get; set; }
        public string MasterConnectionString { get; set; }
        public static string? FilePath { get; set; }
        public static string? DefaultUserPassword { get; set; }
    }
}
