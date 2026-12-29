using System.Drawing;
using System.IO;

namespace SigEncrypt.Infrastructure;

/// <summary>读取内嵌应用图标（窗体图标 / 托盘小图标），失败时回退到 exe 关联图标。</summary>
internal static class AppIcon
{
    private const string ResourceName = "SigEncrypt.Resources.icon.ico";

    public static Icon? LoadFormIcon()
    {
        try
        {
            using Stream? stream = OpenResource();
            if (stream is not null)
                return new Icon(stream);
        }
        catch
        {
            // 读取资源失败时回退到 exe 图标
        }
        return ExtractAssociatedIcon();
    }

    public static Icon? LoadTrayIcon()
    {
        // 优先按托盘小图标尺寸（16px）读取内嵌 ico，避免系统把 32px 帧缩放发糊。
        try
        {
            using Stream? stream = OpenResource();
            if (stream is not null)
                return new Icon(stream, SystemInformation.SmallIconSize);
        }
        catch
        {
            // 读取资源失败时回退到 exe 图标
        }
        return ExtractAssociatedIcon();
    }

    private static Stream? OpenResource()
        => typeof(AppIcon).Assembly.GetManifestResourceStream(ResourceName);

    private static Icon? ExtractAssociatedIcon()
    {
        try
        {
            string? exe = Environment.ProcessPath;
            if (!string.IsNullOrEmpty(exe) && File.Exists(exe))
                return Icon.ExtractAssociatedIcon(exe);
        }
        catch
        {
            // 回退到系统默认图标
        }
        return null;
    }
}
