using SigxorEncrypt.Core;
using SigxorEncrypt.Views;

namespace SigxorEncrypt.Tests;

/// <summary>主窗口按工具类型与操作分发到 CodecToolkit 的映射。</summary>
public sealed class MainWindowTests
{
    [Fact]
    public void ExecuteDispatchesBase64Encode()
    {
        CodecResult result = MainWindow.Execute("base64", "encode", "hello", "UTF-8", "", "SHA256", false);

        Assert.True(result.Ok);
        Assert.Equal("aGVsbG8=", result.Text);
    }

    [Fact]
    public void ExecuteDispatchesHash()
    {
        CodecResult result = MainWindow.Execute("hash", "hash", "hello", "UTF-8", "", "SHA256", false);

        Assert.True(result.Ok);
        Assert.Equal("2CF24DBA5FB0A30E26E83B2AC5B9E29E1B161E5C1FA7425E73043362938B9824", result.Text);
    }

    [Fact]
    public void ExecuteDispatchesTimeOperations()
    {
        CodecResult date = MainWindow.Execute("time", "todate", "0", "UTF-8", "", "SHA256", false);
        Assert.True(date.Ok);
        Assert.Contains("秒：0", date.Text);

        CodecResult now = MainWindow.Execute("time", "now", "", "UTF-8", "", "SHA256", false);
        Assert.True(now.Ok);
        Assert.Contains("UTC：", now.Text);
    }

    [Fact]
    public void ExecuteRejectsUnknownKind()
    {
        CodecResult result = MainWindow.Execute("unknown", "encode", "", "UTF-8", "", "SHA256", false);

        Assert.False(result.Ok);
        Assert.Equal("未知的编码工具类型", result.Error);
    }
}
