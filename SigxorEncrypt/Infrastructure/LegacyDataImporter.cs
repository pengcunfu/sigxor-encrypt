using System.IO;

namespace SigxorEncrypt.Infrastructure;

/// <summary>
/// 标识改名（BRAND-08）后的旧数据只读导入：首次启动从旧目录 文档\FNSoftware\SigEncrypt\
/// 复制 crash.log 到新数据目录。只读源目录、不改不删；目标已存在则跳过（幂等）；失败不阻断启动。
/// </summary>
public static class LegacyDataImporter
{
    public const string CrashLogFileName = "crash.log";

    public static void ImportIfNeeded()
        => TryImportFile(AppPaths.LegacyProductDataDirectory, AppPaths.DataDirectory, CrashLogFileName);

    /// <summary>把旧目录中的单个文件复制到新目录（目标已存在或源缺失时跳过）。纯文件操作，供单元测试。</summary>
    public static bool TryImportFile(string legacyDirectory, string targetDirectory, string fileName)
    {
        try
        {
            string source = Path.Combine(legacyDirectory, fileName);
            string target = Path.Combine(targetDirectory, fileName);
            if (File.Exists(target) || !File.Exists(source))
                return false;
            Directory.CreateDirectory(targetDirectory);
            File.Copy(source, target);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
