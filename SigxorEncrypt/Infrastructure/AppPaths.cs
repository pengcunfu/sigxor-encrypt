using System.IO;

namespace SigxorEncrypt.Infrastructure;

/// <summary>应用数据目录：文档\FNSoftware\SigxorEncrypt（统一位于文档\FNSoftware 提供商根目录下）。</summary>
public static class AppPaths
{
    public const string VendorName = "FNSoftware";
    public const string ProductName = "SigxorEncrypt";

    private static readonly string DocumentsDirectory =
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

    public static string DataDirectory { get; } = Path.Combine(DocumentsDirectory, VendorName, ProductName);
    public static string CrashLogPath => Path.Combine(DataDirectory, "crash.log");

    /// <summary>标识改名前的应用数据目录（原 SigEncrypt）：首次启动只读导入，不改动其中文件。</summary>
    public static string LegacyProductDataDirectory { get; } =
        Path.Combine(DocumentsDirectory, VendorName, "SigEncrypt");

    private static readonly object Sync = new();
    private static bool _ensured;

    public static void EnsureCreated()
    {
        lock (Sync)
        {
            if (_ensured)
                return;
            Directory.CreateDirectory(DataDirectory);
            _ensured = true;
        }
    }
}
