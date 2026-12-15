using System.IO;
using System.Windows;
using AIQuantLab.Desktop.ViewModels;

namespace AIQuantLab.Desktop;

public partial class MainWindow : Window
{
    public MainWindow(ShellViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    public bool HasValidWorkspaceBinding()
    {
        if (DataContext is not ShellViewModel viewModel)
        {
            return false;
        }

        return IsLoaded
            && IsVisible
            && DataDirectoryText.Text ==
               viewModel.Session.DataDirectory
            && ConfigFileText.Text ==
               viewModel.Session.ConfigFile
            && Directory.Exists(
                viewModel.Session.DataDirectory
            )
            && File.Exists(
                viewModel.Session.ConfigFile
            );
    }
}
