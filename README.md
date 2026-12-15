# AI Quant Lab 1.0

## Current milestone

Offline Windows desktop workspace initialization.

## Requirements

- Windows 10 or 11 x64
- Selected .NET SDK from global.json
- Interactive Windows desktop for WPF smoke testing
- NuGet access for the initial restore

## Build and verify

First restore and lock dependency versions.

```powershell
.\Verify.ps1 -Bootstrap
```

Repeat verification using the dependency locks.

```powershell
.\Verify.ps1
```

## Launch

```powershell
.\artifacts\publish\AIQuantLab.exe
```

Keep the complete publish directory together.

## Local application data

The application uses the current user's LocalApplicationData
directory under AIQuantLab.

- config/appsettings.json
- data/
- logs/
- backups/

The default language is zh-CN.

Change Language to en-US and restart to use English.

## Workspace interface

IWorkspace.Open() creates the workspace directories, reads
configuration, appends a startup event, and returns a
WorkspaceSession.

Existing configuration is preserved.

Malformed JSON or unsupported language values produce an
InvalidDataException.

IWorkspace.RecordFailure(Exception) records exception type,
error code, UTC timestamp, and stack trace.

The exception message is excluded from the local event log.

## Current limitations

No market data provider, database, AI engine, backtest engine,
paper trading system, or live trading functionality is included
in this milestone.

The smoke test checks startup and selected WPF data bindings.
It does not verify the full visual layout or clean-machine
compatibility.
