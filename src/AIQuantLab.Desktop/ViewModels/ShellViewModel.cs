using AIQuantLab.Core;

namespace AIQuantLab.Desktop.ViewModels;

public sealed class ShellViewModel
{
    public ShellViewModel(WorkspaceSession session)
    {
        Session = session;
    }

    public WorkspaceSession Session { get; }

    private bool English => Session.Language == "en-US";

    public string Title =>
        English ? "Workspace" : "本地工作空间";

    public string Dashboard =>
        English ? "Dashboard" : "总览";

    public string ReadyText =>
        English
            ? "Local workspace initialized"
            : "本地工作空间已初始化";

    public string DataLabel =>
        English ? "Data directory" : "数据目录";

    public string ConfigLabel =>
        English ? "Configuration" : "配置文件";

    public string LogsLabel =>
        English ? "Log directory" : "日志目录";

    public string StartedLabel =>
        English ? "Started (UTC)" : "启动时间 (UTC)";

    public string StartedAt =>
        Session.StartedAtUtc.ToString(
            "yyyy-MM-dd HH:mm:ss 'UTC'"
        );

    public string SystemLabel =>
        English ? "Integration status" : "外部服务状态";

    public string IntegrationStatus =>
        English
            ? "Research engine not integrated\n" +
              "Market data not integrated\n" +
              "Live trading unavailable"
            : "AI 研究引擎尚未接入\n" +
              "行情服务尚未接入\n" +
              "未提供实盘交易功能";

    public string PendingLabel =>
        English ? "Planned modules" : "待开发模块";

    public IReadOnlyList<string> PendingModules =>
        English
        ? new[]
        {
            "Market Center",
            "Data Center",
            "Factor Lab",
            "AI Research",
            "Strategy Lab",
            "Backtest",
            "Paper Trading",
            "Portfolio",
            "Risk Center",
            "Experiment History",
            "Settings"
        }
        : new[]
        {
            "市场中心",
            "数据中心",
            "因子实验室",
            "AI 研究中心",
            "策略实验室",
            "回测中心",
            "模拟交易",
            "投资组合",
            "风险管理",
            "实验历史",
            "设置"
        };
}
