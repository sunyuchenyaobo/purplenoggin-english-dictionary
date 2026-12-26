# HoverDict — 双指轻放触摸板，中英双向秒查 + 全程英文发音（Windows 原生 48 KB）

**一个极简、零打扰、闲置 0% CPU 的 Windows 全局悬浮词典。**  
把鼠标移到屏幕任意英文或中文上，**双指轻搭在触摸板上不动 0.15 秒**，直接弹出悬浮释义卡并朗读**美式英文真人发音**；手指抬起，卡片秒消失。

---

## 为什么做这个东西（它的意义）

学英语和用英文最大的阻力，不是“不想学”，而是**每次查词、发英文都要切窗口、复制粘贴、打断心流**。

- **看英文内容时**：把 Windows / 浏览器 / 工具调成英文环境，遇到生词不需要划词、不用切词典软件，鼠标指过去、双指轻放触摸板，**0.15 秒看懂 + 听到标准美音**。
- **看/写中文内容时**：想不起某个中文词用英文怎么说？同样把鼠标指到那个中文词上、双指轻放触摸板，**直接给你地道英文 + 音标 + 当场念出英文**。
- **为什么用「双指轻放触摸板」而不是自动悬停或 Ctrl？**
  - 纯自动悬停：平时刷网页/聊微信，鼠标随便一停就乱弹窗，非常烦。
  - 按 `Ctrl` 悬停：和 `Ctrl+C` / `Ctrl+V` / `Ctrl+Tab` 快捷键打架，还得多动一只手。
  - **双指轻放触摸板**：手本来就在触摸板上，轻轻一搭就出、一抬就收；底层通过 Windows 精确式触摸板（PTP）Raw Input 读取手指位移，**正常双指上下滚屏完全不会误触**。
- **为什么不管悬停中文还是英文，一律读英文？**  
  核心目的是**把日常屏幕时间变成无痛的英文沉浸环境**——眼睛看到中文词的同时，耳朵直接建立「中文概念 → 英文读音」的条件反射。

---

## 核心特性

- **双指轻放触发（默认）**：基于 Windows 原生 `WM_INPUT` + `hid.dll` 监听精确式触摸板，双指静止 0.15 秒触发，抬手即收，滚屏防误触；台式机/外接鼠标用户可在右下角托盘切回「悬停 0.5 秒自动查词」。
- **中英双向取词，统一读英文**：
  - **英 → 中**：100% 离线毫秒查 [skywind3000/ECDICT](https://github.com/skywind3000/ECDICT) 77 万词库 + 10 万词形还原表（音标、词性、原型、四六级/考研/托福/雅思/牛津核心标签）。
  - **中 → 英**：自动抓取指针下的中文词/短语，优先走有道汉英词典（~150ms），新词/短语自动回落 Google 翻译 + 内存缓存；单英文词自动从本地词库补全音标与释义。
  - **美音真人发音**：自动缓存到本地 `audio_cache/`，断网自动降级 Windows 系统离线英文 TTS。
- **指哪查哪（全系统通用）**：UI Automation + Windows 原生中英双语 OCR（`zh-CN` + `en-US`）双引擎，支持网页、聊天软件、系统设置、右键菜单、PDF、甚至图片里的文字；遇到 `vocab_history.md`、`HoverDict.exe` 这类复合词/文件名，按指针位置精准定位子词。
- **极致轻量，零外部依赖**：单文件 C# 源码，直接用 Windows 自带的 `.NET Framework 4.x (csc.exe)` 编译成 **~48 KB** 原生 64 位 `.exe`，不装 Node、不装 Electron、闲置 **0% CPU**。

---

## 日常用法

- **查词 & 听英文**：鼠标指到任意英文或中文词 → **双指轻放触摸板不动 0.15 秒** → 弹出卡片并朗读英文 → 手指抬起或移开鼠标自动消失。
- **一键暂停 / 恢复**：按全局快捷键 **`Alt + Q`**（或双击右下角托盘蓝色 **`En`** 图标）。
- **托盘右键菜单**：
  - `Enable Hover Lookup (Alt+Q)`：总开关
  - `Auto Pronounce English (US Voice)`：开关英文自动朗读
  - `Mode: 2-Finger Touchpad Hover`：双指轻放触摸板模式（默认）
  - `Mode: Hover 0.5s Auto Lookup`：停顿 0.5 秒自动查词模式（适合外接鼠标/台式机）
  - `Open Word History`：打开自动记录的生词本 `vocab_history.md`

---

## 🤖 发给你的 AI Agent，一键复现同款配置

> **如果你是普通用户**：直接把这个 GitHub 仓库链接发给你的 AI Agent（Antigravity / Claude Code / Codex / Cursor 等），对它说：  
> **「帮我按照这个仓库的 README，在我的 Windows 电脑上配置并启动一个一模一样的 HoverDict，顺便设成开机自启。」**

### Agent 执行清单（Windows 10 / 11 x64）

前提：Windows 10/11 64 位系统（自带 `.NET Framework 4.x` 和 `winsqlite3.dll`），已安装 Python 3（仅用于首次构建词库），以及 Windows OCR 语言包 `en-US` / `zh-CN`（通常系统自带）。

1. **克隆仓库到本地目录**（例如 `~/hover-dict`）：
   ```powershell
   git clone https://github.com/sunyuchenyaobo/hover-dict.git "$HOME\hover-dict"
   cd "$HOME\hover-dict"
   ```
2. **自动下载 ECDICT 词库并构建本地离线数据库 `ecdict.db`**（约需 10–30 秒，生成 ~58 MB SQLite 库）：
   ```powershell
   python build_db.py
   ```
3. **零依赖编译 `HoverDict.exe`、启动并加入开机自启**：
   ```powershell
   powershell -ExecutionPolicy Bypass -File build.ps1 -Run -AutoStart
   ```
   *(如果不需要开机自启，去掉 `-AutoStart` 即可。)*
4. **验证运行状态**：
   ```powershell
   Get-CimInstance Win32_Process -Filter "Name='HoverDict.exe'" | Select-Object ProcessId, ExecutablePath
   ```
   确认进程存活且系统托盘右下角出现蓝色 **`En`** 图标即完成！

### 个性化微调提示（Agent 可按主人偏好直接改 `HoverDict.cs` 再跑 `build.ps1 -Run`）
- **使用台式机 / 无触摸板**：把 `HoverDict.cs` 中 `_ctrlOnlyMode = true;` 改为 `false`（默认 0.5 秒自动悬停），或者在托盘菜单切换。
- **想调双指静止触发速度**：修改 `HoverDict.cs` 里 `IsTwoFingersResting` 的 `140`（毫秒）和 `dwellMs` 的 `150`（毫秒）。
- **想调双指滚屏防误触灵敏度**：修改 `TouchpadTwoFingerTracker.ProcessHidReport` 中的位移阈值 `dx > 90 || dy > 90`（数值越大越宽容抖动，越小越防滚屏误触）。

---

## 致谢与协议

- 离线英汉词库与词形还原数据来自 [skywind3000/ECDICT](https://github.com/skywind3000/ECDICT)（MIT License）。
- 本项目采用 [MIT License](./LICENSE) 开源。
