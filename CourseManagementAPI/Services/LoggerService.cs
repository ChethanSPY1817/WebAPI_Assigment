using System.IO;

public class LoggerService : ILoggerService
{
    private readonly string _logFile;
    private readonly object _lock = new();

    public LoggerService(IWebHostEnvironment env)
    {
        var logDir = Path.Combine(env.ContentRootPath, "logs");
        Directory.CreateDirectory(logDir);
        _logFile = Path.Combine(logDir, "api.log");
    }

    public void LogInfo(string message) => WriteLog("INFO", message);
    public void LogError(string message, Exception? ex = null) => WriteLog("ERROR", $"{message} {ex}");

    private void WriteLog(string level, string message)
    {
        lock (_lock)
        {
            File.AppendAllText(_logFile, $"{DateTime.UtcNow:O} [{level}] {message}{Environment.NewLine}");
        }
    }
}
