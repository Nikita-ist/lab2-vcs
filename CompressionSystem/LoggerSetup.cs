using Serilog;
using Serilog.Events;

namespace CompressionSystem;

/// <summary>Настройка логирования: консоль (INFO и выше) и файл (DEBUG и выше).</summary>
public static class LoggerSetup
{
    private const string ConsoleTemplate = "{Timestamp:HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}";
    private const string FileTemplate = "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}";
    private const long MaxFileSizeBytes = 10L * 1024 * 1024;
    private const int RetainedFiles = 7;

    /// <summary>Создаёт и устанавливает глобальный логгер Serilog.</summary>
    public static void Configure()
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Console(
                restrictedToMinimumLevel: LogEventLevel.Information,
                outputTemplate: ConsoleTemplate)
            .WriteTo.File(
                "logs/app-.log",
                restrictedToMinimumLevel: LogEventLevel.Debug,
                outputTemplate: FileTemplate,
                rollingInterval: RollingInterval.Day,
                fileSizeLimitBytes: MaxFileSizeBytes,
                rollOnFileSizeLimit: true,
                retainedFileCountLimit: RetainedFiles)
            .CreateLogger();

        Log.Information("Логирование настроено");
    }
}
