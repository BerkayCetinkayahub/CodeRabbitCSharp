using System.ComponentModel.DataAnnotations;

namespace MyCSharpProject.Configuration
{
    /// <summary>
    /// Application configuration settings
    /// </summary>
    public class AppSettings
    {
        /// <summary>
        /// Gets or sets the application name
        /// </summary>
        [Required]
        public string ApplicationName { get; set; } = "MyCSharpProject";

        /// <summary>
        /// Gets or sets the application version
        /// </summary>
        [Required]
        public string Version { get; set; } = "1.0.0";

        /// <summary>
        /// Gets or sets the maximum number of examples allowed
        /// </summary>
        [Range(1, 1000)]
        public int MaxExamples { get; set; } = 100;

        /// <summary>
        /// Gets or sets the cache timeout in minutes
        /// </summary>
        [Range(1, 1440)]
        public int CacheTimeoutMinutes { get; set; } = 30;

        /// <summary>
        /// Gets or sets whether logging is enabled
        /// </summary>
        public bool EnableLogging { get; set; } = true;

        /// <summary>
        /// Gets or sets the log level
        /// </summary>
        public string LogLevel { get; set; } = "Information";

        /// <summary>
        /// Gets or sets whether detailed error messages should be shown
        /// </summary>
        public bool ShowDetailedErrors { get; set; } = false;

        /// <summary>
        /// Gets or sets the database connection string
        /// </summary>
        public string? DatabaseConnectionString { get; set; }

        /// <summary>
        /// Gets or sets the API rate limiting settings
        /// </summary>
        public RateLimitSettings RateLimit { get; set; } = new();

        /// <summary>
        /// Validates the configuration settings
        /// </summary>
        /// <returns>True if valid, false otherwise</returns>
        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(ApplicationName) &&
                   !string.IsNullOrWhiteSpace(Version) &&
                   MaxExamples > 0 &&
                   MaxExamples <= 1000 &&
                   CacheTimeoutMinutes > 0 &&
                   CacheTimeoutMinutes <= 1440;
        }
    }

    /// <summary>
    /// Rate limiting configuration settings
    /// </summary>
    public class RateLimitSettings
    {
        /// <summary>
        /// Gets or sets whether rate limiting is enabled
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Gets or sets the maximum requests per minute
        /// </summary>
        [Range(1, 10000)]
        public int RequestsPerMinute { get; set; } = 100;

        /// <summary>
        /// Gets or sets the maximum requests per hour
        /// </summary>
        [Range(1, 100000)]
        public int RequestsPerHour { get; set; } = 1000;

        /// <summary>
        /// Gets or sets the burst limit
        /// </summary>
        [Range(1, 1000)]
        public int BurstLimit { get; set; } = 20;
    }
}
