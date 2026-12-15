namespace AIQuantLab.Core;

public interface IWorkspace
{
    WorkspaceSession Open();

    void RecordFailure(Exception exception);
}
