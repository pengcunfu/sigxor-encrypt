using System.Globalization;
using System.Text;
using SigxorEncrypt.Core;

namespace SigxorEncrypt.Tests;

/// <summary>编解码 / 加解密 / 哈希 / 时间转换纯函数。</summary>
public sealed class CodecToolkitTests
{
    [Fact]
    public void Base64RoundTripWithUtf8()
    {
        CodecResult encoded = CodecToolkit.Base64Encode("你好，世界", "UTF-8");
        Assert.True(encoded.Ok);
        Assert.Equal("5L2g5aW977yM5LiW55WM", encoded.Text);

        CodecResult decoded = CodecToolkit.Base64Decode(encoded.Text, "UTF-8");
        Assert.True(decoded.Ok);
        Assert.Equal("你好，世界", decoded.Text);
    }

    [Fact]
    public void Base64RoundTripWithGbk()
    {
        CodecResult encoded = CodecToolkit.Base64Encode("中文", "GBK");
        Assert.True(encoded.Ok);

        CodecResult decoded = CodecToolkit.Base64Decode(encoded.Text, "GBK");
        Assert.True(decoded.Ok);
        Assert.Equal("中文", decoded.Text);
    }

    [Fact]
    public void Base64DecodeReturnsErrorOnInvalidInput()
    {
        CodecResult result = CodecToolkit.Base64Decode("***", "UTF-8");
        Assert.False(result.Ok);
        Assert.StartsWith("Base64 解码失败", result.Error);
    }

    [Fact]
    public void UrlRoundTrip()
    {
        CodecResult encoded = CodecToolkit.UrlEncode("a b&c=中文");
        Assert.True(encoded.Ok);
        Assert.Equal("a%20b%26c%3D%E4%B8%AD%E6%96%87", encoded.Text);

        CodecResult decoded = CodecToolkit.UrlDecode(encoded.Text);
        Assert.True(decoded.Ok);
        Assert.Equal("a b&c=中文", decoded.Text);

        CodecResult plus = CodecToolkit.UrlDecode("a+b");
        Assert.True(plus.Ok);
        Assert.Equal("a b", plus.Text);
    }

    [Fact]
    public void HexRoundTripAcceptsSeparators()
    {
        CodecResult encoded = CodecToolkit.HexEncode("AB", "UTF-8");
        Assert.True(encoded.Ok);
        Assert.Equal("4142", encoded.Text);

        CodecResult decoded = CodecToolkit.HexDecode("41-42", "UTF-8");
        Assert.True(decoded.Ok);
        Assert.Equal("AB", decoded.Text);

        CodecResult prefixed = CodecToolkit.HexDecode("0x4142", "UTF-8");
        Assert.True(prefixed.Ok);
        Assert.Equal("AB", prefixed.Text);
    }

    [Fact]
    public void HexDecodeRejectsOddLength()
    {
        CodecResult result = CodecToolkit.HexDecode("ABC", "UTF-8");
        Assert.False(result.Ok);
        Assert.Equal("十六进制长度必须为偶数", result.Error);
    }

    [Fact]
    public void UnicodeRoundTrip()
    {
        CodecResult encoded = CodecToolkit.UnicodeEncode("A中");
        Assert.True(encoded.Ok);
        Assert.Equal("\\u0041\\u4e2d", encoded.Text);

        CodecResult decoded = CodecToolkit.UnicodeDecode(encoded.Text);
        Assert.True(decoded.Ok);
        Assert.Equal("A中", decoded.Text);
    }

    [Fact]
    public void HtmlRoundTrip()
    {
        CodecResult encoded = CodecToolkit.HtmlEncode("<b>&\"</b>");
        Assert.True(encoded.Ok);
        Assert.Equal("&lt;b&gt;&amp;&quot;&lt;/b&gt;", encoded.Text);

        CodecResult decoded = CodecToolkit.HtmlDecode(encoded.Text);
        Assert.True(decoded.Ok);
        Assert.Equal("<b>&\"</b>", decoded.Text);
    }

    [Theory]
    [InlineData("SHA256", "2CF24DBA5FB0A30E26E83B2AC5B9E29E1B161E5C1FA7425E73043362938B9824")]
    [InlineData("sha1", "AAF4C61DDCC5E8A2DABEDE0F3B482CD9AEA9434D")]
    [InlineData("MD5", "5D41402ABC4B2A76B9719D911017C592")]
    public void HashTextMatchesKnownDigest(string algorithm, string expected)
    {
        CodecResult result = CodecToolkit.HashText("hello", algorithm, "UTF-8");
        Assert.True(result.Ok);
        Assert.Equal(expected, result.Text);
    }

    [Fact]
    public void HashTextRejectsUnknownAlgorithm()
    {
        CodecResult result = CodecToolkit.HashText("hello", "SHA0", "UTF-8");
        Assert.False(result.Ok);
        Assert.Contains("不支持的哈希算法", result.Error);
    }

    [Fact]
    public void AesRoundTrip()
    {
        CodecResult encrypted = CodecToolkit.AesEncrypt("机密文本 secret", "passw0rd", "UTF-8");
        Assert.True(encrypted.Ok);
        Assert.NotEqual("机密文本 secret", encrypted.Text);

        CodecResult decrypted = CodecToolkit.AesDecrypt(encrypted.Text, "passw0rd", "UTF-8");
        Assert.True(decrypted.Ok);
        Assert.Equal("机密文本 secret", decrypted.Text);
    }

    [Fact]
    public void AesRejectsWrongPassword()
    {
        CodecResult encrypted = CodecToolkit.AesEncrypt("data", "right-key", "UTF-8");
        Assert.True(encrypted.Ok);

        CodecResult decrypted = CodecToolkit.AesDecrypt(encrypted.Text, "wrong-key", "UTF-8");
        Assert.False(decrypted.Ok);
        Assert.StartsWith("AES 解密失败", decrypted.Error);
    }

    [Fact]
    public void AesRequiresPassword()
    {
        CodecResult encrypt = CodecToolkit.AesEncrypt("data", "", "UTF-8");
        Assert.False(encrypt.Ok);
        Assert.Equal("请填写密钥", encrypt.Error);

        CodecResult decrypt = CodecToolkit.AesDecrypt("AAAA", "", "UTF-8");
        Assert.False(decrypt.Ok);
        Assert.Equal("请填写密钥", decrypt.Error);
    }

    [Fact]
    public void AesRejectsTooShortPayload()
    {
        CodecResult result = CodecToolkit.AesDecrypt("AAAA", "key", "UTF-8");
        Assert.False(result.Ok);
        Assert.Equal("密文过短", result.Error);
    }

    [Fact]
    public void XorRoundTrip()
    {
        CodecResult encrypted = CodecToolkit.XorCrypt("hello", "k1", "UTF-8");
        Assert.True(encrypted.Ok);

        CodecResult decrypted = CodecToolkit.XorDecryptHex(encrypted.Text, "k1", "UTF-8");
        Assert.True(decrypted.Ok);
        Assert.Equal("hello", decrypted.Text);
    }

    [Fact]
    public void XorRequiresPassword()
    {
        CodecResult result = CodecToolkit.XorCrypt("hello", "", "UTF-8");
        Assert.False(result.Ok);
        Assert.Equal("请填写密钥", result.Error);
    }

    [Fact]
    public void UnixToDateTimeFormatsSecondsAndMilliseconds()
    {
        CodecResult result = CodecToolkit.UnixToDateTime("0", milliseconds: false);
        Assert.True(result.Ok);
        Assert.Contains("UTC：1970-01-01 00:00:00.000 Z", result.Text);
        Assert.Contains("秒：0", result.Text);
        Assert.Contains("毫秒：0", result.Text);

        CodecResult ms = CodecToolkit.UnixToDateTime("1500", milliseconds: true);
        Assert.True(ms.Ok);
        Assert.Contains("秒：1", ms.Text);
        Assert.Contains("毫秒：1500", ms.Text);
    }

    [Fact]
    public void UnixToDateTimeRejectsInvalidInput()
    {
        CodecResult result = CodecToolkit.UnixToDateTime("not-a-number", milliseconds: false);
        Assert.False(result.Ok);
        Assert.Equal("请输入有效的 Unix 时间戳", result.Error);
    }

    [Fact]
    public void DateTimeToUnixMatchesLocalTimestamp()
    {
        DateTime local = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Local);
        long expectedSeconds = new DateTimeOffset(local).ToUnixTimeSeconds();
        long expectedMilliseconds = new DateTimeOffset(local).ToUnixTimeMilliseconds();

        string text = local.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        CodecResult seconds = CodecToolkit.DateTimeToUnix(text, milliseconds: false);
        Assert.True(seconds.Ok);
        Assert.Equal(expectedSeconds.ToString(CultureInfo.InvariantCulture), seconds.Text);

        CodecResult milliseconds = CodecToolkit.DateTimeToUnix(text, milliseconds: true);
        Assert.True(milliseconds.Ok);
        Assert.Equal(expectedMilliseconds.ToString(CultureInfo.InvariantCulture), milliseconds.Text);
    }

    [Fact]
    public void DateTimeToUnixRejectsUnparsableInput()
    {
        CodecResult result = CodecToolkit.DateTimeToUnix("not a date", milliseconds: false);
        Assert.False(result.Ok);
        Assert.StartsWith("请输入可解析的时间", result.Error);
    }

    [Fact]
    public void NowTimestampsReturnsCurrentValues()
    {
        long before = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        CodecResult result = CodecToolkit.NowTimestamps();
        long after = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        Assert.True(result.Ok);
        Assert.Contains("UTC：", result.Text);
        Assert.Contains("秒：", result.Text);
        long parsed = long.Parse(
            result.Text.Split('\n').First(line => line.StartsWith("秒：", StringComparison.Ordinal))[2..],
            CultureInfo.InvariantCulture);
        Assert.InRange(parsed, before - 1, after + 1);
    }

    [Fact]
    public void TextEncodingsAndHashAlgorithmsExposeExpectedNames()
    {
        Assert.Equal(["UTF-8", "UTF-16LE", "UTF-16BE", "GBK", "ASCII"], CodecToolkit.TextEncodings);
        Assert.Equal(["MD5", "SHA1", "SHA256", "SHA384", "SHA512"], CodecToolkit.HashAlgorithms);
    }
}
