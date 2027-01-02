# purplenoggin English Dictionary

**触摸板双指轻放悬停在屏幕任意中文或英文上，直接弹出英文单词与释义，并自动读出美式英文发音。**

一个极简、零打扰、闲置 0% CPU 的桌面全局悬浮词典（Windows 原生版仅 **~64 KB**）。不用划词、不用复制粘贴、不用切窗口，手指抬起，悬浮卡秒消失。

> **📥 普通用户开箱即用（无需 Git / Python / 命令行）**  
> 直接前往 [**Releases 下载最新 Windows 64 位安装包（内置 77 万离线词库）**](https://github.com/purplenoggin/purplenoggin-english-dictionary/releases/latest) → 解压后双击 **`一键安装并开机自启.bat`** 即可（或双击 **`双击直接运行.bat`** 绿色免安装运行）。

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
   git clone https://github.com/purplenoggin/purplenoggin-english-dictionary.git "$HOME\purplenoggin-english-dictionary"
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

## 🍎 macOS 用户怎么用？（喂嘴里版：复制发给你的 AI Agent 现写现调）

> **先说大实话**：作者主力机是 Windows，手头没有 Mac 真机来编译和调测触控板、屏幕录制与辅助功能权限，所以仓库里没有硬塞一份没测过的 Mac 成品代码。  
> **但你完全不用从零折腾**——直接把下面这段 **Prompt 复制发给你的 AI Agent**（Antigravity / Claude Code / Codex / Cursor 等），让它照着本仓库的 Windows 版逻辑和离线词库，在你的 Mac 上直接给你现写一个原生 Swift 版。
>
> ⚠️ **提前打个预防针**：桌面端触控板手势 + 跨应用取词涉及系统权限和手感，**Agent 一次性写出来可能不会 100% 顺手**（比如双指触发太慢/太灵敏、滚屏偶尔误触、卡片样式不够好看）。**完全正常！** 跑起来之后你边用边跟 Agent 微调两三轮，就能调成完全贴合你手感的专属版本。调顺手了也欢迎直接提 PR / Commit 贡献给后面的 Mac 用户！

### 一键复制发给你的 AI Agent（macOS 专用 Prompt）

```text
请帮我参考这个 GitHub 仓库（https://github.com/purplenoggin/purplenoggin-english-dictionary），在我的 Mac 上从零构建一个原生轻量版「purplenoggin English Dictionary」（推荐用 Swift / SwiftPM，放在仓库的 macos/ 目录下，不要装 Electron）。

核心体验必须和仓库里的 Windows 版（HoverDict.cs）对齐：
1. 触发方式：
   - 默认模式：鼠标指到屏幕任意中文或英文上，两根手指轻放在 Mac 触控板上静止约 0.15 秒，立即弹出悬浮词典卡并自动朗读美式英文发音；手指抬起或移开鼠标，卡片立刻消失。正常双指上下滚动页面时绝对不能误触。
   - 备选模式（外接鼠标用户）：菜单栏可切换为「鼠标停顿 0.5 秒自动查词」。
   - 全局快捷键（如 Option+Q）一键暂停/恢复；菜单栏图标支持开关自动朗读、切换模式、打开生词本 vocab_history.md、退出。
2. 词库与中英双向逻辑（直接复用仓库）：
   - 先克隆仓库并运行 `python3 build_db.py` 生成离线词库 `ecdict.db`，Swift 端直接用 macOS 系统自带的 `libsqlite3` 查询（英→中毫秒离线查询 + lemmas 词形还原）。
   - 参考 `HoverDict.cs` 的取词与查词策略：
     * 悬停英文：查离线 `ecdict.db`（支持词形还原、复合词/文件名/驼峰词按鼠标水平位置定位子词），显示音标、释义、原型、考纲标签，并朗读美式英文。
     * 悬停中文：优先请求有道汉英 suggest，失败回落 Google 翻译并做内存缓存；如果译文是单个英文词，再去本地 `ecdict.db` 补全音标和释义；同样朗读对应的英文发音！
3. macOS 底层技术栈建议：
   - 触控板双指轻放检测：通过 macOS `MultitouchSupport.framework`（私有框架动态加载）或触控事件读取实时触点数和坐标位移，区分「双指静止」与「双指滚动」。
   - 屏幕取词双引擎：优先用 Accessibility API (`AXUIElement`) 取光标下文本；拿不到时截取光标附近小图，调用 macOS 原生 Vision 框架 (`VNRecognizeTextRequest`，设置中英文识别 `["zh-Hans", "en-US"]`) 离线 OCR，按光标坐标命中最近词。
   - 无焦点悬浮卡：使用 `NSPanel`（`.nonactivatingPanel` + `.floating` + 暗色圆角卡片），弹出时不抢当前窗口焦点。
   - 美音朗读：优先下载有道美音 MP3 并缓存到本地 `audio_cache/` 用 `AVAudioPlayer` 播放，断网或超时自动降级到 `AVSpeechSynthesizer`（en-US）离线朗读。
4. 交付要求：
   - 帮我编译、打包成可运行的 macOS App（或菜单栏二进制），并明确告诉我需要去「系统设置 → 隐私与安全性」里勾选哪两项权限（「辅助功能」和「屏幕录制」）。
   - 启动后陪我一起做一次实测（分别指一个英文词和一个中文词），如果触发手感、OCR 精准度或窗口样式不理想，再帮我迭代微调。
```

### 跑起来之后的常用微调话术（直接复制跟你的 Agent 说）
- **感觉触发太慢 / 太容易误触**：「把双指静止触发时间从 150ms 改成 100ms（或 200ms），双指滚屏位移判定阈值调严/调宽一点。」
- **滚网页时偶尔弹窗**：「双指刚放上去的前 150ms 内只要纵向位移超过阈值，就锁定本次接触不再弹窗，直到两根手指完全抬起再重置。」
- **中文取词太短或太长**：「调整 OCR 中文滑窗候选逻辑，优先匹配 2~4 字常见词组，参考 `HoverDict.cs` 里的 `BuildChineseWindowCandidates`。」
- **想开机自启**：「帮我把这个 App 加到 macOS 的登录项（Login Items / LaunchAgent）里，开机自动在菜单栏静默启动。」

---

## 🤝 欢迎提 PR / Commit（macOS / Linux / 更多机型）

如果你已经用上面的 Prompt 在 Mac（或 Linux）上调出了顺手的版本，非常欢迎直接 Fork、提交 Commit 并发起 Pull Request！

### 提 PR 小贴士
- 保持单平台目录独立（例如 `macos/`、`linux/`），不要破坏现有 Windows 一键编译脚本 `build.ps1`。
- PR 描述里请注明你**实测通过的系统版本与设备**（例如 `macOS 15.x / M3 MacBook Air` 或 `Windows 11 ARM64`）。
- 在 `macos/README.md` 写明编译命令与「辅助功能 / 屏幕录制」权限开启步骤即可。
- 也欢迎提交 Windows 兼容性修复、新词库源、快捷键自定义、发音引擎优化等任意改进。

---

## 致谢与协议

- 离线英汉词库与词形还原数据来自 [skywind3000/ECDICT](https://github.com/skywind3000/ECDICT)（MIT License）。
- 本项目采用 [MIT License](./LICENSE) 开源。
