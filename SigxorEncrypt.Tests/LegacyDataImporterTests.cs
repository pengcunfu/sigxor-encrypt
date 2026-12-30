using System.IO;
using SigxorEncrypt.Infrastructure;

namespace SigxorEncrypt.Tests;

/// <summary>旧数据目录只读导入：幂等、不覆盖已有数据、不改动旧目录。</summary>
public sealed class LegacyDataImporterTests : IDisposable
{
    private readonly string _root = Path.Combine(
        Path.GetTempPath(), "SigxorEncryptTests", Guid.NewGuid().ToString("N"));

    public LegacyDataImporterTests()
    {
        Directory.CreateDirectory(_root);
    }

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); } catch { }
    }

    [Fact]
    public void TryImportFileCopiesLegacyCrashLogWithoutTouchingSource()
    {
        string legacy = Path.Combine(_root, "SigEncrypt");
        string target = Path.Combine(_root, "SigxorEncrypt");
        Directory.CreateDirectory(legacy);
        string sourceFile = Path.Combine(legacy, LegacyDataImporter.CrashLogFileName);
        File.WriteAllText(sourceFile, "legacy crash log");

        bool imported = LegacyDataImporter.TryImportFile(legacy, target, LegacyDataImporter.CrashLogFileName);

        Assert.True(imported);
        Assert.Equal("legacy crash log", File.ReadAllText(Path.Combine(target, LegacyDataImporter.CrashLogFileName)));
        Assert.Equal("legacy crash log", File.ReadAllText(sourceFile));
    }

    [Fact]
    public void TryImportFileIsIdempotentAndDoesNotOverwriteExistingData()
    {
        string legacy = Path.Combine(_root, "SigEncrypt");
        string target = Path.Combine(_root, "SigxorEncrypt");
        Directory.CreateDirectory(legacy);
        Directory.CreateDirectory(target);
        File.WriteAllText(Path.Combine(legacy, LegacyDataImporter.CrashLogFileName), "old");
        File.WriteAllText(Path.Combine(target, LegacyDataImporter.CrashLogFileName), "new");

        bool imported = LegacyDataImporter.TryImportFile(legacy, target, LegacyDataImporter.CrashLogFileName);

        Assert.False(imported);
        Assert.Equal("new", File.ReadAllText(Path.Combine(target, LegacyDataImporter.CrashLogFileName)));
        Assert.Equal("old", File.ReadAllText(Path.Combine(legacy, LegacyDataImporter.CrashLogFileName)));
    }

    [Fact]
    public void TryImportFileReturnsFalseWhenLegacyFileMissing()
    {
        string legacy = Path.Combine(_root, "Missing");
        string target = Path.Combine(_root, "SigxorEncrypt");

        bool imported = LegacyDataImporter.TryImportFile(legacy, target, LegacyDataImporter.CrashLogFileName);

        Assert.False(imported);
        Assert.False(File.Exists(Path.Combine(target, LegacyDataImporter.CrashLogFileName)));
    }
}
