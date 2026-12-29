# Changelog

本文件记录各版本变更。发布新版本时请在此补充条目，并打 Git 标签（如 `v0.1.0`）触发 Release 工作流。

格式基于 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/)。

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
