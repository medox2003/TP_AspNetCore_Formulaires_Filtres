using TP_AspNetCore_Formulaires_Filtres.Models;

namespace TP_AspNetCore_Formulaires_Filtres.Services
{
    public interface ILoggerService
    {
        void Log(LogEntry logEntry);
    }

    public class FileLoggerService : ILoggerService
    {
        private readonly IWebHostEnvironment _env;
        private readonly object _lock = new object();

        public FileLoggerService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public void Log(LogEntry logEntry)
        {
            var logDirectory = Path.Combine(_env.ContentRootPath, "wwwroot", "logs");
            var logFilePath = Path.Combine(logDirectory, $"app_{DateTime.Now:yyyyMMdd}.log");

            // Créer le répertoire s'il n'existe pas
            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            var logMessage = $"{logEntry.Timestamp:yyyy-MM-dd HH:mm:ss} - " +
                            $"{logEntry.UserLogin} - " +
                            $"{logEntry.ControllerName} - " +
                            $"{logEntry.ActionName}";

            // Thread-safe file writing
            lock (_lock)
            {
                File.AppendAllText(logFilePath, logMessage + Environment.NewLine);
            }
        }
    }
}