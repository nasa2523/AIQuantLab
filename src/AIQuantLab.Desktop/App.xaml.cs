using System.Diagnostics;
using System.IO;
using System.Windows;
using AIQuantLab.Core;
using AIQuantLab.Desktop.ViewModels;
using AIQuantLab.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AIQuantLab.Desktop;

public partial class App : Application
{
    private ServiceProvider? _services;
    private IWorkspace? _workspace;
    private bool _smokeTest;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _smokeTest =
            e.Args.Length > 0 &&
            e.Args[0] == "--smoke-test";

        DispatcherUnhandledException += (_, args) =>
        {
            args.Handled = true;
            HandleFailure(args.Exception);
        };

        try
        {
            var root = ResolveWorkspaceRoot(e.Args);

            var services = new ServiceCollection();

            services.AddLogging(builder =>
            {
                builder.AddDebug();
                builder.SetMinimumLevel(LogLevel.Information);
            });

            services.AddSingleton<IWorkspace>(
                new LocalWorkspace(root)
            );

            services.AddSingleton(provider =>
                provider.GetRequiredService<IWorkspace>().Open()
            );

            services.AddSingleton<ShellViewModel>();
            services.AddSingleton<MainWindow>();

            _services = services.BuildServiceProvider(
                new ServiceProviderOptions
                {
                    ValidateScopes = true,
                    ValidateOnBuild = true
                }
            );

            _workspace = _services.GetRequiredService<IWorkspace>();

            var logger = _services.GetRequiredService<ILogger<App>>();

            logger.LogInformation("Opening local workspace.");

            var window = _services.GetRequiredService<MainWindow>();

            MainWindow = window;

            if (_smokeTest)
            {
                window.ContentRendered += (_, _) =>
                {
                    var valid = window.HasValidWorkspaceBinding();

                    Shutdown(valid ? 0 : 2);
                };
            }

            window.Show();

            logger.LogInformation("Desktop window opened.");
        }
        catch (Exception exception)
        {
            HandleFailure(exception);
        }
    }

    private static string ResolveWorkspaceRoot(string[] args)
    {
        if (args.Length > 0 && args[0] == "--smoke-test")
        {
            if (args.Length != 2 ||
                !Guid.TryParseExact(args[1], "N", out var testId))
            {
                throw new ArgumentException(
                    "Invalid smoke test identifier."
                );
            }

            return Path.Combine(
                Path.GetTempPath(),
                $"AIQuantLab-Smoke-{testId:N}"
            );
        }

        var localData = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData
        );

        if (string.IsNullOrWhiteSpace(localData))
        {
            throw new DirectoryNotFoundException(
                "Local application data is unavailable."
            );
        }

        return Path.Combine(localData, "AIQuantLab");
    }

    private void HandleFailure(Exception exception)
    {
        try
        {
            _workspace?.RecordFailure(exception);
        }
        catch (Exception loggingException)
        {
            Debug.WriteLine(loggingException.GetType().FullName);
        }

        Debug.WriteLine(exception.GetType().FullName);

        if (!_smokeTest)
        {
            MessageBox.Show(
                "AI Quant Lab 启动或运行失败。\n" +
                "请检查应用配置、目录权限及本地日志。\n\n" +
                exception.GetType().Name,
                "AI Quant Lab",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }

        Shutdown(1);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _services?.Dispose();
        base.OnExit(e);
    }
}
