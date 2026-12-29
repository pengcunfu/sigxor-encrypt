using SigEncrypt.Infrastructure;
using SigEncrypt.Services;
using SigEncrypt.Views;

namespace SigEncrypt;

/// <summary>
/// 应用上下文：托盘、单实例、自动更新与主窗口装配都在这里完成。
/// 关闭主窗口默认隐藏到托盘，只有托盘「退出」、菜单「退出」或更新器替换时才真正退出。
/// </summary>
internal sealed class App : ApplicationContext
{
    private SynchronizationContext _uiContext;
    private TrayIconHost? _tray;
    private MainWindow? _mainWindow;
    private bool _exiting;

    /// <summary>当前应用实例，供更新服务请求干净退出。</summary>
    public static App? Current { get; private set; }

    public App()
    {
        Current = this;
        _uiContext = SynchronizationContext.Current ?? new WindowsFormsSynchronizationContext();

        _tray = new TrayIconHost("燧岚编码工具箱", AppIcon.LoadTrayIcon());
        _tray.MainWindowRequested += ShowMainWindow;
        _tray.UpdateRequested += () => _ = CheckUpdatesManuallyAsync();
        _tray.ExitRequested += ExitApp;

        ShowMainWindow();

        // 创建窗口后 WinForms 已安装 WindowsFormsSynchronizationContext，用它把跨线程回调切回 UI 线程。
        _uiContext = SynchronizationContext.Current ?? _uiContext;
        SingleInstance.StartActivateListener(_uiContext, ShowMainWindow);

        NotifyStartupHooks();
        _ = RunAutoUpdateCheckAsync();
    }

    #region 更新

    /// <summary>更新/回滚重启后通过托盘气泡提示结果。</summary>
    private void NotifyStartupHooks()
    {
        if (!string.IsNullOrEmpty(StartupHooks.UpdatedTo))
            ShowBalloon("已更新", $"燧岚编码工具箱已更新到 v{StartupHooks.UpdatedTo}。");
        else if (!string.IsNullOrEmpty(StartupHooks.RolledBackFrom))
            ShowBalloon(
                "更新已回滚",
                $"新版本 v{StartupHooks.RolledBackFrom} 启动失败，已回滚到 v{StartupHooks.RolledBackTo}。",
                ToolTipIcon.Warning);
        else if (StartupHooks.ManualRollback)
            ShowBalloon("已回滚", "已恢复到上一版本。", ToolTipIcon.Warning);
    }

    /// <summary>启动后延迟静默检查更新：有新版本才提示，已是最新或检查失败都不打扰。</summary>
    private async Task RunAutoUpdateCheckAsync()
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(5));
            if (_exiting)
                return;
            Form? owner = _mainWindow is { Visible: true } ? _mainWindow : null;
            await UpdateService.CheckAndApplyAsync(silent: true, owner);
        }
        catch (Exception ex)
        {
            CrashLog.Write(ex, "AutoUpdateCheck");
        }
    }

    private Task CheckUpdatesManuallyAsync()
    {
        if (_exiting)
            return Task.CompletedTask;
        Form? owner = _mainWindow is { Visible: true } ? _mainWindow : null;
        return UpdateService.CheckAndApplyAsync(silent: false, owner);
    }

    #endregion

    public void ShowMainWindow()
    {
        if (_exiting)
            return;

        if (_mainWindow is null)
        {
            _mainWindow = new MainWindow();
            _mainWindow.ExitRequested += ExitApp;
        }

        try
        {
            _mainWindow.ShowAndActivate();
        }
        catch (Exception ex)
        {
            CrashLog.Write(ex, "ShowMainWindow");
        }
    }

    private void ShowBalloon(string title, string message, ToolTipIcon icon = ToolTipIcon.Info)
    {
        if (_exiting)
            return;
        _tray?.ShowBalloon(title, message, icon);
    }

    /// <summary>请求主进程干净退出（供更新器替换 exe 前调用）。</summary>
    public void RequestExit()
    {
        if (_exiting)
            return;
        try
        {
            _uiContext.Post(_ => ExitApp(), null);
        }
        catch
        {
            ExitApp();
        }
    }

    private void ExitApp()
    {
        if (_exiting)
            return;
        _exiting = true;

        try { _tray?.Dispose(); } catch (Exception ex) { CrashLog.Write(ex, "ExitApp.Tray"); }
        _tray = null;
        SingleInstance.Dispose();

        if (_mainWindow is not null)
        {
            _mainWindow.AllowClose = true;
            try { _mainWindow.Close(); } catch { }
            try { _mainWindow.Dispose(); } catch { }
            _mainWindow = null;
        }

        ExitThread();
    }
}
