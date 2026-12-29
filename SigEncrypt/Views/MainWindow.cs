using System.ComponentModel;
using System.Drawing;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using SigEncrypt.Core;
using SigEncrypt.Infrastructure;
using SigEncrypt.Services;

namespace SigEncrypt.Views;

/// <summary>燧岚编码工具箱主窗口：WinForms 宿主 + 内嵌 WebView2 界面，关闭默认隐藏到托盘。</summary>
public sealed class MainWindow : Form
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private readonly WebView2 _webView = new();
    private bool _webInitialized;
    private bool _webReady;

    public MainWindow()
    {
        Text = $"燧岚编码工具箱 v{VersionInfo.Version}";
        Width = 1040;
        Height = 720;
        MinimumSize = new Size(820, 580);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(0xF3, 0xF3, 0xF3);
        Icon = AppIcon.LoadFormIcon();

        _webView.Dock = DockStyle.Fill;
        _webView.DefaultBackgroundColor = Color.FromArgb(0xF3, 0xF3, 0xF3);
        Controls.Add(_webView);
    }

    /// <summary>用户点击关闭时触发（更新器替换或托盘退出走 AllowClose）。</summary>
    public event Action? ExitRequested;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool AllowClose { get; set; }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!AllowClose && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
            return;
        }
        base.OnFormClosing(e);
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (_webInitialized)
            return;
        _webInitialized = true;
        await InitializeWebViewAsync();
    }

    public void ShowAndActivate()
    {
        if (!Visible)
            Show();
        if (WindowState == FormWindowState.Minimized)
            WindowState = FormWindowState.Normal;
        Activate();
        TopMost = true;
        TopMost = false;
        BringToFront();
        Focus();
    }

    private async Task InitializeWebViewAsync()
    {
        try
        {
            CoreWebView2Environment environment = await WebHost.EnsureEnvironmentAsync();
            await _webView.EnsureCoreWebView2Async(environment);
            CoreWebView2 core = _webView.CoreWebView2;

            core.Settings.IsStatusBarEnabled = false;
            core.Settings.IsZoomControlEnabled = false;
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.AreDefaultContextMenusEnabled = true;

            WebHost.RegisterResourceHandler(core, environment);
            core.WebMessageReceived += OnWebMessageReceived;
            core.NavigationStarting += (_, args) =>
            {
                if (!WebHost.IsAppUri(args.Uri))
                    args.Cancel = true;
            };
            core.NewWindowRequested += (_, args) => args.Handled = true;

            core.Navigate(WebHost.IndexUrl);
        }
        catch (Exception ex)
        {
            _webInitialized = false;
            CrashLog.Write(ex, "MainWindow.WebView");
            MessageBox.Show(
                this,
                "无法初始化 WebView2 界面。\n\n请确认已安装 Microsoft Edge WebView2 Runtime（Windows 11 与新版 Edge 已自带）。",
                "界面初始化失败",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void OnWebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        WebMessage? message;
        try
        {
            message = JsonSerializer.Deserialize<WebMessage>(e.WebMessageAsJson, JsonOpts);
        }
        catch (JsonException ex)
        {
            CrashLog.Write(ex, "WebMessage");
            return;
        }

        if (message?.Type is null)
            return;

        switch (message.Type)
        {
            case "ready":
                _webReady = true;
                PostToWeb(new
                {
                    type = "init",
                    version = VersionInfo.Version,
                    encodings = CodecToolkit.TextEncodings,
                    algorithms = CodecToolkit.HashAlgorithms,
                });
                break;
            case "execute":
                _ = HandleExecuteAsync(message);
                break;
            case "copy":
                HandleCopy(message);
                break;
            case "about":
                PostToUi(ShowAbout);
                break;
            case "checkUpdate":
                PostToUi(() => _ = UpdateService.CheckAndApplyAsync(silent: false, this));
                break;
            case "exit":
                PostToUi(() => ExitRequested?.Invoke());
                break;
        }
    }

    /// <summary>把会弹模态框或关闭窗口的动作延后到当前 WebView2 事件回调之外执行。</summary>
    private void PostToUi(Action action)
    {
        try
        {
            BeginInvoke(action);
        }
        catch (Exception ex)
        {
            CrashLog.Write(ex, "PostToUi");
        }
    }

    private async Task HandleExecuteAsync(WebMessage message)
    {
        int requestId = message.RequestId;
        CodecResult result;
        try
        {
            result = await Task.Run(() => Execute(
                message.Kind ?? string.Empty,
                message.Operation ?? string.Empty,
                message.Input ?? string.Empty,
                message.Encoding ?? "UTF-8",
                message.Password ?? string.Empty,
                message.Algorithm ?? "SHA256",
                message.UseMilliseconds));
        }
        catch (Exception ex)
        {
            CrashLog.Write(ex, "Execute");
            result = CodecResult.Fail(ex.Message);
        }

        if (IsDisposed)
            return;
        PostToWeb(new
        {
            type = "executeResult",
            requestId,
            ok = result.Ok,
            text = result.Text,
            error = result.Error,
        });
    }

    private void HandleCopy(WebMessage message)
    {
        try
        {
            if (string.IsNullOrEmpty(message.Text))
            {
                PostToWeb(new { type = "copyResult", requestId = message.RequestId, ok = false, message = "没有可复制的内容" });
                return;
            }

            Clipboard.SetText(message.Text);
            PostToWeb(new { type = "copyResult", requestId = message.RequestId, ok = true, message = "已复制到剪贴板" });
        }
        catch (Exception ex)
        {
            PostToWeb(new { type = "copyResult", requestId = message.RequestId, ok = false, message = $"复制失败：{ex.Message}" });
        }
    }

    private void ShowAbout()
    {
        MessageBox.Show(
            this,
            $"燧岚编码工具箱 v{VersionInfo.Version}\n\n"
            + "Base64 / URL / Hex / Unicode / HTML 编解码，AES-256-CBC 与 XOR 加解密，文本哈希与 Unix 时间转换。\n"
            + "所有运算都在本机完成，不会上传网络。\n\n"
            + "Apache-2.0 许可，项目地址 https://github.com/pengcunfu/sigencrypt",
            "关于 燧岚编码工具箱",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void PostToWeb(object message)
    {
        if (!_webReady || IsDisposed)
            return;
        try
        {
            _webView.CoreWebView2?.PostWebMessageAsJson(JsonSerializer.Serialize(message, JsonOpts));
        }
        catch (Exception ex)
        {
            CrashLog.Write(ex, "PostToWeb");
        }
    }

    /// <summary>按工具类型与操作分发到 CodecToolkit 纯函数（与旧 DevEnv bridge 行为一致）。</summary>
    public static CodecResult Execute(
        string kind,
        string operation,
        string input,
        string encoding,
        string password,
        string algorithm,
        bool useMilliseconds)
    {
        return kind switch
        {
            "base64" => operation == "decode"
                ? CodecToolkit.Base64Decode(input, encoding)
                : CodecToolkit.Base64Encode(input, encoding),
            "url" => operation == "decode"
                ? CodecToolkit.UrlDecode(input)
                : CodecToolkit.UrlEncode(input),
            "hex" => operation == "decode"
                ? CodecToolkit.HexDecode(input, encoding)
                : CodecToolkit.HexEncode(input, encoding),
            "unicode" => operation == "decode"
                ? CodecToolkit.UnicodeDecode(input)
                : CodecToolkit.UnicodeEncode(input),
            "html" => operation == "decode"
                ? CodecToolkit.HtmlDecode(input)
                : CodecToolkit.HtmlEncode(input),
            "aes" => operation == "decode"
                ? CodecToolkit.AesDecrypt(input, password, encoding)
                : CodecToolkit.AesEncrypt(input, password, encoding),
            "xor" => operation == "decode"
                ? CodecToolkit.XorDecryptHex(input, password, encoding)
                : CodecToolkit.XorCrypt(input, password, encoding),
            "hash" => CodecToolkit.HashText(input, algorithm, encoding),
            "time" => operation switch
            {
                "todate" => CodecToolkit.UnixToDateTime(input, useMilliseconds),
                "tounix" => CodecToolkit.DateTimeToUnix(input, useMilliseconds),
                _ => CodecToolkit.NowTimestamps(),
            },
            _ => CodecResult.Fail("未知的编码工具类型"),
        };
    }

    private sealed class WebMessage
    {
        public string? Type { get; set; }
        public int RequestId { get; set; }
        public string? Kind { get; set; }
        public string? Operation { get; set; }
        public string? Input { get; set; }
        public string? Encoding { get; set; }
        public string? Password { get; set; }
        public string? Algorithm { get; set; }
        public bool UseMilliseconds { get; set; }
        public string? Text { get; set; }
    }
}
