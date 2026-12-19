# Win11 智能全盘管家 (MVP 0.1.0)

Windows 11 x64 桌面程序，技术栈：C# / WPF / .NET 8 / SQLite。

## 当前已实现
- 枚举本机固定磁盘并选择扫描范围
- 递归扫描可访问文件元数据（路径、名称、扩展名、大小、修改时间）
- 本地规则分类：文档、图片、视频、音频、安装包/压缩包、代码/项目、其他
- 风险提示：系统及程序目录标记为高风险保护；安装包和未知文件要求人工判断
- SQLite 本地保存扫描目录
- 按类别筛选、按大小排序
- 对同尺寸候选文件计算 SHA-256，列出内容完全相同的重复文件
- 导出 CSV 报告
- 支持取消扫描

## 安全边界
此 MVP 仅扫描、分析和导出，不提供文件移动、删除、软件卸载或注册表修改功能。分类结果是规则推断，不代表文件一定可删除。扫描会跳过无法访问或发生 I/O 错误的项目；不会主动绕过 Windows 权限。

## 在 Windows 11 上编译
1. 安装 .NET 8 SDK（Windows x64）。
2. 在本目录打开 PowerShell。
3. 执行：

```powershell
dotnet restore
dotnet build -c Release
```

## 发布为独立 EXE
执行 `publish-win-x64.ps1`，输出位于 `publish\`：

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\publish-win-x64.ps1
```

输出是自包含文件夹，其中 `Win11SmartDiskManager.exe` 可直接启动。下一阶段可制作 MSI/Setup 安装包。

## 数据位置
扫描目录数据库：`%LOCALAPPDATA%\Win11SmartDiskManager\catalog.db`

## 当前限制
- 首次扫描大磁盘可能耗时较长。
- 文件类型基于扩展名和路径规则；尚未接入云端大模型。
- 安装包是否已安装、是否过期需要后续版本结合卸载注册表、数字签名和版本元数据判断。
- 当前重复分析会对相同大小的候选文件读取完整内容计算 SHA-256，可能产生较高磁盘 I/O。
