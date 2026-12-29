# 编码工具箱图标

SigEncrypt 的应用图标：靛蓝圆角方块 + 白色 `</>` 代码符号。

## 文件

| 文件 | 说明 |
|------|------|
| `sigencrypt-icon.svg` | 主图标矢量源文件（1024×1024 画布） |
| `sigencrypt.ico` | 多尺寸图标（16 / 24 / 32 / 48 / 64 / 128 / 256） |
| `png/sigencrypt-{16,24,32,48,64,128,256}.png` | 各尺寸透明背景 PNG |

## 颜色

| 元素 | 颜色 |
|------|------|
| 圆角方块背景 | `#4F46E5` |
| `</>` 符号 | `#FFFFFF` |

## 使用

- 窗口 / 托盘 / exe 图标：`SigEncrypt/Resources/icon.ico`
- 重新生成：运行 `scripts/generate-icon.ps1`（路径数据内嵌在脚本中，需与 `sigencrypt-icon.svg` 同步）
