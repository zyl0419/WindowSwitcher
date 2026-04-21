# ⚡ Window Switcher (极速窗口切换工具)

一个极其轻量级且零依赖的 Windows 命令行窗口切换工具。专为程序员“键盘党”在命令行工作流中极致提升操作效率而打造。  
当你输入应用名称时，立刻利用原生 Win32 API，毫秒级将其窗口切换至最前端（且**不会强制将普通窗口放大为全屏**，保护您的排版习惯）。**拒绝沉重运行时，零后台占用。**

## 🤔 为什么做这个？

使用 Windows 时如果打开了大量窗口，寻找目标窗口（如浏览器、笔记）要么需要摸鼠标，要么依赖不可预测次数的 `Alt+Tab`。
本工具允许您在终端仅用几行字母瞬间锁定目标并拉起窗口，同时在找不到对应窗口时，还能为您体贴地直接启动该程序的全新实例。

## 🌟 特性

- **轻如鸿毛**：单文件纯 C# `csc.exe` 编译，不依赖如 NodeJS 或 Python 运行环境，几 KB 的体积，执行完即释放。
- **神速响应**：纯 Win32 `SetForegroundWindow` 与 `AttachThreadInput` 组合拳，避免抢占焦点失败。
- **模糊匹配**：没有精确匹配时启动容错机制扫描当前正在运行的带窗口应用名称。
- **灵活的新开实例**：随手输入 `new` ，快速多开窗口。

## 🚀 极简用法

将下载或编译好的 `sw.exe` 所属的目录加入系统全局环境变量 `PATH` 中。

```bash
# 瞬间切到 Chrome 界面
sw chrome

# 瞬间切到 PPT
sw ppt

# 唤醒或打开你的私有应用/工程
sw antigravity

# 强制打开一个全新的 Obsidian 笔记窗口
sw new obsidian
```

*内置的快捷别名包含：ppt、chrome、zen、obsidian、antigravity（源码中可自由篡改和扩充字典）。*

## 🛠 编译开发

完全不需要安装庞大的 IDE 或 SDK！只需保证您的 Windows 拥有系统自带的 `.NET Framework` 即可：

通过这个命令即可立刻利用系统自带引擎重新生成全新的 `.exe` 文件：
```bash
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe -out:sw.exe sw.cs
```

## 📜 许可证

MIT License
