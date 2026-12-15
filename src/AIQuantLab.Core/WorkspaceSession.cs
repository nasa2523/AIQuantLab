namespace AIQuantLab.Core;

public sealed record WorkspaceSettings(
    string Language
);

public sealed record WorkspaceSession(
    string RootDirectory,
    string DataDirectory,
    string LogDirectory,
    string ConfigFile,
    string Language,
    DateTimeOffset StartedAtUtc
);
