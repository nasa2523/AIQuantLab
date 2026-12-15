using System.Text;
using System.Text.Json;
using AIQuantLab.Core;

namespace AIQuantLab.Infrastructure;

public sealed class LocalWorkspace : IWorkspace
{
    private readonly string _root;

    public LocalWorkspace(string root)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);

        _root = Path.GetFullPath(root);
    }

    public WorkspaceSession Open()
    {
        var dataDirectory = Path.Combine(_root, "data");
        var logDirectory = Path.Combine(_root, "logs");
        var configDirectory = Path.Combine(_root, "config");
        var backupDirectory = Path.Combine(_root, "backups");

        Directory.CreateDirectory(dataDirectory);
        Directory.CreateDirectory(logDirectory);
        Directory.CreateDirectory(configDirectory);
        Directory.CreateDirectory(backupDirectory);

        var configFile = Path.Combine(
            configDirectory,
            "appsettings.json"
        );

        if (!File.Exists(configFile))
        {
            using var stream = new FileStream(
                configFile,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None
            );

            JsonSerializer.Serialize(
                stream,
                new WorkspaceSettings("zh-CN"),
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }
            );
        }

        WorkspaceSettings? settings;

        try
        {
            settings = JsonSerializer.Deserialize<WorkspaceSettings>(
                File.ReadAllText(configFile)
            );
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException(
                "The configuration file contains invalid JSON.",
                exception
            );
        }

        if (settings?.Language is not ("zh-CN" or "en-US"))
        {
            throw new InvalidDataException(
                "Unsupported or missing language setting."
            );
        }

        var session = new WorkspaceSession(
            _root,
            dataDirectory,
            logDirectory,
            configFile,
            settings.Language,
            DateTimeOffset.UtcNow
        );

        AppendEvent(
            new
            {
                TimestampUtc = session.StartedAtUtc,
                Event = "WorkspaceOpened",
                Language = session.Language
            }
        );

        return session;
    }

    public void RecordFailure(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        Directory.CreateDirectory(
            Path.Combine(_root, "logs")
        );

        AppendEvent(
            new
            {
                TimestampUtc = DateTimeOffset.UtcNow,
                Event = "ApplicationError",
                ExceptionType = exception.GetType().FullName,
                ErrorCode = exception.HResult,
                StackTrace = exception.StackTrace
            }
        );
    }

    private void AppendEvent(object entry)
    {
        var logFile = Path.Combine(
            _root,
            "logs",
            $"{DateTime.UtcNow:yyyyMMdd}.jsonl"
        );

        var content = JsonSerializer.Serialize(entry);

        File.AppendAllText(
            logFile,
            content + Environment.NewLine,
            new UTF8Encoding(false)
        );
    }
}
