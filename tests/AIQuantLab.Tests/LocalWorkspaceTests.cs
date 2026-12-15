using System.Text.Json;
using AIQuantLab.Infrastructure;
using Xunit;

namespace AIQuantLab.Tests;

public sealed class LocalWorkspaceTests : IDisposable
{
    private readonly string _root =
        Directory.CreateTempSubdirectory(
            "AIQuantLab-Tests-"
        ).FullName;

    [Fact]
    public void Open_CreatesRequiredDirectories()
    {
        var workspace = new LocalWorkspace(_root);

        var session = workspace.Open();

        Assert.True(Directory.Exists(session.DataDirectory));
        Assert.True(Directory.Exists(session.LogDirectory));
        Assert.True(File.Exists(session.ConfigFile));

        Assert.True(
            Directory.Exists(
                Path.Combine(_root, "backups")
            )
        );
    }

    [Fact]
    public void Open_UsesDefaultChineseLanguage()
    {
        var session = new LocalWorkspace(_root).Open();

        Assert.Equal("zh-CN", session.Language);
    }

    [Fact]
    public void Open_PreservesExistingConfiguration()
    {
        var workspace = new LocalWorkspace(_root);
        var initial = workspace.Open();

        const string config =
            """{"Language":"en-US","UserSetting":123}""";

        File.WriteAllText(initial.ConfigFile, config);

        var second = workspace.Open();

        Assert.Equal("en-US", second.Language);

        Assert.Equal(
            config,
            File.ReadAllText(initial.ConfigFile)
        );
    }

    [Fact]
    public void Open_RejectsInvalidJsonWithoutOverwritingIt()
    {
        var workspace = new LocalWorkspace(_root);
        var session = workspace.Open();

        const string invalidJson = "{broken";

        File.WriteAllText(
            session.ConfigFile,
            invalidJson
        );

        Assert.Throws<InvalidDataException>(() =>
        {
            workspace.Open();
        });

        Assert.Equal(
            invalidJson,
            File.ReadAllText(session.ConfigFile)
        );
    }

    [Fact]
    public void Open_RejectsUnsupportedLanguage()
    {
        var workspace = new LocalWorkspace(_root);
        var session = workspace.Open();

        File.WriteAllText(
            session.ConfigFile,
            """{"Language":"unsupported"}"""
        );

        Assert.Throws<InvalidDataException>(() =>
        {
            workspace.Open();
        });
    }

    [Fact]
    public void Open_WritesStructuredStartupLog()
    {
        var workspace = new LocalWorkspace(_root);
        var session = workspace.Open();

        var logFile = Assert.Single(
            Directory.GetFiles(
                session.LogDirectory,
                "*.jsonl"
            )
        );

        var line = Assert.Single(
            File.ReadAllLines(logFile)
        );

        using var document = JsonDocument.Parse(line);

        Assert.Equal(
            "WorkspaceOpened",
            document.RootElement.GetProperty("Event").GetString()
        );

        Assert.Equal(
            session.StartedAtUtc,
            document.RootElement
                .GetProperty("TimestampUtc")
                .GetDateTimeOffset()
        );
    }

    [Fact]
    public void RecordFailure_DoesNotWriteExceptionMessage()
    {
        var workspace = new LocalWorkspace(_root);
        var session = workspace.Open();

        const string sensitiveTestValue =
            "TEST_ONLY_PRIVATE_VALUE_12345";

        workspace.RecordFailure(
            new InvalidOperationException(
                sensitiveTestValue
            )
        );

        var contents = Directory
            .GetFiles(session.LogDirectory, "*.jsonl")
            .Select(File.ReadAllText);

        var combined = string.Join(
            Environment.NewLine,
            contents
        );

        Assert.DoesNotContain(
            sensitiveTestValue,
            combined
        );

        Assert.Contains(
            "ApplicationError",
            combined
        );
    }

    [Fact]
    public void Open_AppendsEventsAcrossMultipleStarts()
    {
        var workspace = new LocalWorkspace(_root);

        var session = workspace.Open();

        workspace.Open();

        var lines = Directory
            .GetFiles(session.LogDirectory, "*.jsonl")
            .SelectMany(File.ReadAllLines)
            .ToArray();

        Assert.Equal(2, lines.Length);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(
                _root,
                recursive: true
            );
        }
    }
}
