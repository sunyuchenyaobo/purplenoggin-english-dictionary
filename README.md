# purplenoggin English Dictionary

**触摸板双指轻放悬停在屏幕任意中文或英文上，直接弹出英文单词与释义，并自动读出美式英文发音。**

一个极简、零打扰、闲置 0% CPU 的桌面全局悬浮词典（Windows 原生版仅 **~48 KB**）。不用划词、不用复制粘贴、不用切窗口，手指抬起，悬浮卡秒消失。

---

## 使用方法（核心交互）

1. **鼠标指到屏幕任意位置**的**英文**或**中文**（网页、聊天软件、PDF、系统菜单、甚至图片里的文字都行）。
2. **两根手指轻放在触摸板上不动（约 0.15 秒）** → 立刻弹出悬浮卡片，给出对应的**英文单词 / 音标 / 释义**，并**当场朗读美式英文发音**。
3. **手指抬起（或移开鼠标）** → 悬浮卡片自动消失。正常双指上下滚屏不会误触。

### 常用控制
- **一键暂停 / 恢复**：全局快捷键 **`Alt + Q`**（或双击右下角托盘蓝色 **`En`** 图标）。
- **台式机 / 外接鼠标用户**：右键右下角 **`En`** 托盘图标 → 切换到 **`Mode: Hover 0.5s Auto Lookup`**（鼠标停顿 0.5 秒自动查词）。
- **托盘右键菜单**：
  - `Enable Hover Lookup (Alt+Q)`：总开关
  - `Auto Pronounce English (US Voice)`：开关英文自动朗读
  - `Mode: 2-Finger Touchpad Hover`：触摸板双指轻放模式（默认）
  - `Mode: Hover 0.5s Auto Lookup`：停顿 0.5 秒自动查词模式（外接鼠标/台式机）
  - `Open Word History`：打开自动记录的生词本 `vocab_history.md`

---

## 为什么不管指中文还是英文，一律读英文？

核心目的是把日常看屏幕的时间变成无痛的英文沉浸环境：
- **指英文**：直接看懂中文释义 + 听标准美音，不打断阅读心流。
- **指中文**：直接弹出地道英文表达 + 音标 + 当场念出英文，把「中文概念 → 英文单词与读音」建立成条件反射。

---

## 系统兼容性说明

| 系统 / 环境 | 当前状态 | 说明 |
| :--- | :---: | :--- |
| **Windows 11 (x64)** | ✅ 已实测 | 本机 Windows 11 Build 26300 x64 实测通过 |
| **Windows 10 1803+ (x64)** | ✅ 支持 | 需具备系统自带 `.NET Framework 4.x`、`winsqlite3.dll` 与 WinRT OCR |
| **Windows 11 ARM64** | ⚠️ 理论兼容 | 可通过 x64 仿真运行，暂未真机实测，欢迎反馈 |
| **台式机 / 非精确式触摸板笔记本** | ✅ 支持 | 双指轻放依赖 Windows 精确式触摸板（PTP）；非 PTP 设备或外接鼠标请在托盘切至「悬停 0.5 秒自动查词」 |
| **精简版 / 外文版 Windows** | ⚠️ 需补装语言包 | 若缺少 `en-US` 或 `zh-CN` OCR 语言包，图片/非标准控件 OCR 会受限，在「设置 → 时间和语言 → 语言和区域」补装即可 |
| **Windows 10 < 1803 / Win7 / Win8.1 / 32 位 x86** | ❌ 不支持 | 缺少内置 `winsqlite3.dll` 与 `Windows.Media.Ocr` |
| **macOS (Apple Silicon / Intel)** | 🚧 暂未提供 | 当前版本基于 Windows 原生 API，**无法在 Mac 上运行**，非常欢迎提 PR 共建 macOS 版本！ |
| **Linux (X11 / Wayland)** | 🚧 暂未提供 | 暂未支持，欢迎提 PR |

---

## 核心特性（Windows 原生版）

- **双指轻放触发（默认）**：基于 Windows 原生 `WM_INPUT` + `hid.dll` 读取精确式触摸板原始触控包，静止 0.15 秒触发，滚屏防误触。
- **中英双向取词，统一读英文**：
  - **英 → 中**：100% 离线毫秒查 [skywind3000/ECDICT](https://github.com/skywind3000/ECDICT) 77 万词库 + 10 万词形还原表（音标、词性、原型、四六级/考研/托福/雅思/牛津核心标签）。
  - **中 → 英**：优先有道汉英词典（~150ms），短语/新词自动回落 Google 翻译 + 内存缓存；单英文词自动从本地词库补全音标与释义。
  - **美音真人发音**：自动缓存至本地 `audio_cache/`，断网自动降级系统离线英文 TTS。
- **全系统通用取词**：UI Automation + Windows 原生中英双语 OCR（`zh-CN` + `en-US`）双引擎；复合词/文件名（如 `vocab_history.md`、`HoverDict.exe`）按鼠标水平位置精准定位子词。
- **极致轻量，零外部依赖**：单文件 C# 源码，直接用系统自带 `.NET Framework 4.x (csc.exe)` 编译成 **~48 KB** 原生 `.exe`，不装 Electron / Node。

---

## 🤖 Windows 快速安装（或直接发给你的 AI Agent）

> **普通用户最省事的方式**：把这个仓库链接发给你的 AI Agent（Antigravity / Claude Code / Codex / Cursor 等），对它说：  
> **「帮我按照这个仓库的 README，在我的 Windows 电脑上配置并启动 purplenoggin English Dictionary，顺便设成开机自启。」**

### 手动 / Agent 执行步骤（Windows 10 1803+ / Windows 11 x64）

前提：已安装 Git 和 Python 3（仅用于首次构建本地词库 `ecdict.db`）。

1. **克隆仓库**：
   ```powershell
   git clone https://github.com/sunyuchenyaobo/purplenoggin-english-dictionary.git "$HOME\purplenoggin-english-dictionary"
   cd "$HOME\purplenoggin-english-dictionary"
   ```
2. **下载 ECDICT 词库并生成本地离线数据库 `ecdict.db`**（约 10–30 秒，~58 MB）：
   ```powershell
   python build_db.py
   ```
3. **编译 `HoverDict.exe`、启动并加入开机自启**：
   ```powershell
   powershell -ExecutionPolicy Bypass -File build.ps1 -Run -AutoStart
   ```
   *(不需要开机自启可去掉 `-AutoStart`。脚本会自动检查系统版本、SQLite 与 OCR 语言包。)*
4. **确认运行**：右下角托盘出现蓝色 **`En`** 图标即启动成功。

### 常用微调（改 `HoverDict.cs` 后重跑 `build.ps1 -Run`）
- **默认改为自动悬停（无触摸板）**：将 `_ctrlOnlyMode = true;` 改为 `false`。
- **调整双指触发速度**：修改 `IsTwoFingersResting` 中的 `140`（毫秒）和 `dwellMs` 中的 `150`（毫秒）。
- **调整双指滚屏防误触阈值**：修改 `TouchpadTwoFingerTracker.ProcessHidReport` 中的 `dx > 90 || dy > 90`。

---

## 🤝 欢迎提 PR / Commit（特别是 macOS 与 Linux 版本！）

作者主力环境为 Windows，目前没有 Mac 真机来开发和实测 macOS 原生版本。**如果你使用 Mac 或 Linux，非常欢迎直接 Fork、提交 Commit 并发起 Pull Request！**

### macOS 原生版参考实现蓝图（给贡献者 / AI Agent）

如果你想做一个同等极致轻量的 macOS 版本（推荐放到仓库根目录的 `macos/` 下，使用 Swift / SwiftPM，不影响现有 Windows 构建）：

1. **离线词库完全复用**：直接共用根目录 `build_db.py` 生成的 `ecdict.db`（macOS 系统自带 `libsqlite3.dylib`，无需第三方依赖）。
2. **双指轻放触控板触发**：监听触控板多点触控状态（如 `MultitouchSupport.framework` 或触控事件），判定「2 指接触 + 位移小于阈值 + 持续 ≥150ms」触发，手指抬起即隐藏；同时提供菜单栏开关切到「悬停 0.5 秒自动查词」兼容外接鼠标。
3. **屏幕中英取词**：
   - 优先通过 macOS Accessibility API（`AXUIElement`）获取光标下文本；
   - 兜底截取光标周围小图，调用 macOS 原生 **Vision 框架（`VNRecognizeTextRequest`）** 做离线中英混排 OCR（无需额外安装语言包）。
4. **无焦点悬浮卡 & 美音朗读**：
   - 使用 `NSPanel`（`.nonactivatingPanel` + `.floating`）在光标旁弹出，不抢当前窗口焦点；
   - 复用有道美音接口 + 本地 `audio_cache/` 缓存，离线自动回落 `AVSpeechSynthesizer`（或系统 `say`）。
5. **权限说明**：在 `macos/README.md` 写明需要授予的「辅助功能（Accessibility）」与「屏幕录制（Screen Recording）」权限。

### 提 PR 小贴士
- 保持单平台目录独立（例如 `macos/`、`linux/`），不要破坏现有 Windows 一键编译脚本 `build.ps1`。
- PR 描述里请注明你**实测通过的系统版本与设备**（例如 `macOS 15.x / M3 MacBook Air` 或 `Windows 11 ARM64`）。
- 也欢迎提交 Windows 兼容性修复、新词库源、快捷键自定义、发音引擎优化等任意改进。

---

## 致谢与协议

- 离线英汉词库与词形还原数据来自 [skywind3000/ECDICT](https://github.com/skywind3000/ECDICT)（MIT License）。
- 本项目采用 [MIT License](./LICENSE) 开源。
