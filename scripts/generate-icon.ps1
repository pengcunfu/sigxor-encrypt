Add-Type -AssemblyName PresentationCore
Add-Type -AssemblyName WindowsBase

$root = Split-Path -Parent $PSScriptRoot
$designDir = Join-Path $root 'design\sigxorencrypt-icon'
$pngDir = Join-Path $designDir 'png'
$resDir = Join-Path $root 'SigxorEncrypt\Resources'
New-Item -ItemType Directory -Force -Path $pngDir, $resDir | Out-Null

# 与 design\sigxorencrypt-icon\sigxorencrypt-icon.svg 保持一致（1024 画布）：
# 靛蓝圆角方块 + 白色 </> 符号。
$background = [System.Windows.Media.SolidColorBrush](
    [System.Windows.Media.ColorConverter]::ConvertFromString('#4F46E5'))
$background.Freeze()
$foreground = [System.Windows.Media.SolidColorBrush](
    [System.Windows.Media.ColorConverter]::ConvertFromString('#FFFFFF'))
$foreground.Freeze()

$strokes = @(
    'M 372,300 L 212,512 L 372,724',
    'M 548,286 L 476,738',
    'M 652,300 L 812,512 L 652,724'
)
$pen = New-Object System.Windows.Media.Pen($foreground, 64)
$pen.StartLineCap = [System.Windows.Media.PenLineCap]::Round
$pen.EndLineCap = [System.Windows.Media.PenLineCap]::Round
$pen.LineJoin = [System.Windows.Media.PenLineJoin]::Round
$pen.Freeze()

function New-IconPng([int]$size) {
    $visual = New-Object System.Windows.Media.DrawingVisual
    $dc = $visual.RenderOpen()
    $scale = $size / 1024.0
    $dc.PushTransform((New-Object System.Windows.Media.ScaleTransform($scale, $scale)))
    $rect = New-Object System.Windows.Rect(0, 0, 1024, 1024)
    $dc.DrawRoundedRectangle($background, $null, $rect, 220, 220)
    foreach ($data in $strokes) {
        $geo = [System.Windows.Media.Geometry]::Parse($data)
        $dc.DrawGeometry($null, $pen, $geo)
    }
    $dc.Pop()
    $dc.Close()

    $bmp = New-Object System.Windows.Media.Imaging.RenderTargetBitmap(
        $size, $size, 96, 96, [System.Windows.Media.PixelFormats]::Pbgra32)
    $bmp.Render($visual)

    $encoder = New-Object System.Windows.Media.Imaging.PngBitmapEncoder
    $encoder.Frames.Add([System.Windows.Media.Imaging.BitmapFrame]::Create($bmp))
    $ms = New-Object System.IO.MemoryStream
    $encoder.Save($ms)
    $bytes = $ms.ToArray()
    $ms.Dispose()
    return $bytes
}

$sizes = @(16, 24, 32, 48, 64, 128, 256)
$frames = @()
foreach ($size in $sizes) {
    $bytes = New-IconPng $size
    [System.IO.File]::WriteAllBytes((Join-Path $pngDir "sigxorencrypt-$size.png"), $bytes)
    $frames += ,@($size, $bytes)
    if ($size -eq 256) {
        [System.IO.File]::WriteAllBytes((Join-Path $resDir 'icon-256.png'), $bytes)
    }
}

# 组装 ICO：每个尺寸一帧 PNG（Windows Vista+ 支持）。
$icoPath = Join-Path $designDir 'sigxorencrypt.ico'
$ms = New-Object System.IO.MemoryStream
$bw = New-Object System.IO.BinaryWriter($ms)
$bw.Write([uint16]0)
$bw.Write([uint16]1)
$bw.Write([uint16]$frames.Count)
$offset = 6 + 16 * $frames.Count
foreach ($frame in $frames) {
    $size = [int]$frame[0]
    $bytes = $frame[1]
    $dim = if ($size -ge 256) { 0 } else { $size }
    $bw.Write([byte]$dim)
    $bw.Write([byte]$dim)
    $bw.Write([byte]0)
    $bw.Write([byte]0)
    $bw.Write([uint16]1)
    $bw.Write([uint16]32)
    $bw.Write([uint32]$bytes.Length)
    $bw.Write([uint32]$offset)
    $offset += $bytes.Length
}
foreach ($frame in $frames) {
    $bw.Write([byte[]]$frame[1])
}
$bw.Flush()
[System.IO.File]::WriteAllBytes($icoPath, $ms.ToArray())
$bw.Dispose()
$ms.Dispose()

Copy-Item -LiteralPath $icoPath -Destination (Join-Path $resDir 'icon.ico') -Force
Write-Host "[ok] generated icons -> $icoPath"
