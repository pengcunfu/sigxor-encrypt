# Changelog

本文件记录各版本变更。发布新版本时请在此补充条目，并打 Git 标签（如 `v0.1.0`）触发 Release 工作流。

格式基于 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/)。

## [Unreleased]

### Changed
- 产品标识按 `BRAND-01`、`BRAND-07` 由 `SigEncrypt` 改为 `SigxorEncrypt`（工程、解决方案、命名空间、程序集、exe、安装目录、注册表卸载项与自启值、单实例名、更新清单地址与 `SIGXORENCRYPT_UPDATE_MANIFEST` 环境变量同步）；数据目录改为 `文档\FNSoftware\SigxorEncrypt\`，首次启动只读导入旧目录 `文档\FNSoftware\SigEncrypt\` 的 `crash.log`（幂等、不改不删旧目录）；安装与卸载按 `BRAND-08` 清理旧标识 `SigEncrypt` 与旧显示名遗留的开始菜单目录、快捷方式、安装目录、自启值与卸载项
- 开始菜单目录统一为无空格的 `SigxorEncrypt`，目录内同时创建「燧岚编码工具箱」与「Sigxor Encrypt」两个启动快捷方式，开始菜单搜索任一名称都能找到（`BRAND-04`、`BRAND-05`）；安装与卸载同步清理旧版中文开始菜单目录与快捷方式
- 安装程序不再在开始菜单创建卸载快捷方式，卸载改走 Windows「设置 > 应用」；桌面快捷方式改为可选组件且默认不勾选；升级与卸载时清理历史桌面快捷方式
- 中文显示名按 `BRAND-03` 由「燧岚编码工具箱」改为「燧岚加密」（窗口标题、关于与更新提示、WebView2 页面、安装程序、卸载项、快捷方式、NOTICE 与文档同步）；开始菜单目录 `SigxorEncrypt` 内按 `BRAND-05` 只创建「燧岚加密.lnk」一个启动快捷方式，移除英文别名 `Sigxor Encrypt.lnk`；安装与卸载按 `BRAND-08` 清理旧显示名「燧岚编码工具箱」与旧英文别名 `Sigxor Encrypt` 的开始菜单目录、快捷方式、卸载快捷方式与桌面快捷方式

## [0.1.0] - 2026-12-29

### Added
- 从燧岚工具箱（DevEnv）独立出来的编码工具箱，纯 .NET（WinForms）宿主 + 内嵌 WebView2 界面（`net10.0-windows`）桌面应用，显示名「燧岚编码工具箱」
- 文本编解码：Base64、URL、Hex、Unicode（`\uXXXX`）、HTML 实体，支持 UTF-8 / UTF-16LE / UTF-16BE / GBK / ASCII
- 加解密：AES-256-CBC（PKCS7 填充、SHA256 派生密钥、随机 IV 随密文 Base64）与 XOR（文本循环异或，密文十六进制）
- 哈希：MD5 / SHA1 / SHA256 / SHA384 / SHA512 文本摘要
- Unix 时间：秒 / 毫秒时间戳与本地、UTC 时间互转，支持「当前时间」
- 左右输入 / 输出布局、交换、复制输出、清空与状态提示；关闭窗口隐藏到托盘，单击托盘图标或再次启动恢复
- 自动更新：启动后静默检查 GitHub Releases 的 `latest.json` 清单，确认后下载 exe、校验 SHA256 并由内嵌更新器替换重启；30 秒看门狗未就绪自动回滚
- 界面资源（HTML / CSS / JS）以程序集内嵌资源提供，宿主与页面通过 WebView2 消息桥通信；不使用 WPF
- NSIS 安装包、GitHub Actions 发布流水线与 xunit 单元测试
