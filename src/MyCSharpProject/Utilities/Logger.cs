using System;
using System.IO;

namespace MyCSharpProject.Utilities
{
    /// <summary>
    /// Simple logger utility for the application
    /// </summary>
    public class Logger
    {
        private readonly string _logFilePath;
        
        /// <summary>
        /// Initializes a new instance of the Logger class
        /// </summary>
        /// <param name="logFilePath">Path to the log file</param>
        public Logger(string logFilePath = "application.log")
        {
            _logFilePath = logFilePath;
        }
        
        /// <summary>
        /// Logs an information message
        /// </summary>
        /// <param name="message">The message to log</param>
        public void LogInfo(string message)
        {
            Log("INFO", message);
        }
        
        /// <summary>
        /// Logs a warning message
        /// </summary>
        /// <param name="message">The message to log</param>
        public void LogWarning(string message)
        {
            Log("WARNING", message);
        }
        
        /// <summary>
        /// Logs an error message
        /// </summary>
        /// <param name="message">The message to log</param>
        public void LogError(string message)
        {
            Log("ERROR", message);
        }
        
        /// <summary>
        /// Logs an error message with exception details
        /// </summary>
        /// <param name="message">The message to log</param>
        /// <param name="exception">The exception to log</param>
        public void LogError(string message, Exception exception)
        {
            Log("ERROR", $"{message} - Exception: {exception.Message}");
        }
        
        /// <summary>
        /// Logs a debug message
        /// </summary>
        /// <param name="message">The message to log</param>
        public void LogDebug(string message)
        {
            Log("DEBUG", message);
        }
        
        /// <summary>
        /// Internal logging method
        /// </summary>
        /// <param name="level">Log level</param>
        /// <param name="message">Message to log</param>
        private void Log(string level, string message)
        {
            try
            {
                var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
                
                // Write to console
                Console.WriteLine(logEntry);
                
                // Write to file
                File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write log: {ex.Message}");
            }
        }
    }
}
