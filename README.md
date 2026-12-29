# SigEncrypt

Windows 上的编码工具箱（显示名「燧岚编码工具箱」）：Base64 / URL / Hex / Unicode / HTML 编解码，AES-256-CBC 与 XOR 加解密，文本哈希与 Unix 时间转换。从燧岚工具箱（DevEnv）中独立出来的纯 .NET 桌面应用：WinForms 宿主 + 内嵌 WebView2 界面，不使用 WPF。

## 特性

- **文本编解码**：Base64、URL 百分号编码、Hex、Unicode `\uXXXX`、HTML 实体；支持 UTF-8 / UTF-16LE / UTF-16BE / GBK / ASCII 字符编码。
- **加解密**：AES-256-CBC（PKCS7 填充、密钥由 SHA256 派生、随机 IV 随密文一起做 Base64）与 XOR（文本按密钥循环异或，密文以十六进制表示）。
- **哈希**：MD5 / SHA1 / SHA256 / SHA384 / SHA512，大写十六进制输出。
- **Unix 时间**：时间戳与本地 / UTC 时间互转，可切换秒 / 毫秒，并支持一键填入当前时间。
- **顺手操作**：左右输入 / 输出布局，交换输入输出、复制输出、清空；所有运算都在本机完成。
- **托盘常驻**：关闭窗口默认隐藏到托盘，单击托盘图标或再次启动恢复主窗口；托盘菜单支持显示主窗口、检查更新、退出。
- **自动更新**：启动后静默检查 GitHub Releases 的 `latest.json` 清单，发现新版本提示确认后下载 exe、校验 SHA256 并由内嵌更新器替换重启；看门狗 30 秒内未就绪自动回滚到上一版本。「帮助 → 检查更新」与托盘菜单可手动触发检查。
- **纯 .NET + WebView2 界面**：WinForms 宿主承载内嵌 WebView2 页面，界面资源（HTML / CSS / JS）以程序集内嵌资源提供，单文件发布不落地额外文件；不使用 WPF。

## 目录

| 目录 | 说明 |
|------|------|
| `SigEncrypt/` | WinForms + WebView2 宿主：主窗口、托盘、单实例、编解码纯函数、自动更新 |
| `SigEncrypt/Web/` | 内嵌前端页面（HTML / CSS / JS） |
| `SigEncrypt.Tests/` | xunit 单元测试（编解码 / 加解密 / 哈希 / 时间转换、更新清单解析） |
| `installer/` | NSIS 安装包脚本 |
| `scripts/` | 版本校验、递增、发布、NSIS 打包、停止进程与图标生成脚本 |
| `design/` | 应用图标与设计说明 |

数据目录：`文档\FNSoftware\SigEncrypt\`（`crash.log`）。

## 安装

从 [Releases](https://github.com/pengcunfu/sigencrypt/releases) 下载：

- **NSIS 安装包** `SigEncrypt-<版本>-win-x64-setup.exe`：双击安装，每用户安装无需管理员权限，创建开始菜单快捷方式与可选桌面快捷方式，并提供卸载程序。卸载不会删除 `文档\FNSoftware\SigEncrypt\` 中的用户数据。
- **单文件版** `SigEncrypt-<版本>-win-x64.exe`：框架依赖单文件，下载后直接运行即可。

两种方式都需要目标机器已安装 .NET 10 Desktop Runtime（x64）与 Microsoft Edge WebView2 Runtime（Windows 11 与新版 Edge 已自带）。

## 常用命令

```bash
make run          # Debug 编译并启动
make build        # Release 编译整个解决方案
make test         # 单元测试
make verify       # 校验 VERSION / csproj / CHANGELOG 一致
make publish      # 单文件发布 -> publish/win-x64/
make installer    # 发布并用 NSIS 打安装包 -> publish/SigEncrypt-<版本>-win-x64-setup.exe
make bump-version # 递增补丁版本并同步 VERSION / csproj / CHANGELOG
make clean        # 清理构建产物
```

本地构建安装包需要安装 NSIS 3.x（`makensis.exe` 在 PATH 中或位于默认安装目录），也可用 `-Makensis` 指定路径或设置 `MAKENSIS` 环境变量。

## 系统要求

- Windows 10 / 11 x64
- .NET 10 Desktop Runtime（框架依赖发布）
- Microsoft Edge WebView2 Runtime（Windows 11 与新版 Edge 已自带；Windows 10 缺失时可安装 Evergreen Runtime）

## 许可

Apache-2.0，见 [LICENSE](LICENSE) 与 [NOTICE](NOTICE)。
