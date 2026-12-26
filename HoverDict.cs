using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Automation;
using System.Windows.Automation.Text;
using System.Windows.Forms;
using Windows.Globalization;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

namespace HoverDictApp
{
    internal static class NativeMethods
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct POINT { public int X; public int Y; }

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr dpiFlag);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        [DllImport("user32.dll")]
        public static extern int SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool bRedraw);

        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        public static extern int mciSendStringW(string command, StringBuilder buffer, int bufferSize, IntPtr hwndCallback);

        public const int VK_CONTROL = 0x11;
        public const int VK_MENU = 0x12; // Alt
        public const int VK_LBUTTON = 0x01;
        public const int VK_RBUTTON = 0x02;
        public const uint MOD_ALT = 0x0001;
        public const uint MOD_NOREPEAT = 0x4000;
        public const int WM_HOTKEY = 0x0312;
        public const int WM_INPUT = 0x00FF;

        public const uint RIDEV_INPUTSINK = 0x00000100;
        public const uint RID_INPUT = 0x10000003;
        public const uint RIDI_PREPARSEDDATA = 0x20000005;
        public const uint RIM_TYPEHID = 2;
        public const int HIDP_STATUS_SUCCESS = 0x00110000;

        [StructLayout(LayoutKind.Sequential)]
        public struct RAWINPUTDEVICE
        {
            public ushort usUsagePage;
            public ushort usUsage;
            public uint dwFlags;
            public IntPtr hwndTarget;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RAWINPUTHEADER
        {
            public uint dwType;
            public uint dwSize;
            public IntPtr hDevice;
            public IntPtr wParam;
        }

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterRawInputDevices(RAWINPUTDEVICE[] pRawInputDevices, uint uiNumDevices, uint cbSize);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint GetRawInputData(IntPtr hRawInput, uint uiCommand, IntPtr pData, ref uint pcbSize, uint cbSizeHeader);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint GetRawInputDeviceInfo(IntPtr hDevice, uint uiCommand, IntPtr pData, ref uint pcbSize);

        [DllImport("hid.dll")]
        public static extern int HidP_GetUsageValue(int ReportType, ushort UsagePage, ushort LinkCollection, ushort Usage, out uint UsageValue, IntPtr PreparsedData, IntPtr Report, uint ReportLength);

        [DllImport("hid.dll")]
        public static extern int HidP_GetUsages(int ReportType, ushort UsagePage, ushort LinkCollection, [Out] ushort[] UsageList, ref uint UsageLength, IntPtr PreparsedData, IntPtr Report, uint ReportLength);

        public const int SW_SHOWNOACTIVATE = 4;
        public const int SW_HIDE = 0;
        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_SHOWWINDOW = 0x0040;

        // WinSQLite3 (built into Windows 10/11 System32\winsqlite3.dll)
        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int sqlite3_open_v2(byte[] filename, out IntPtr ppDb, int flags, IntPtr zVfs);

        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int sqlite3_close(IntPtr db);

        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int sqlite3_prepare_v2(IntPtr db, byte[] zSql, int nByte, out IntPtr ppStmt, IntPtr pzTail);

        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int sqlite3_bind_text(IntPtr pStmt, int idx, byte[] val, int nByte, IntPtr destructor);

        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int sqlite3_step(IntPtr pStmt);

        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr sqlite3_column_text(IntPtr pStmt, int iCol);

        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int sqlite3_column_bytes(IntPtr pStmt, int iCol);

        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int sqlite3_reset(IntPtr pStmt);

        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int sqlite3_clear_bindings(IntPtr pStmt);

        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int sqlite3_finalize(IntPtr pStmt);
    }

    internal sealed class DictEntry
    {
        public string Word;
        public string SpeakText;
        public string Phonetic;
        public string Translation;
        public string Tags;
        public string RootWord;
        public string RootPhonetic;
        public string RootTranslation;
    }

    internal sealed class OfflineDictionary : IDisposable
    {
        private IntPtr _db = IntPtr.Zero;
        private IntPtr _stmtWord = IntPtr.Zero;
        private IntPtr _stmtLemma = IntPtr.Zero;
        private readonly object _sync = new object();

        public OfflineDictionary(string dbPath)
        {
            byte[] pathBytes = NullTerminatedUtf8(dbPath);
            int rc = NativeMethods.sqlite3_open_v2(pathBytes, out _db, 0x00000001 /* READONLY */, IntPtr.Zero);
            if (rc != 0 || _db == IntPtr.Zero)
                throw new InvalidOperationException("Failed to open ecdict.db: rc=" + rc);

            byte[] sql1 = NullTerminatedUtf8("SELECT word, phonetic, translation, tags, root FROM words WHERE k = ? LIMIT 1;");
            if (NativeMethods.sqlite3_prepare_v2(_db, sql1, -1, out _stmtWord, IntPtr.Zero) != 0)
                throw new InvalidOperationException("Failed to prepare word query.");

            byte[] sql2 = NullTerminatedUtf8("SELECT root FROM lemmas WHERE k = ? LIMIT 1;");
            if (NativeMethods.sqlite3_prepare_v2(_db, sql2, -1, out _stmtLemma, IntPtr.Zero) != 0)
                throw new InvalidOperationException("Failed to prepare lemma query.");
        }

        private static byte[] NullTerminatedUtf8(string s)
        {
            int len = Encoding.UTF8.GetByteCount(s);
            byte[] buf = new byte[len + 1];
            Encoding.UTF8.GetBytes(s, 0, s.Length, buf, 0);
            buf[len] = 0;
            return buf;
        }

        private static string ReadColumnUtf8(IntPtr stmt, int col)
        {
            IntPtr ptr = NativeMethods.sqlite3_column_text(stmt, col);
            if (ptr == IntPtr.Zero) return "";
            int len = NativeMethods.sqlite3_column_bytes(stmt, col);
            if (len <= 0) return "";
            byte[] buf = new byte[len];
            Marshal.Copy(ptr, buf, 0, len);
            return Encoding.UTF8.GetString(buf);
        }

        private bool QueryRawWord(string keyLower, out string word, out string phonetic, out string translation, out string tags, out string root)
        {
            word = phonetic = translation = tags = root = "";
            NativeMethods.sqlite3_reset(_stmtWord);
            NativeMethods.sqlite3_clear_bindings(_stmtWord);
            byte[] kb = Encoding.UTF8.GetBytes(keyLower);
            NativeMethods.sqlite3_bind_text(_stmtWord, 1, kb, kb.Length, new IntPtr(-1));
            if (NativeMethods.sqlite3_step(_stmtWord) == 100 /* SQLITE_ROW */)
            {
                word = ReadColumnUtf8(_stmtWord, 0);
                phonetic = ReadColumnUtf8(_stmtWord, 1);
                translation = ReadColumnUtf8(_stmtWord, 2);
                tags = ReadColumnUtf8(_stmtWord, 3);
                root = ReadColumnUtf8(_stmtWord, 4);
                return true;
            }
            return false;
        }

        private string QueryLemma(string keyLower)
        {
            NativeMethods.sqlite3_reset(_stmtLemma);
            NativeMethods.sqlite3_clear_bindings(_stmtLemma);
            byte[] kb = Encoding.UTF8.GetBytes(keyLower);
            NativeMethods.sqlite3_bind_text(_stmtLemma, 1, kb, kb.Length, new IntPtr(-1));
            if (NativeMethods.sqlite3_step(_stmtLemma) == 100)
                return ReadColumnUtf8(_stmtLemma, 0);
            return "";
        }

        public DictEntry Lookup(string rawToken)
        {
            if (string.IsNullOrWhiteSpace(rawToken)) return null;
            string clean = CleanToken(rawToken);
            if (clean.Length < 2 || clean.Length > 36) return null;

            string lower = clean.ToLowerInvariant();
            lock (_sync)
            {
                string w, ph, tr, tg, rt;
                if (QueryRawWord(lower, out w, out ph, out tr, out tg, out rt))
                {
                    DictEntry entry = new DictEntry { Word = w, Phonetic = ph, Translation = tr, Tags = tg };
                    string rootCandidate = !string.IsNullOrEmpty(rt) ? rt : QueryLemma(lower);
                    if (!string.IsNullOrEmpty(rootCandidate) && !string.Equals(rootCandidate, lower, StringComparison.OrdinalIgnoreCase))
                    {
                        string rw, rph, rtr, rtg, rrt;
                        if (QueryRawWord(rootCandidate.ToLowerInvariant(), out rw, out rph, out rtr, out rtg, out rrt))
                        {
                            entry.RootWord = rw;
                            entry.RootPhonetic = rph;
                            entry.RootTranslation = rtr;
                            if (string.IsNullOrEmpty(entry.Phonetic)) entry.Phonetic = rph;
                            if (string.IsNullOrEmpty(entry.Tags)) entry.Tags = rtg;
                        }
                    }
                    return entry;
                }

                // Try lemma table or rule-based stemming
                foreach (string stem in GetCandidateStems(lower))
                {
                    if (QueryRawWord(stem, out w, out ph, out tr, out tg, out rt))
                    {
                        return new DictEntry
                        {
                            Word = clean,
                            Phonetic = ph,
                            Translation = tr,
                            Tags = tg,
                            RootWord = w
                        };
                    }
                }
            }
            return null;
        }

        private IEnumerable<string> GetCandidateStems(string lower)
        {
            string lem = QueryLemma(lower);
            if (!string.IsNullOrEmpty(lem))
                yield return lem.ToLowerInvariant();

            if (lower.EndsWith("ies") && lower.Length > 4)
                yield return lower.Substring(0, lower.Length - 3) + "y";
            if (lower.EndsWith("es") && lower.Length > 3)
            {
                yield return lower.Substring(0, lower.Length - 2);
                yield return lower.Substring(0, lower.Length - 1);
            }
            if (lower.EndsWith("s") && !lower.EndsWith("ss") && lower.Length > 3)
                yield return lower.Substring(0, lower.Length - 1);
            if (lower.EndsWith("ied") && lower.Length > 4)
                yield return lower.Substring(0, lower.Length - 3) + "y";
            if (lower.EndsWith("ed") && lower.Length > 3)
            {
                string b = lower.Substring(0, lower.Length - 2);
                yield return b;
                yield return b + "e";
                if (b.Length > 2 && b[b.Length - 1] == b[b.Length - 2])
                    yield return b.Substring(0, b.Length - 1);
            }
            if (lower.EndsWith("ing") && lower.Length > 4)
            {
                string b = lower.Substring(0, lower.Length - 3);
                yield return b;
                yield return b + "e";
                if (b.Length > 2 && b[b.Length - 1] == b[b.Length - 2])
                    yield return b.Substring(0, b.Length - 1);
            }
            if (lower.EndsWith("ly") && lower.Length > 4)
                yield return lower.Substring(0, lower.Length - 2);
            if (lower.EndsWith("er") && lower.Length > 4)
            {
                yield return lower.Substring(0, lower.Length - 2);
                yield return lower.Substring(0, lower.Length - 1);
            }
            if (lower.EndsWith("est") && lower.Length > 5)
            {
                yield return lower.Substring(0, lower.Length - 3);
                yield return lower.Substring(0, lower.Length - 2);
            }
            // Text-box blinking vertical caret '|' next to a word (e.g. "mean|") often OCRs as trailing/leading 'l' or 'i'
            if (lower.Length >= 4 && (lower[lower.Length - 1] == 'l' || lower[lower.Length - 1] == 'i'))
                yield return lower.Substring(0, lower.Length - 1);
            if (lower.Length >= 5 && (lower[0] == 'l' || lower[0] == 'i'))
                yield return lower.Substring(1);
        }

        private static readonly Regex WordCleanupRegex = new Regex(@"^[^A-Za-z]+|[^A-Za-z]+$", RegexOptions.Compiled);
        private static readonly Regex ValidWordRegex = new Regex(@"^[A-Za-z][A-Za-z'\-]{1,34}$", RegexOptions.Compiled);

        public static string CleanToken(string token)
        {
            if (string.IsNullOrEmpty(token)) return "";
            string s = WordCleanupRegex.Replace(token.Trim(), "");
            if (s.EndsWith("'s", StringComparison.OrdinalIgnoreCase) || s.EndsWith("’s", StringComparison.OrdinalIgnoreCase))
                s = s.Substring(0, s.Length - 2);
            if (!ValidWordRegex.IsMatch(s)) return "";
            return s;
        }

        // Given any raw token (e.g. "vocab_history.md", "HoverDict.exe", "non-blocking", "c:\Users\hover-dict\README.md")
        // and horizontal ratio [0..1] of the cursor inside the token's bounding box, returns ordered lookup candidates.
        public static List<string> ExtractCandidatesAtRatio(string rawText, double ratio)
        {
            List<string> candidates = new List<string>();
            if (string.IsNullOrWhiteSpace(rawText)) return candidates;

            string trimmed = rawText.Trim();
            double charPos = Math.Max(0, Math.Min(trimmed.Length - 0.01, ratio * trimmed.Length));

            // 1. If the entire cleaned token is a valid word or hyphenated word (e.g. "up-to-date", "uninstall"), try it first
            //    ONLY when it doesn't contain path/file separators (_, ., /, \)
            if (trimmed.IndexOfAny(new[] { '_', '.', '/', '\\', ':' }) < 0)
            {
                string whole = CleanToken(trimmed);
                if (!string.IsNullOrEmpty(whole))
                    candidates.Add(whole);
            }

            // 2. Find all alphabetic word spans [A-Za-z]{2,} (including contractions like don't)
            MatchCollection alphaSpans = Regex.Matches(trimmed, @"[A-Za-z]{2,}(?:'[A-Za-z]+)?");
            Match bestSpan = null;
            double bestDist = double.MaxValue;
            foreach (Match m in alphaSpans)
            {
                double start = m.Index;
                double end = m.Index + m.Length;
                double dist = 0;
                if (charPos < start) dist = start - charPos;
                else if (charPos > end) dist = charPos - end;
                if (dist < bestDist)
                {
                    bestDist = dist;
                    bestSpan = m;
                }
            }

            if (bestSpan != null)
            {
                string spanVal = bestSpan.Value;
                if ( spanVal.EndsWith("'s", StringComparison.OrdinalIgnoreCase) )
                    spanVal = spanVal.Substring(0, spanVal.Length - 2);

                // Check if spanVal itself is camelCase (e.g. "AmneziaWG", "SangforPWEx", "HoverDict")
                MatchCollection camelMatches = Regex.Matches(spanVal, @"[A-Z]?[a-z]{2,}|[A-Z]{2,}(?![a-z])");
                if (camelMatches.Count >= 2)
                {
                    double localPos = Math.Max(0, Math.Min(spanVal.Length - 0.01, charPos - bestSpan.Index));
                    Match hoveredHump = null;
                    double bestHumpDist = double.MaxValue;
                    foreach (Match cm in camelMatches)
                    {
                        if (cm.Length < 3) continue; // Ignore 2-letter suffixes like "WG" in "AmneziaWG" or "Ex" in "SangforPWEx"
                        double d = 0;
                        if (localPos < cm.Index) d = cm.Index - localPos;
                        else if (localPos > cm.Index + cm.Length) d = localPos - (cm.Index + cm.Length);
                        if (d < bestHumpDist)
                        {
                            bestHumpDist = d;
                            hoveredHump = cm;
                        }
                    }
                    // Put ONLY the whole camelCase identifier and the EXACT hump under the cursor!
                    // NEVER dump sibling humps (like "WG" in "AmneziaWG" or "Ex" in "SangforPWEx")!
                    AddUnique(candidates, spanVal);
                    if (hoveredHump != null)
                        AddUnique(candidates, hoveredHump.Value);
                }
                else
                {
                    AddUnique(candidates, spanVal);
                }
            }

            // NEVER dump unhovered sibling spans (e.g. ".md" or "history" when hovering on "vocab")!
            return candidates;
        }

        public static bool ContainsCjk(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c >= '\u4e00' && c <= '\u9fff') return true;
            }
            return false;
        }

        public static List<string> ExtractChineseCandidatesAtRatio(string rawText, double ratio)
        {
            List<string> candidates = new List<string>();
            if (string.IsNullOrWhiteSpace(rawText)) return candidates;

            string trimmed = rawText.Trim();
            double charPos = Math.Max(0, Math.Min(trimmed.Length - 0.01, ratio * trimmed.Length));

            MatchCollection cjkSpans = Regex.Matches(trimmed, @"[\u4e00-\u9fff]+");
            Match bestSpan = null;
            double bestDist = double.MaxValue;
            foreach (Match m in cjkSpans)
            {
                double start = m.Index;
                double end = m.Index + m.Length;
                double dist = 0;
                if (charPos < start) dist = start - charPos;
                else if (charPos > end) dist = charPos - end;
                if (dist < bestDist)
                {
                    bestDist = dist;
                    bestSpan = m;
                }
            }

            if (bestSpan == null) return candidates;
            string span = bestSpan.Value;
            int localIdx = (int)Math.Floor(charPos - bestSpan.Index);
            if (localIdx < 0) localIdx = 0;
            if (localIdx >= span.Length) localIdx = span.Length - 1;

            BuildChineseWindowCandidates(span, localIdx, candidates);
            return candidates;
        }

        public static void BuildChineseWindowCandidates(string span, int localIdx, List<string> candidates)
        {
            if (string.IsNullOrEmpty(span)) return;
            if (localIdx < 0) localIdx = 0;
            if (localIdx >= span.Length) localIdx = span.Length - 1;

            if (span.Length <= 6)
            {
                AddUniqueAny(candidates, span);
            }

            // 2-char word starting at cursor, then ending at cursor
            if (localIdx + 2 <= span.Length)
                AddUniqueAny(candidates, span.Substring(localIdx, 2));
            if (localIdx - 1 >= 0 && localIdx + 1 <= span.Length)
                AddUniqueAny(candidates, span.Substring(localIdx - 1, 2));

            // 3-4 char phrase around cursor
            if (span.Length >= 3)
            {
                int s3 = Math.Max(0, Math.Min(localIdx, span.Length - 3));
                AddUniqueAny(candidates, span.Substring(s3, 3));
            }
            if (span.Length >= 4)
            {
                int s4 = Math.Max(0, Math.Min(localIdx - 1, span.Length - 4));
                if (s4 < 0) s4 = 0;
                AddUniqueAny(candidates, span.Substring(s4, 4));
            }

            // Longer phrase window (up to 6 chars) if the continuous run is long
            if (span.Length > 6)
            {
                int s6 = Math.Max(0, Math.Min(localIdx - 2, span.Length - 6));
                AddUniqueAny(candidates, span.Substring(s6, 6));
            }

            // Single char fallback only if the whole span is 1 char
            if (span.Length == 1)
                AddUniqueAny(candidates, span);
        }

        private static void AddUniqueAny(List<string> list, string val)
        {
            if (string.IsNullOrEmpty(val)) return;
            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(list[i], val, StringComparison.OrdinalIgnoreCase))
                    return;
            }
            list.Add(val);
        }

        private static void AddUnique(List<string> list, string val)
        {
            if (string.IsNullOrEmpty(val) || val.Length < 2) return;
            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(list[i], val, StringComparison.OrdinalIgnoreCase))
                    return;
            }
            list.Add(val);
        }

        public void Dispose()
        {
            if (_stmtWord != IntPtr.Zero) { NativeMethods.sqlite3_finalize(_stmtWord); _stmtWord = IntPtr.Zero; }
            if (_stmtLemma != IntPtr.Zero) { NativeMethods.sqlite3_finalize(_stmtLemma); _stmtLemma = IntPtr.Zero; }
            if (_db != IntPtr.Zero) { NativeMethods.sqlite3_close(_db); _db = IntPtr.Zero; }
        }
    }

    internal sealed class ScreenWordExtractor
    {
        private readonly OcrEngine _ocrEn;
        private readonly OcrEngine _ocrZh;

        public ScreenWordExtractor()
        {
            try
            {
                Language en = new Language("en-US");
                if (OcrEngine.IsLanguageSupported(en))
                    _ocrEn = OcrEngine.TryCreateFromLanguage(en);
            }
            catch { }
            try
            {
                Language zh = new Language("zh-CN");
                if (OcrEngine.IsLanguageSupported(zh))
                    _ocrZh = OcrEngine.TryCreateFromLanguage(zh);
            }
            catch { }
            if (_ocrEn == null)
                _ocrEn = OcrEngine.TryCreateFromUserProfileLanguages();
        }

        public List<string> ExtractCandidatesAt(int screenX, int screenY, StringBuilder diagLog = null)
        {
            List<string> results = new List<string>();

            // Tier 1: Fast UI Automation TextPattern or pure single-word leaf control Name (100ms timeout guard)
            List<string> uiaCands = TryExtractViaUiaWithTimeout(screenX, screenY, 100, diagLog);
            if (uiaCands != null && uiaCands.Count > 0)
            {
                foreach (string c in uiaCands)
                    if (!results.Contains(c)) results.Add(c);
                return results;
            }

            // Tier 2: Single-capture Dual OCR (runs both zh-CN and en-US on the same bitmap!)
            // On mixed Chinese+English lines (e.g. "都要mean mean|的"), en-US OCR hallucinates adjacent Chinese strokes
            // ("的" -> "fi" => "meanfi"), whereas zh-CN OCR natively segments CJK from English ("mean")!
            List<string> dualCands = TryExtractViaDualOcr(screenX, screenY, diagLog);
            if (dualCands != null)
            {
                foreach (string c in dualCands)
                    if (!results.Contains(c)) results.Add(c);
            }

            return results;
        }

        private List<string> TryExtractViaUiaWithTimeout(int x, int y, int timeoutMs, StringBuilder diagLog)
        {
            Task<List<string>> t = Task.Run(() =>
            {
                try
                {
                    System.Windows.Point pt = new System.Windows.Point(x, y);
                    AutomationElement el = AutomationElement.FromPoint(pt);
                    if (el == null) return null;

                    ControlType ct = el.Current.ControlType;
                    System.Windows.Rect br = el.Current.BoundingRectangle;
                    if (diagLog != null)
                        diagLog.AppendLine("UIA ControlType=" + (ct != null ? ct.ProgrammaticName : "null") + " Name='" + el.Current.Name + "' Rect=" + br);

                    object patObj;
                    if (el.TryGetCurrentPattern(TextPattern.Pattern, out patObj))
                    {
                        TextPattern tp = (TextPattern)patObj;
                        TextPatternRange ptRange = tp.RangeFromPoint(pt);
                        if (ptRange != null)
                        {
                            TextPatternRange wordRange = ptRange.Clone();
                            wordRange.ExpandToEnclosingUnit(TextUnit.Word);
                            string text = wordRange.GetText(96);
                            if (!string.IsNullOrWhiteSpace(text))
                            {
                                double ratio = -1.0;
                                // 1. Measure exact pixel bounding box of the text range itself (excludes any sibling icons/padding!)
                                try
                                {
                                    System.Windows.Rect[] rects = wordRange.GetBoundingRectangles();
                                    if (rects != null && rects.Length > 0 && rects[0].Width > 1)
                                    {
                                        // Verify cursor is actually near this text rectangle
                                        System.Windows.Rect wr = rects[0];
                                        if (x >= wr.Left - 8 && x <= wr.Right + 8 && y >= wr.Top - 8 && y <= wr.Bottom + 8)
                                        {
                                            ratio = Math.Max(0.0, Math.Min(1.0, (x - wr.Left) / wr.Width));
                                        }
                                        else
                                        {
                                            return null;
                                        }
                                    }
                                }
                                catch { }

                                // 2. Fallback: exact character offset from word start to ptRange
                                if (ratio < 0)
                                {
                                    try
                                    {
                                        TextPatternRange prefix = wordRange.Clone();
                                        prefix.MoveEndpointByRange(TextPatternRangeEndpoint.End, ptRange, TextPatternRangeEndpoint.Start);
                                        string pStr = prefix.GetText(96);
                                        if (pStr != null && text.Length > 0)
                                            ratio = Math.Max(0.0, Math.Min(1.0, (pStr.Length + 0.5) / text.Length));
                                    }
                                    catch { }
                                }

                                // If token is compound (e.g. vocab_history.md) and we couldn't get exact sub-word ratio from UIA,
                                // return null so Tier 2 OCR measures exact glyph pixels!
                                bool isCompound = text.IndexOfAny(new[] { '_', '.', '/', '\\', ':' }) >= 0 ||
                                                  Regex.Matches(text, @"[A-Z]?[a-z]{2,}|[A-Z]{2,}(?![a-z])").Count >= 2;
                                if (isCompound && ratio < 0)
                                    return null;

                                if (diagLog != null) diagLog.AppendLine("UIA TextPattern Word='" + text + "' ratio=" + ratio.ToString("F2"));
                                double rVal = ratio >= 0 ? ratio : 0.5;
                                List<string> cands = OfflineDictionary.ExtractCandidatesAtRatio(text, rVal);
                                if (cands.Count > 0) return cands;
                                if (OfflineDictionary.ContainsCjk(text))
                                {
                                    List<string> zhCands = OfflineDictionary.ExtractChineseCandidatesAtRatio(text, rVal);
                                    if (zhCands.Count > 0) return zhCands;
                                }
                            }
                        }
                    }

                    // Leaf control shortcut ONLY for pure single simple words (e.g. "Personalize", "Properties", "Uninstall")
                    // or short pure Chinese UI labels (e.g. "保存", "设置", "发送")!
                    // For compound names like "vocab_history.md" or "HoverDict.exe" (whose button/link rect often includes a leading icon!),
                    // skip this shortcut so Tier 2 OCR measures the exact letter glyph bounding box without icon offset!
                    bool isLeafControl = ct == ControlType.Button || ct == ControlType.MenuItem ||
                                         ct == ControlType.TabItem || ct == ControlType.Hyperlink ||
                                         ct == ControlType.CheckBox || ct == ControlType.RadioButton ||
                                         ct == ControlType.ListItem || ct == ControlType.TreeItem ||
                                         ct == ControlType.Text;
                    if (isLeafControl && !br.IsEmpty && br.Width > 4 && br.Width <= 260 && br.Height > 4 && br.Height <= 52)
                    {
                        string name = el.Current.Name;
                        if (!string.IsNullOrWhiteSpace(name))
                        {
                            string trimmed = name.Trim();
                            if (trimmed.Contains("&") && !trimmed.Contains(" "))
                                trimmed = trimmed.Replace("&", "");

                            bool isSimpleSingleWord = Regex.IsMatch(trimmed, @"^[A-Za-z][A-Za-z'\-]{1,30}$") &&
                                                      Regex.Matches(trimmed, @"[A-Z]?[a-z]{2,}|[A-Z]{2,}(?![a-z])").Count <= 1;
                            if (isSimpleSingleWord)
                            {
                                string single = OfflineDictionary.CleanToken(trimmed);
                                if (!string.IsNullOrEmpty(single))
                                    return new List<string> { single };
                            }

                            if (Regex.IsMatch(trimmed, @"^[\u4e00-\u9fff]{1,8}$"))
                            {
                                double rVal = br.Width > 1 ? Math.Max(0.0, Math.Min(1.0, (x - br.Left) / br.Width)) : 0.5;
                                List<string> zhCands = OfflineDictionary.ExtractChineseCandidatesAtRatio(trimmed, rVal);
                                if (zhCands.Count > 0) return zhCands;
                            }
                        }
                    }
                }
                catch { }
                return null;
            });

            if (t.Wait(timeoutMs))
                return t.Result;
            return null;
        }

        private static List<string> PickBestWordFromOcrResult(OcrResult res, double targetX, double targetY, StringBuilder diagLog, string tag, out bool hasCjk)
        {
            hasCjk = false;
            if (res == null || res.Lines == null) return null;

            OcrWord bestOcrWord = null;
            double bestDistSq = double.MaxValue;
            const double maxTol = 18.0;

            foreach (OcrLine line in res.Lines)
            {
                if (!hasCjk && !string.IsNullOrEmpty(line.Text) && Regex.IsMatch(line.Text, @"[\u4e00-\u9fff]"))
                    hasCjk = true;

                foreach (OcrWord w in line.Words)
                {
                    var r = w.BoundingRect;
                    if (diagLog != null)
                        diagLog.AppendLine(string.Format("OCR[{0}] '{1}' rect=({2:F0},{3:F0},{4:F0}x{5:F0}) target=({6:F0},{7:F0})", tag, w.Text, r.X, r.Y, r.Width, r.Height, targetX, targetY));

                    if (!hasCjk && Regex.IsMatch(w.Text, @"[\u4e00-\u9fff]"))
                        hasCjk = true;

                    if (!Regex.IsMatch(w.Text, @"[A-Za-z]{2,}"))
                        continue;

                    double dx = 0;
                    if (targetX < r.X) dx = r.X - targetX;
                    else if (targetX > r.X + r.Width) dx = targetX - (r.X + r.Width);

                    double dy = 0;
                    if (targetY < r.Y) dy = r.Y - targetY;
                    else if (targetY > r.Y + r.Height) dy = targetY - (r.Y + r.Height);

                    if (dx <= maxTol && dy <= maxTol)
                    {
                        double d2 = dx * dx + dy * dy;
                        if (d2 < bestDistSq)
                        {
                            bestOcrWord = w;
                            bestDistSq = d2;
                        }
                    }
                }
            }

            if (bestOcrWord != null)
            {
                var br = bestOcrWord.BoundingRect;
                double ratio = br.Width > 0 ? Math.Max(0.0, Math.Min(1.0, (targetX - br.X) / br.Width)) : 0.5;
                return OfflineDictionary.ExtractCandidatesAtRatio(bestOcrWord.Text, ratio);
            }
            return null;
        }

        private static List<string> PickBestChineseFromOcrResult(OcrResult res, double targetX, double targetY)
        {
            if (res == null || res.Lines == null) return null;

            OcrLine bestLine = null;
            int bestWordIdx = -1;
            double bestDistSq = double.MaxValue;
            const double maxTol = 18.0;

            foreach (OcrLine line in res.Lines)
            {
                for (int i = 0; i < line.Words.Count; i++)
                {
                    OcrWord w = line.Words[i];
                    if (!OfflineDictionary.ContainsCjk(w.Text))
                        continue;

                    var r = w.BoundingRect;
                    double dx = 0;
                    if (targetX < r.X) dx = r.X - targetX;
                    else if (targetX > r.X + r.Width) dx = targetX - (r.X + r.Width);

                    double dy = 0;
                    if (targetY < r.Y) dy = r.Y - targetY;
                    else if (targetY > r.Y + r.Height) dy = targetY - (r.Y + r.Height);

                    if (dx <= maxTol && dy <= maxTol)
                    {
                        double d2 = dx * dx + dy * dy;
                        if (d2 < bestDistSq)
                        {
                            bestDistSq = d2;
                            bestLine = line;
                            bestWordIdx = i;
                        }
                    }
                }
            }

            if (bestLine == null || bestWordIdx < 0) return null;

            // Merge contiguous CJK OcrWords on the same line around bestWordIdx
            int left = bestWordIdx;
            while (left > 0)
            {
                OcrWord prev = bestLine.Words[left - 1];
                OcrWord curr = bestLine.Words[left];
                if (!Regex.IsMatch(prev.Text, @"^[\u4e00-\u9fff]+$")) break;
                double gap = curr.BoundingRect.X - (prev.BoundingRect.X + prev.BoundingRect.Width);
                double charW = Math.Max(12.0, curr.BoundingRect.Width / Math.Max(1, curr.Text.Length));
                if (gap > charW * 0.9) break;
                left--;
            }

            int right = bestWordIdx;
            while (right + 1 < bestLine.Words.Count)
            {
                OcrWord curr = bestLine.Words[right];
                OcrWord next = bestLine.Words[right + 1];
                if (!Regex.IsMatch(next.Text, @"^[\u4e00-\u9fff]+$")) break;
                double gap = next.BoundingRect.X - (curr.BoundingRect.X + curr.BoundingRect.Width);
                double charW = Math.Max(12.0, curr.BoundingRect.Width / Math.Max(1, curr.Text.Length));
                if (gap > charW * 0.9) break;
                right++;
            }

            StringBuilder sb = new StringBuilder();
            int cursorCharIdx = 0;
            for (int i = left; i <= right; i++)
            {
                string piece = Regex.Replace(bestLine.Words[i].Text, @"[^\u4e00-\u9fff]", "");
                if (i == bestWordIdx)
                {
                    var br = bestLine.Words[i].BoundingRect;
                    double ratio = br.Width > 0 ? Math.Max(0.0, Math.Min(0.99, (targetX - br.X) / br.Width)) : 0.5;
                    cursorCharIdx = sb.Length + (int)Math.Floor(ratio * piece.Length);
                }
                sb.Append(piece);
            }

            string mergedZh = sb.ToString();
            if (string.IsNullOrEmpty(mergedZh)) return null;

            List<string> cands = new List<string>();
            OfflineDictionary.BuildChineseWindowCandidates(mergedZh, cursorCharIdx, cands);
            return cands;
        }

        private List<string> TryExtractViaDualOcr(int screenX, int screenY, StringBuilder diagLog)
        {
            const int cropW = 320;
            const int cropH = 76;
            const int scale = 2;

            Rectangle vScreen = SystemInformation.VirtualScreen;
            int left = Math.Max(vScreen.Left, Math.Min(screenX - cropW / 2, vScreen.Right - cropW));
            int top = Math.Max(vScreen.Top, Math.Min(screenY - cropH / 2, vScreen.Bottom - cropH));
            if (cropW <= 0 || cropH <= 0) return null;

            double targetX = (screenX - left) * scale;
            double targetY = (screenY - top) * scale;

            try
            {
                using (Bitmap raw = new Bitmap(cropW, cropH, PixelFormat.Format32bppArgb))
                {
                    using (Graphics g = Graphics.FromImage(raw))
                    {
                        g.CopyFromScreen(left, top, 0, 0, new Size(cropW, cropH), CopyPixelOperation.SourceCopy);
                    }

                    using (Bitmap scaled = new Bitmap(cropW * scale, cropH * scale, PixelFormat.Format32bppArgb))
                    {
                        using (Graphics gs = Graphics.FromImage(scaled))
                        {
                            gs.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            gs.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            gs.DrawImage(raw, new Rectangle(0, 0, cropW * scale, cropH * scale));
                        }

                        using (MemoryStream ms = new MemoryStream())
                        {
                            scaled.Save(ms, ImageFormat.Bmp);
                            byte[] bmpBytes = ms.ToArray();
                            using (var ras = new Windows.Storage.Streams.InMemoryRandomAccessStream())
                            {
                                using (var dw = new Windows.Storage.Streams.DataWriter(ras.GetOutputStreamAt(0)))
                                {
                                    dw.WriteBytes(bmpBytes);
                                    WaitWinRt(dw.StoreAsync());
                                    WaitWinRt(dw.FlushAsync());
                                    dw.DetachStream();
                                }
                                ras.Seek(0);
                                BitmapDecoder decoder = WaitWinRt(BitmapDecoder.CreateAsync(ras));
                                if (decoder == null) return null;
                                using (SoftwareBitmap sbm = WaitWinRt(decoder.GetSoftwareBitmapAsync()))
                                {
                                    if (sbm == null) return null;

                                    List<string> enCands = null;
                                    List<string> zhCands = null;
                                    List<string> zhNativeCands = null;
                                    bool dummyCjk;
                                    bool hasCjk = false;

                                    if (_ocrZh != null)
                                    {
                                        OcrResult zhRes = WaitWinRt(_ocrZh.RecognizeAsync(sbm));
                                        zhCands = PickBestWordFromOcrResult(zhRes, targetX, targetY, diagLog, "zh-CN", out hasCjk);
                                        if (hasCjk)
                                            zhNativeCands = PickBestChineseFromOcrResult(zhRes, targetX, targetY);
                                    }
                                    if (_ocrEn != null)
                                    {
                                        OcrResult enRes = WaitWinRt(_ocrEn.RecognizeAsync(sbm));
                                        enCands = PickBestWordFromOcrResult(enRes, targetX, targetY, diagLog, "en-US", out dummyCjk);
                                    }

                                    // If Chinese characters exist on this line (e.g. "大厂人都要mean mean|的"),
                                    // zh-CN OCR segments CJK from English cleanly without gluing CJK strokes as "fi"!
                                    // On pure English lines, en-US OCR goes first for sharper small-font accuracy.
                                    List<string> merged = new List<string>();
                                    List<string> primary = hasCjk ? zhCands : enCands;
                                    List<string> secondary = hasCjk ? enCands : zhCands;
                                    if (primary != null)
                                        foreach (string c in primary) if (!merged.Contains(c)) merged.Add(c);
                                    if (secondary != null)
                                        foreach (string c in secondary) if (!merged.Contains(c)) merged.Add(c);
                                    // If no English word was directly under the cursor, fall back to Chinese word/phrase under cursor!
                                    if (merged.Count == 0 && zhNativeCands != null)
                                        foreach (string c in zhNativeCands) if (!merged.Contains(c)) merged.Add(c);
                                    return merged;
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        private static T WaitWinRt<T>(Windows.Foundation.IAsyncOperation<T> op)
        {
            int spins = 0;
            while (op.Status == Windows.Foundation.AsyncStatus.Started && spins++ < 500)
                Thread.Sleep(2);
            if (op.Status == Windows.Foundation.AsyncStatus.Completed)
                return op.GetResults();
            return default(T);
        }
    }

    internal sealed class PopupCardForm : Form
    {
        private DictEntry _entry;
        private bool _cardVisible = false;
        private readonly Font _wordFont = new Font("Segoe UI", 12.5f, FontStyle.Bold);
        private readonly Font _phonFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        private readonly Font _tagFont = new Font("Microsoft YaHei UI", 8.0f, FontStyle.Regular);
        private readonly Font _meanFont = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
        private readonly Font _rootFont = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular);

        public bool IsCardVisible { get { return _cardVisible; } }

        public PopupCardForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(28, 32, 40);
            Opacity = 0.96;
            Size = new Size(300, 110);
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                // WS_EX_NOACTIVATE (0x08000000) | WS_EX_TOOLWINDOW (0x00000080) | WS_EX_TOPMOST (0x00000008) | WS_EX_TRANSPARENT (0x00000020) | WS_EX_LAYERED (0x00080000)
                cp.ExStyle |= 0x08000000 | 0x00000080 | 0x00000008 | 0x00000020 | 0x00080000;
                return cp;
            }
        }

        public void ShowEntry(DictEntry entry, int cursorX, int cursorY)
        {
            _entry = entry;
            Size measured = MeasureEntry(entry);
            this.Size = measured;

            IntPtr rgn = NativeMethods.CreateRoundRectRgn(0, 0, Width + 1, Height + 1, 14, 14);
            NativeMethods.SetWindowRgn(this.Handle, rgn, true);

            Rectangle screen = Screen.FromPoint(new Point(cursorX, cursorY)).WorkingArea;
            int x = cursorX + 16;
            int y = cursorY + 22;
            if (x + Width > screen.Right - 8)
                x = Math.Max(screen.Left + 8, cursorX - Width - 14);
            if (y + Height > screen.Bottom - 8)
                y = Math.Max(screen.Top + 8, cursorY - Height - 16);

            this.Location = new Point(x, y);
            _cardVisible = true;
            Invalidate();
            NativeMethods.SetWindowPos(this.Handle, NativeMethods.HWND_TOPMOST, x, y, Width, Height,
                NativeMethods.SWP_NOACTIVATE | NativeMethods.SWP_SHOWWINDOW);
        }

        public void HideCard()
        {
            if (_cardVisible)
            {
                _cardVisible = false;
                NativeMethods.ShowWindow(this.Handle, NativeMethods.SW_HIDE);
            }
        }

        private List<string> BuildDisplayLines(DictEntry e)
        {
            List<string> lines = new List<string>();
            string[] rawLines = (e.Translation ?? "").Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string l in rawLines)
            {
                string t = l.Trim();
                if (!string.IsNullOrEmpty(t))
                    lines.Add(t);
                if (lines.Count >= 4) break;
            }

            if (!string.IsNullOrEmpty(e.RootWord) && !string.IsNullOrEmpty(e.RootTranslation) &&
                !string.Equals(e.RootWord, e.Word, StringComparison.OrdinalIgnoreCase))
            {
                bool onlyInflectionNote = lines.Count == 1 && (lines[0].Contains("的过去") || lines[0].Contains("的复数") || lines[0].Contains("的现在分词") || lines[0].Contains("的第三人称") || lines[0].Contains("的比较级") || lines[0].Contains("的最高级"));
                if (onlyInflectionNote || lines.Count < 3)
                {
                    string[] rLines = e.RootTranslation.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 0; i < rLines.Length && lines.Count < 4; i++)
                    {
                        string rt = rLines[i].Trim();
                        if (!string.IsNullOrEmpty(rt) && !lines.Contains(rt))
                            lines.Add(rt);
                    }
                }
            }
            return lines;
        }

        private static string FormatPhoneticDisplay(string ph)
        {
            if (string.IsNullOrEmpty(ph)) return "";
            if (ph.StartsWith("[") || ph.StartsWith("≈")) return ph;
            return "/" + ph + "/";
        }

        private Size MeasureEntry(DictEntry e)
        {
            int maxW = 340;
            int minW = 210;
            int padX = 14;
            int padY = 11;

            using (Graphics g = CreateGraphics())
            {
                string phon = FormatPhoneticDisplay(e.Phonetic);
                SizeF wSz = g.MeasureString(e.Word, _wordFont);
                SizeF pSz = !string.IsNullOrEmpty(phon) ? g.MeasureString(phon, _phonFont) : SizeF.Empty;
                int headerW = (int)Math.Ceiling(wSz.Width + pSz.Width + 14);

                List<string> lines = BuildDisplayLines(e);
                int contentW = Math.Max(minW, Math.Min(maxW, headerW + padX * 2));

                foreach (string line in lines)
                {
                    SizeF lSz = g.MeasureString(line, _meanFont, maxW - padX * 2);
                    contentW = Math.Max(contentW, Math.Min(maxW, (int)Math.Ceiling(lSz.Width) + padX * 2 + 6));
                }

                string footer = BuildFooterText(e);
                if (!string.IsNullOrEmpty(footer))
                {
                    SizeF fSz = g.MeasureString(footer, _rootFont, maxW - padX * 2);
                    contentW = Math.Max(contentW, Math.Min(maxW, (int)Math.Ceiling(fSz.Width) + padX * 2 + 6));
                }

                int innerW = contentW - padX * 2;
                float y = padY + wSz.Height + 6;
                foreach (string line in lines)
                {
                    SizeF lSz = g.MeasureString(line, _meanFont, innerW);
                    y += lSz.Height + 3;
                }
                if (!string.IsNullOrEmpty(footer))
                {
                    SizeF fSz = g.MeasureString(footer, _rootFont, innerW);
                    y += 4 + fSz.Height;
                }
                y += padY;

                return new Size(contentW, (int)Math.Ceiling(y));
            }
        }

        private static string BuildFooterText(DictEntry e)
        {
            List<string> parts = new List<string>();
            if (!string.IsNullOrEmpty(e.RootWord) && !string.Equals(e.RootWord, e.Word, StringComparison.OrdinalIgnoreCase))
                parts.Add("原型: " + e.RootWord);
            if (!string.IsNullOrEmpty(e.Tags))
                parts.Add(e.Tags);
            return string.Join("  |  ", parts);
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
            if (_entry == null) return;

            Graphics g = pe.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int padX = 14;
            int padY = 11;
            int innerW = Width - padX * 2;

            using (Pen borderPen = new Pen(Color.FromArgb(72, 130, 190, 255), 1.2f))
            using (GraphicsPath path = RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 13))
            {
                g.DrawPath(borderPen, path);
            }

            using (Brush wordBrush = new SolidBrush(Color.FromArgb(248, 250, 252)))
            using (Brush phonBrush = new SolidBrush(Color.FromArgb(125, 211, 252)))
            using (Brush meanBrush = new SolidBrush(Color.FromArgb(218, 224, 234)))
            using (Brush footBrush = new SolidBrush(Color.FromArgb(140, 155, 175)))
            using (Pen sepPen = new Pen(Color.FromArgb(45, 255, 255, 255), 1f))
            {
                g.DrawString(_entry.Word, _wordFont, wordBrush, padX, padY);
                SizeF wSz = g.MeasureString(_entry.Word, _wordFont);

                if (!string.IsNullOrEmpty(_entry.Phonetic))
                {
                    string phon = FormatPhoneticDisplay(_entry.Phonetic);
                    g.DrawString(phon, _phonFont, phonBrush, padX + wSz.Width + 6, padY + 4);
                }

                float y = padY + wSz.Height + 3;
                g.DrawLine(sepPen, padX, y, Width - padX, y);
                y += 5;

                List<string> lines = BuildDisplayLines(_entry);
                foreach (string line in lines)
                {
                    RectangleF layout = new RectangleF(padX, y, innerW, 120);
                    g.DrawString(line, _meanFont, meanBrush, layout);
                    SizeF lSz = g.MeasureString(line, _meanFont, innerW);
                    y += lSz.Height + 3;
                }

                string footer = BuildFooterText(_entry);
                if (!string.IsNullOrEmpty(footer))
                {
                    y += 3;
                    g.DrawString(footer, _rootFont, footBrush, new RectangleF(padX, y, innerW, 40));
                }
            }
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    internal sealed class WordPronouncer : IDisposable
    {
        private readonly string _cacheDir;
        private readonly Control _uiHost;
        private System.Speech.Synthesis.SpeechSynthesizer _offlineSynth;
        private int _seq = 0;

        public WordPronouncer(string baseDir, Control uiHost)
        {
            _cacheDir = Path.Combine(baseDir, "audio_cache");
            _uiHost = uiHost;
            try { Directory.CreateDirectory(_cacheDir); } catch { }
            try
            {
                _offlineSynth = new System.Speech.Synthesis.SpeechSynthesizer();
                foreach (var v in _offlineSynth.GetInstalledVoices())
                {
                    if (v.Enabled && v.VoiceInfo != null && v.VoiceInfo.Culture != null &&
                        v.VoiceInfo.Culture.Name.StartsWith("en", StringComparison.OrdinalIgnoreCase))
                    {
                        _offlineSynth.SelectVoice(v.VoiceInfo.Name);
                        if (v.VoiceInfo.Name.IndexOf("Zira", StringComparison.OrdinalIgnoreCase) >= 0)
                            break;
                    }
                }
                _offlineSynth.Rate = 0;
                _offlineSynth.Volume = 100;
            }
            catch { }
        }

        public void Stop()
        {
            Interlocked.Increment(ref _seq);
            StopOnUiThread();
        }

        private void StopOnUiThread()
        {
            try { NativeMethods.mciSendStringW("close hovertts", null, 0, IntPtr.Zero); } catch { }
            try { if (_offlineSynth != null) _offlineSynth.SpeakAsyncCancelAll(); } catch { }
        }

        public void Speak(string word)
        {
            if (string.IsNullOrWhiteSpace(word)) return;
            string clean = Regex.Replace(word.Trim(), @"[^A-Za-z'\- ]", " ").Trim();
            if (clean.Length < 2) return;

            int mySeq = Interlocked.Increment(ref _seq);
            StopOnUiThread();

            string safeFile = Regex.Replace(clean.ToLowerInvariant(), @"[^a-z0-9_\-]", "_") + "_us.mp3";
            string mp3Path = Path.Combine(_cacheDir, safeFile);

            if (File.Exists(mp3Path) && new FileInfo(mp3Path).Length > 500)
            {
                PlayMp3OnUiThread(mp3Path, clean, mySeq);
                return;
            }

            Task.Run(() =>
            {
                bool downloaded = false;
                try
                {
                    string url = "http://dict.youdao.com/dictvoice?audio=" + Uri.EscapeDataString(clean) + "&type=2";
                    System.Net.HttpWebRequest req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(url);
                    req.Proxy = null;
                    req.Timeout = 700;
                    req.ReadWriteTimeout = 700;
                    req.UserAgent = "Mozilla/5.0";
                    using (var resp = req.GetResponse())
                    using (var s = resp.GetResponseStream())
                    using (var ms = new MemoryStream())
                    {
                        s.CopyTo(ms);
                        byte[] data = ms.ToArray();
                        if (data.Length > 500 && ((data[0] == 'I' && data[1] == 'D' && data[2] == '3') || data[0] == 0xFF))
                        {
                            string tmp = mp3Path + "." + Guid.NewGuid().ToString("N") + ".tmp";
                            File.WriteAllBytes(tmp, data);
                            try
                            {
                                if (File.Exists(mp3Path)) File.Delete(mp3Path);
                                File.Move(tmp, mp3Path);
                            }
                            catch { try { File.Delete(tmp); } catch { } }
                            downloaded = File.Exists(mp3Path);
                        }
                    }
                }
                catch { }

                if (mySeq != Volatile.Read(ref _seq)) return;

                try
                {
                    _uiHost.BeginInvoke((Action)(() =>
                    {
                        if (mySeq != Volatile.Read(ref _seq)) return;
                        if (downloaded)
                        {
                            PlayMp3OnUiThread(mp3Path, clean, mySeq);
                        }
                        else
                        {
                            SpeakOfflineOnUiThread(clean);
                        }
                    }));
                }
                catch { }
            });
        }

        private void SpeakOfflineOnUiThread(string text)
        {
            if (_offlineSynth == null) return;
            try
            {
                _offlineSynth.SpeakAsyncCancelAll();
                _offlineSynth.SpeakAsync(text);
            }
            catch { }
        }

        private void PlayMp3OnUiThread(string mp3Path, string fallbackText, int mySeq)
        {
            if (mySeq != Volatile.Read(ref _seq)) return;
            try
            {
                NativeMethods.mciSendStringW("close hovertts", null, 0, IntPtr.Zero);
                int rc = NativeMethods.mciSendStringW("open \"" + mp3Path + "\" type mpegvideo alias hovertts", null, 0, IntPtr.Zero);
                if (rc == 0)
                {
                    NativeMethods.mciSendStringW("play hovertts", null, 0, IntPtr.Zero);
                }
                else
                {
                    SpeakOfflineOnUiThread(fallbackText);
                }
            }
            catch
            {
                SpeakOfflineOnUiThread(fallbackText);
            }
        }

        public void Dispose()
        {
            Stop();
            if (_offlineSynth != null) { try { _offlineSynth.Dispose(); } catch { } _offlineSynth = null; }
        }
    }

    internal sealed class TouchpadTwoFingerTracker : IDisposable
    {
        private readonly Dictionary<IntPtr, IntPtr> _preparsedCache = new Dictionary<IntPtr, IntPtr>();
        private int _contactCount = 0;
        private DateTime _lastPacketUtc = DateTime.MinValue;
        private DateTime _twoFingerStartUtc = DateTime.MinValue;
        private bool _hasAnchor = false;
        private uint _anchorX = 0;
        private uint _anchorY = 0;
        private bool _movedDuringTwoFinger = false;

        public void Register(IntPtr hwnd)
        {
            try
            {
                NativeMethods.RAWINPUTDEVICE[] rid = new NativeMethods.RAWINPUTDEVICE[1];
                rid[0].usUsagePage = 0x0D; // Digitizer
                rid[0].usUsage = 0x05;     // Touch Pad (Precision Touchpad)
                rid[0].dwFlags = NativeMethods.RIDEV_INPUTSINK;
                rid[0].hwndTarget = hwnd;
                NativeMethods.RegisterRawInputDevices(rid, 1, (uint)Marshal.SizeOf(typeof(NativeMethods.RAWINPUTDEVICE)));
            }
            catch { }
        }

        public bool IsTwoFingersDown
        {
            get
            {
                if (_contactCount != 2) return false;
                if ((DateTime.UtcNow - _lastPacketUtc).TotalMilliseconds > 180) return false;
                return true;
            }
        }

        public bool IsTwoFingersResting
        {
            get
            {
                if (!IsTwoFingersDown) return false;
                if (_movedDuringTwoFinger) return false;
                return (DateTime.UtcNow - _twoFingerStartUtc).TotalMilliseconds >= 140;
            }
        }

        public void ProcessWmInput(IntPtr lParam)
        {
            uint size = 0;
            uint hdrSize = (uint)Marshal.SizeOf(typeof(NativeMethods.RAWINPUTHEADER));
            NativeMethods.GetRawInputData(lParam, NativeMethods.RID_INPUT, IntPtr.Zero, ref size, hdrSize);
            if (size <= hdrSize + 8 || size > 65536) return;

            IntPtr buf = Marshal.AllocHGlobal((int)size);
            try
            {
                if (NativeMethods.GetRawInputData(lParam, NativeMethods.RID_INPUT, buf, ref size, hdrSize) != size)
                    return;

                NativeMethods.RAWINPUTHEADER hdr = (NativeMethods.RAWINPUTHEADER)Marshal.PtrToStructure(buf, typeof(NativeMethods.RAWINPUTHEADER));
                if (hdr.dwType != NativeMethods.RIM_TYPEHID) return;

                int dwSizeHid = Marshal.ReadInt32(buf, (int)hdrSize);
                int dwCount = Marshal.ReadInt32(buf, (int)hdrSize + 4);
                if (dwSizeHid <= 0 || dwCount <= 0) return;

                IntPtr preparsed = GetOrCachePreparsedData(hdr.hDevice);
                if (preparsed == IntPtr.Zero) return;

                IntPtr rawDataBase = IntPtr.Add(buf, (int)hdrSize + 8);
                for (int i = 0; i < dwCount; i++)
                {
                    IntPtr reportPtr = IntPtr.Add(rawDataBase, i * dwSizeHid);
                    ProcessHidReport(preparsed, reportPtr, (uint)dwSizeHid);
                }
            }
            catch { }
            finally
            {
                Marshal.FreeHGlobal(buf);
            }
        }

        private void ProcessHidReport(IntPtr preparsed, IntPtr reportPtr, uint reportLen)
        {
            uint countVal;
            int status = NativeMethods.HidP_GetUsageValue(0 /* HidP_Input */, 0x0D, 0, 0x54 /* Contact Count */, out countVal, preparsed, reportPtr, reportLen);
            if (status != NativeMethods.HIDP_STATUS_SUCCESS) return;

            // In serial PTP packets, only the first packet of a frame carries non-zero Contact Count
            int cc = (int)countVal;
            if (cc == 0)
            {
                // Keep previous count briefly if TipSwitch is still down, otherwise treat as lift-off
                if (!IsAnyTipDown(preparsed, reportPtr, reportLen))
                {
                    ResetTwoFinger();
                }
                return;
            }

            // Check if at least one tip is actually touching (when fingers lift off, final report has TipSwitch=0)
            bool tipDown = IsAnyTipDown(preparsed, reportPtr, reportLen);
            if (!tipDown)
            {
                ResetTwoFinger();
                return;
            }

            DateTime now = DateTime.UtcNow;
            _lastPacketUtc = now;

            if (cc == 2)
            {
                if (_contactCount != 2)
                {
                    _contactCount = 2;
                    _twoFingerStartUtc = now;
                    _hasAnchor = false;
                    _movedDuringTwoFinger = false;
                }

                // Read first contact X/Y (LinkCollection 1) to distinguish resting vs two-finger scrolling
                uint xVal, yVal;
                int sx = NativeMethods.HidP_GetUsageValue(0, 0x01, 1, 0x30, out xVal, preparsed, reportPtr, reportLen);
                int sy = NativeMethods.HidP_GetUsageValue(0, 0x01, 1, 0x31, out yVal, preparsed, reportPtr, reportLen);
                if (sx == NativeMethods.HIDP_STATUS_SUCCESS && sy == NativeMethods.HIDP_STATUS_SUCCESS)
                {
                    if (!_hasAnchor)
                    {
                        _anchorX = xVal;
                        _anchorY = yVal;
                        _hasAnchor = true;
                    }
                    else
                    {
                        long dx = Math.Abs((long)xVal - (long)_anchorX);
                        long dy = Math.Abs((long)yVal - (long)_anchorY);
                        if (dx > 90 || dy > 90)
                            _movedDuringTwoFinger = true;
                    }
                }
            }
            else
            {
                _contactCount = cc;
                _hasAnchor = false;
                _movedDuringTwoFinger = false;
            }
        }

        private static bool IsAnyTipDown(IntPtr preparsed, IntPtr reportPtr, uint reportLen)
        {
            ushort[] usages = new ushort[16];
            // Check top-level (0) and first two contact link collections (1, 2)
            for (ushort lc = 0; lc <= 2; lc++)
            {
                uint len = (uint)usages.Length;
                int st = NativeMethods.HidP_GetUsages(0, 0x0D, lc, usages, ref len, preparsed, reportPtr, reportLen);
                if (st == NativeMethods.HIDP_STATUS_SUCCESS)
                {
                    for (int k = 0; k < len; k++)
                    {
                        if (usages[k] == 0x42 /* Tip Switch */)
                            return true;
                    }
                }
            }
            return false;
        }

        private void ResetTwoFinger()
        {
            _contactCount = 0;
            _hasAnchor = false;
            _movedDuringTwoFinger = false;
        }

        private IntPtr GetOrCachePreparsedData(IntPtr hDevice)
        {
            IntPtr cached;
            if (_preparsedCache.TryGetValue(hDevice, out cached))
                return cached;

            uint pcbSize = 0;
            NativeMethods.GetRawInputDeviceInfo(hDevice, NativeMethods.RIDI_PREPARSEDDATA, IntPtr.Zero, ref pcbSize);
            if (pcbSize == 0 || pcbSize > 65536) return IntPtr.Zero;

            IntPtr mem = Marshal.AllocHGlobal((int)pcbSize);
            if (NativeMethods.GetRawInputDeviceInfo(hDevice, NativeMethods.RIDI_PREPARSEDDATA, mem, ref pcbSize) == uint.MaxValue)
            {
                Marshal.FreeHGlobal(mem);
                return IntPtr.Zero;
            }
            _preparsedCache[hDevice] = mem;
            return mem;
        }

        public void Dispose()
        {
            foreach (var kv in _preparsedCache)
            {
                if (kv.Value != IntPtr.Zero) Marshal.FreeHGlobal(kv.Value);
            }
            _preparsedCache.Clear();
        }
    }

    internal sealed class TrayHostWindow : Form
    {
        private readonly OfflineDictionary _dict;
        private readonly ScreenWordExtractor _extractor;
        private readonly PopupCardForm _popup;
        private readonly WordPronouncer _pronouncer;
        private readonly TouchpadTwoFingerTracker _touchpad;
        private readonly NotifyIcon _tray;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly string _historyPath;

        private bool _enabled = true;
        private bool _autoSpeak = true;
        private bool _ctrlOnlyMode = true;
        private bool _busy = false;

        private int _lastMoveX = -9999, _lastMoveY = -9999;
        private DateTime _lastMoveTime = DateTime.UtcNow;
        private int _queriedX = -9999, _queriedY = -9999;
        private string _lastLoggedWord = "";

        private ToolStripMenuItem _miEnable;
        private ToolStripMenuItem _miSpeak;
        private ToolStripMenuItem _miAutoMode;
        private ToolStripMenuItem _miCtrlMode;

        public TrayHostWindow(string baseDir)
        {
            ShowInTaskbar = false;
            WindowState = FormWindowState.Minimized;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Opacity = 0;

            _historyPath = Path.Combine(baseDir, "vocab_history.md");
            _dict = new OfflineDictionary(Path.Combine(baseDir, "ecdict.db"));
            _extractor = new ScreenWordExtractor();
            _popup = new PopupCardForm();
            // Force handle creation early
            IntPtr h = _popup.Handle;
            IntPtr selfH = this.Handle;
            _pronouncer = new WordPronouncer(baseDir, this);
            _touchpad = new TouchpadTwoFingerTracker();
            _touchpad.Register(this.Handle);

            ContextMenuStrip menu = new ContextMenuStrip();
            _miEnable = new ToolStripMenuItem("Enable Hover Lookup (Alt+Q)", null, (s, e) => ToggleEnabled()) { Checked = true };
            _miSpeak = new ToolStripMenuItem("Auto Pronounce English (US Voice)", null, (s, e) => ToggleSpeak()) { Checked = true };
            _miAutoMode = new ToolStripMenuItem("Mode: Hover 0.5s Auto Lookup", null, (s, e) => SetMode(false)) { Checked = false };
            _miCtrlMode = new ToolStripMenuItem("Mode: 2-Finger Touchpad Hover", null, (s, e) => SetMode(true)) { Checked = true };
            ToolStripMenuItem miHistory = new ToolStripMenuItem("Open Word History", null, (s, e) => OpenHistory());
            ToolStripMenuItem miExit = new ToolStripMenuItem("Exit HoverDict", null, (s, e) => Application.Exit());

            menu.Items.Add(_miEnable);
            menu.Items.Add(_miSpeak);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_miAutoMode);
            menu.Items.Add(_miCtrlMode);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(miHistory);
            menu.Items.Add(miExit);

            _tray = new NotifyIcon
            {
                Icon = CreateDictIcon(),
                Text = "HoverDict [ON] - 2-Finger Touchpad (Alt+Q)",
                ContextMenuStrip = menu,
                Visible = true
            };
            _tray.DoubleClick += (s, e) => ToggleEnabled();

            _timer = new System.Windows.Forms.Timer { Interval = 60 };
            _timer.Tick += OnTimerTick;
            _timer.Start();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            // Alt + Q global toggle
            NativeMethods.RegisterHotKey(this.Handle, 9001, NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT, (uint)Keys.Q);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Visible = false;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_INPUT && _touchpad != null)
            {
                _touchpad.ProcessWmInput(m.LParam);
                return;
            }
            if (m.Msg == NativeMethods.WM_HOTKEY && m.WParam.ToInt32() == 9001)
            {
                ToggleEnabled();
                return;
            }
            base.WndProc(ref m);
        }

        private void ToggleEnabled()
        {
            _enabled = !_enabled;
            _miEnable.Checked = _enabled;
            if (!_enabled)
            {
                _popup.HideCard();
                _pronouncer.Stop();
            }
            _tray.Text = _enabled
                ? (_ctrlOnlyMode
                    ? "HoverDict [ON] - 2-Finger Touchpad (Alt+Q)"
                    : "HoverDict [ON] - Auto Hover 0.5s (Alt+Q)")
                : "HoverDict [PAUSED] - Alt+Q to resume";
        }

        private void ToggleSpeak()
        {
            _autoSpeak = !_autoSpeak;
            _miSpeak.Checked = _autoSpeak;
            if (!_autoSpeak) _pronouncer.Stop();
        }

        private void SetMode(bool ctrlOnly)
        {
            _ctrlOnlyMode = ctrlOnly;
            _miAutoMode.Checked = !ctrlOnly;
            _miCtrlMode.Checked = ctrlOnly;
            _popup.HideCard();
            _queriedX = -9999;
            if (_enabled)
            {
                _tray.Text = _ctrlOnlyMode
                    ? "HoverDict [ON] - 2-Finger Touchpad (Alt+Q)"
                    : "HoverDict [ON] - Auto Hover 0.5s (Alt+Q)";
            }
        }

        private void OpenHistory()
        {
            try
            {
                if (!File.Exists(_historyPath))
                    File.WriteAllText(_historyPath, "# HoverDict Vocabulary History\r\n\r\n", Encoding.UTF8);
                System.Diagnostics.Process.Start(_historyPath);
            }
            catch { }
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            if (!_enabled || _busy) return;

            // Hide immediately if mouse button is pressed
            if ((NativeMethods.GetAsyncKeyState(NativeMethods.VK_LBUTTON) & 0x8000) != 0 ||
                (NativeMethods.GetAsyncKeyState(NativeMethods.VK_RBUTTON) & 0x8000) != 0)
            {
                _popup.HideCard();
                return;
            }

            bool twoFingersDown = _touchpad != null && _touchpad.IsTwoFingersDown;
            bool twoFingersResting = _touchpad != null && _touchpad.IsTwoFingersResting;

            if (_ctrlOnlyMode && !twoFingersDown)
            {
                _popup.HideCard();
                _queriedX = -9999;
                return;
            }

            NativeMethods.POINT pt;
            if (!NativeMethods.GetCursorPos(out pt)) return;

            int dxMove = Math.Abs(pt.X - _lastMoveX);
            int dyMove = Math.Abs(pt.Y - _lastMoveY);
            if (dxMove > 4 || dyMove > 4)
            {
                _lastMoveX = pt.X;
                _lastMoveY = pt.Y;
                _lastMoveTime = DateTime.UtcNow;

                // Hide existing card immediately once user moves cursor away from the word spot
                if (_popup.IsCardVisible && (Math.Abs(pt.X - _queriedX) > 18 || Math.Abs(pt.Y - _queriedY) > 16))
                    _popup.HideCard();
                return;
            }

            // In 2-finger mode, require two fingers resting still (not scrolling)
            if (_ctrlOnlyMode && !twoFingersResting)
                return;

            // Mouse is resting! Wait 500ms (0.5s) in auto mode (or 150ms in 2-finger mode)
            double dwellMs = _ctrlOnlyMode ? 150 : 500;
            if ((DateTime.UtcNow - _lastMoveTime).TotalMilliseconds < dwellMs)
                return;

            // Already queried this exact spot?
            if (Math.Abs(pt.X - _queriedX) <= 5 && Math.Abs(pt.Y - _queriedY) <= 5)
                return;

            // Ensure card is hidden before screen capture so OCR never sees our own popup card
            if (_popup.IsCardVisible)
            {
                _popup.HideCard();
                Thread.Sleep(15);
            }

            _queriedX = pt.X;
            _queriedY = pt.Y;
            _busy = true;

            int qx = pt.X, qy = pt.Y;
            Task.Run(() =>
            {
                DictEntry entry = null;
                try
                {
                    List<string> candidates = _extractor.ExtractCandidatesAt(qx, qy);
                    // 1. Direct offline English dictionary lookup in exact cursor-position priority order
                    foreach (string cand in candidates)
                    {
                        if (OfflineDictionary.ContainsCjk(cand)) continue;
                        entry = _dict.Lookup(cand);
                        if (entry != null) break;
                    }
                    // 2. Chinese -> English lookup (when cursor is on Chinese text)
                    if (entry == null)
                    {
                        List<string> zhCands = new List<string>();
                        foreach (string cand in candidates)
                        {
                            if (OfflineDictionary.ContainsCjk(cand))
                                zhCands.Add(cand);
                        }
                        if (zhCands.Count > 0)
                            entry = LookupChineseToEnglish(zhCands);
                    }
                    // 3. Smart decomposition / online dictionary & proper-noun pronunciation fallback (English)
                    if (entry == null)
                    {
                        // Prefer the specific hovered sub-word (e.g. "Amnezia" in "AmneziaWG") when available!
                        for (int i = candidates.Count - 1; i >= 0; i--)
                        {
                            if (OfflineDictionary.ContainsCjk(candidates[i])) continue;
                            entry = LookupSmartOrProperNoun(candidates[i]);
                            if (entry != null) break;
                        }
                    }
                }
                catch { }

                try
                {
                    this.BeginInvoke((Action)(() =>
                    {
                        _busy = false;
                        NativeMethods.POINT cur;
                        if (entry != null && _enabled && NativeMethods.GetCursorPos(out cur) &&
                            Math.Abs(cur.X - qx) <= 18 && Math.Abs(cur.Y - qy) <= 18)
                        {
                            _popup.ShowEntry(entry, cur.X, cur.Y);
                            if (_autoSpeak)
                                _pronouncer.Speak(!string.IsNullOrEmpty(entry.SpeakText) ? entry.SpeakText : entry.Word);
                            LogWordAsync(entry);
                        }
                        else
                        {
                            _popup.HideCard();
                        }
                    }));
                }
                catch { _busy = false; }
            });
        }

        private readonly System.Collections.Concurrent.ConcurrentDictionary<string, DictEntry> _onlineCache =
            new System.Collections.Concurrent.ConcurrentDictionary<string, DictEntry>(StringComparer.OrdinalIgnoreCase);

        private DictEntry LookupChineseToEnglish(List<string> zhCandidates)
        {
            if (zhCandidates == null || zhCandidates.Count == 0) return null;

            // 1. Check cache first
            foreach (string zh in zhCandidates)
            {
                DictEntry cached;
                if (_onlineCache.TryGetValue("zh:" + zh, out cached))
                    return cached;
            }

            // 2. Try fast Youdao Chinese->English dictionary suggest (exact match on first 2-3 candidates)
            int maxYoudaoTries = Math.Min(3, zhCandidates.Count);
            for (int i = 0; i < maxYoudaoTries; i++)
            {
                string zh = zhCandidates[i];
                DictEntry yd = TryQueryYoudaoZhToEn(zh);
                if (yd != null)
                {
                    _onlineCache["zh:" + zh] = yd;
                    return yd;
                }
            }

            // 3. Fallback to Google Translate for phrases / slang / longer expressions
            string primaryZh = zhCandidates[0];
            DictEntry gt = TryQueryGoogleZhToEn(primaryZh);
            if (gt != null)
            {
                _onlineCache["zh:" + primaryZh] = gt;
                return gt;
            }

            return null;
        }

        private DictEntry BuildZhToEnEntry(string zhSource, string rawEnglish, string extraNote)
        {
            if (string.IsNullOrWhiteSpace(rawEnglish)) return null;
            string primaryEn = ExtractPrimaryEnglishPhrase(rawEnglish);
            if (string.IsNullOrWhiteSpace(primaryEn)) return null;

            // Look up English word in local ECDICT to enrich phonetic & POS if it's a single word
            string phonetic = "[中→英]";
            string tags = "";
            DictEntry localEn = _dict.Lookup(primaryEn);
            if (localEn != null)
            {
                if (!string.IsNullOrEmpty(localEn.Phonetic))
                    phonetic = localEn.Phonetic;
                tags = localEn.Tags;
            }

            List<string> lines = new List<string>();
            lines.Add("中文：" + zhSource);
            if (!string.IsNullOrEmpty(extraNote) && !string.Equals(extraNote.Trim(), primaryEn, StringComparison.OrdinalIgnoreCase))
                lines.Add("表达：" + extraNote.Trim());
            if (localEn != null && !string.IsNullOrEmpty(localEn.Translation))
            {
                string firstDef = localEn.Translation.Split('\n')[0].Trim();
                if (!string.IsNullOrEmpty(firstDef))
                    lines.Add("释义：" + firstDef);
            }

            return new DictEntry
            {
                Word = primaryEn,
                SpeakText = primaryEn,
                Phonetic = phonetic,
                Translation = string.Join("\n", lines),
                Tags = tags
            };
        }

        private static string ExtractPrimaryEnglishPhrase(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "";
            // Split by semicolon / comma / slash / newline to pick the cleanest primary English expression
            string[] parts = raw.Split(new[] { ';', '；', '\n', '|' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string p in parts)
            {
                string s = Regex.Replace(p, @"\([^)]*\)|\[[^\]]*\]", "").Trim();
                s = Regex.Replace(s, @"^[a-z]{1,4}\.\s*", "", RegexOptions.IgnoreCase).Trim();
                s = s.Trim(' ', ',', '.', '"', '\'');
                if (Regex.IsMatch(s, @"[A-Za-z]{2,}"))
                    return s;
            }
            string fallback = Regex.Replace(raw, @"[^A-Za-z0-9'\- ]", " ").Trim();
            fallback = Regex.Replace(fallback, @"\s+", " ");
            return fallback;
        }

        private DictEntry TryQueryYoudaoZhToEn(string zh)
        {
            try
            {
                string url = "http://dict.youdao.com/suggest?num=2&ver=3.0&doctype=json&cache=false&le=en&q=" + Uri.EscapeDataString(zh);
                System.Net.HttpWebRequest req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(url);
                req.Proxy = null;
                req.Timeout = 600;
                req.ReadWriteTimeout = 600;
                req.UserAgent = "Mozilla/5.0";
                using (var resp = req.GetResponse())
                using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    string json = sr.ReadToEnd();
                    Match mEntry = Regex.Match(json, "\"entry\"\\s*:\\s*\"([^\"]+)\"");
                    Match mExplain = Regex.Match(json, "\"explain\"\\s*:\\s*\"([^\"]+)\"");
                    if (mEntry.Success && mExplain.Success)
                    {
                        string sugEntry = Regex.Unescape(mEntry.Groups[1].Value).Trim();
                        string sugExp = Regex.Unescape(mExplain.Groups[1].Value).Trim();
                        if (string.Equals(sugEntry, zh, StringComparison.Ordinal))
                        {
                            return BuildZhToEnEntry(zh, sugExp, sugExp);
                        }
                    }
                }
            }
            catch { }
            return null;
        }

        private DictEntry TryQueryGoogleZhToEn(string zh)
        {
            try
            {
                string url = "https://translate.googleapis.com/translate_a/single?client=gtx&sl=zh-CN&tl=en&dt=t&q=" + Uri.EscapeDataString(zh);
                System.Net.HttpWebRequest req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(url);
                req.Timeout = 1500;
                req.ReadWriteTimeout = 1500;
                req.UserAgent = "Mozilla/5.0";
                using (var resp = req.GetResponse())
                using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    string json = sr.ReadToEnd();
                    // Response starts with [[["translated text","source text",...
                    Match m = Regex.Match(json, "^\\[\\[\\[\"((?:[^\"\\\\]|\\\\.)*)\"");
                    if (m.Success)
                    {
                        string enText = Regex.Unescape(m.Groups[1].Value).Trim();
                        if (Regex.IsMatch(enText, @"[A-Za-z]{2,}"))
                            return BuildZhToEnEntry(zh, enText, enText);
                    }
                }
            }
            catch { }
            return null;
        }

        private DictEntry LookupSmartOrProperNoun(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;
            DictEntry direct = _dict.Lookup(token);
            if (direct != null) return direct;

            // Hyphenated word (e.g. "non-blocking")
            if (token.Contains("-"))
            {
                string[] parts = token.Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries);
                List<string> lines = new List<string>();
                foreach (string p in parts)
                {
                    if (p.Length >= 3)
                    {
                        DictEntry sub = _dict.Lookup(p);
                        if (sub != null)
                            lines.Add(sub.Word + ": " + (sub.Translation ?? "").Split('\n')[0].Trim());
                    }
                }
                if (lines.Count > 0)
                    return new DictEntry { Word = token, SpeakText = token.Replace("-", " "), Phonetic = "[复合词]", Translation = string.Join("\n", lines) };
            }

            // CamelCase word (e.g. "HoverDict", "DisplayLanguage"): ONLY combine if ALL >=3-letter parts (or >=2 meaningful words) hit!
            // NEVER reduce "AmneziaWG" to just 2-letter "WG"!
            MatchCollection camelParts = Regex.Matches(token, @"[A-Z]?[a-z]{2,}|[A-Z]{2,}(?![a-z])");
            if (camelParts.Count >= 2)
            {
                List<string> combined = new List<string>();
                List<string> speakWords = new List<string>();
                int meaningfulHits = 0;
                foreach (Match m in camelParts)
                {
                    speakWords.Add(m.Value);
                    DictEntry sub = _dict.Lookup(m.Value);
                    if (sub != null)
                    {
                        if (m.Value.Length >= 3) meaningfulHits++;
                        string firstLine = (sub.Translation ?? "").Split('\n')[0].Trim();
                        combined.Add(sub.Word + ": " + firstLine);
                    }
                }
                if (meaningfulHits >= 1 && combined.Count == camelParts.Count)
                {
                    return new DictEntry
                    {
                        Word = token,
                        SpeakText = string.Join(" ", speakWords),
                        Phonetic = "[标识符拆解]",
                        Translation = string.Join("\n", combined)
                    };
                }
            }

            // Proper noun / Brand name / New tech term (>= 3 letters, e.g. "Amnezia", "Kubernetes", "Antigravity", "Sangfor")
            if (Regex.IsMatch(token, @"^[A-Za-z]{3,32}$"))
            {
                DictEntry cached;
                if (_onlineCache.TryGetValue(token, out cached))
                    return cached;

                bool isCapitalized = char.IsUpper(token[0]);
                DictEntry resolved = TryQueryOnlineSuggest(token, isCapitalized);
                // ONLY synthesize a fallback [专有名词] card when the word is Capitalized (e.g. "Sangfor", "Mihomo")!
                // Never show a fake [专有名词] card for all-lowercase OCR misreads like "meanfi"!
                if (resolved == null && isCapitalized)
                {
                    resolved = new DictEntry
                    {
                        Word = token,
                        SpeakText = token,
                        Phonetic = "[专有名词]",
                        Translation = "专有名称 / 术语（已为你朗读美式发音）"
                    };
                }
                if (resolved != null)
                    _onlineCache[token] = resolved;
                return resolved;
            }

            return null;
        }

        private DictEntry TryQueryOnlineSuggest(string token, bool allowFuzzyCousin)
        {
            try
            {
                string url = "http://dict.youdao.com/suggest?num=2&ver=3.0&doctype=json&cache=false&le=en&q=" + Uri.EscapeDataString(token);
                System.Net.HttpWebRequest req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(url);
                req.Proxy = null;
                req.Timeout = 550;
                req.ReadWriteTimeout = 550;
                using (var resp = req.GetResponse())
                using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    string json = sr.ReadToEnd();
                    Match mEntry = Regex.Match(json, "\"entry\"\\s*:\\s*\"([^\"]+)\"");
                    Match mExplain = Regex.Match(json, "\"explain\"\\s*:\\s*\"([^\"]+)\"");
                    if (mEntry.Success && mExplain.Success)
                    {
                        string sugWord = Regex.Unescape(mEntry.Groups[1].Value).Trim();
                        string sugExp = Regex.Unescape(mExplain.Groups[1].Value).Trim();
                        if (string.Equals(sugWord, token, StringComparison.OrdinalIgnoreCase))
                        {
                            return new DictEntry
                            {
                                Word = token,
                                SpeakText = token,
                                Phonetic = "[网络释义]",
                                Translation = sugExp
                            };
                        }
                        // Close spelling / brand root cousin (e.g. Capitalized "Amnezia" <-> "amnesia", edit distance <= 2)
                        if (allowFuzzyCousin && EditDistance(token.ToLowerInvariant(), sugWord.ToLowerInvariant()) <= 2)
                        {
                            DictEntry cousin = _dict.Lookup(sugWord);
                            string phon = (cousin != null && !string.IsNullOrEmpty(cousin.Phonetic))
                                ? "≈ " + sugWord + " /" + cousin.Phonetic + "/"
                                : "≈ " + sugWord;
                            return new DictEntry
                            {
                                Word = token,
                                SpeakText = token,
                                Phonetic = phon,
                                Translation = "专有名词（词源 " + sugWord + "）：\n" + (cousin != null ? cousin.Translation : sugExp)
                            };
                        }
                    }
                }
            }
            catch { }
            return null;
        }

        private static int EditDistance(string a, string b)
        {
            int n = a.Length, m = b.Length;
            int[,] d = new int[n + 1, m + 1];
            for (int i = 0; i <= n; i++) d[i, 0] = i;
            for (int j = 0; j <= m; j++) d[0, j] = j;
            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= m; j++)
                    d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
            return d[n, m];
        }

        private void LogWordAsync(DictEntry e)
        {
            if (e == null || string.Equals(e.Word, _lastLoggedWord, StringComparison.OrdinalIgnoreCase))
                return;
            _lastLoggedWord = e.Word;
            Task.Run(() =>
            {
                try
                {
                    string oneLine = (e.Translation ?? "").Replace("\r", "").Replace("\n", " / ");
                    if (oneLine.Length > 80) oneLine = oneLine.Substring(0, 80) + "...";
                    string phon = !string.IsNullOrEmpty(e.Phonetic) ? " `/" + e.Phonetic + "/`" : "";
                    string row = string.Format("- **{0}**{1} — {2}  *({3})*\r\n",
                        e.Word, phon, oneLine, DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    if (!File.Exists(_historyPath))
                        File.WriteAllText(_historyPath, "# HoverDict Vocabulary History\r\n\r\n", Encoding.UTF8);
                    File.AppendAllText(_historyPath, row, Encoding.UTF8);
                }
                catch { }
            });
        }

        private static Icon CreateDictIcon()
        {
            using (Bitmap bmp = new Bitmap(32, 32))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    using (Brush bg = new SolidBrush(Color.FromArgb(37, 99, 235)))
                        g.FillEllipse(bg, 1, 1, 29, 29);
                    using (Font f = new Font("Segoe UI", 13f, FontStyle.Bold, GraphicsUnit.Pixel))
                    using (Brush fg = new SolidBrush(Color.White))
                    {
                        StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString("En", f, fg, new RectangleF(0, 1, 32, 30), sf);
                    }
                }
                return Icon.FromHandle(bmp.GetHicon());
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                NativeMethods.UnregisterHotKey(this.Handle, 9001);
                if (_timer != null) _timer.Dispose();
                if (_touchpad != null) _touchpad.Dispose();
                if (_pronouncer != null) _pronouncer.Dispose();
                if (_tray != null) { _tray.Visible = false; _tray.Dispose(); }
                if (_popup != null) _popup.Dispose();
                if (_dict != null) _dict.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol =
                    (System.Net.SecurityProtocolType)3072 | System.Net.SecurityProtocolType.Tls12 | System.Net.SecurityProtocolType.Tls;
            }
            catch { }

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            // CLI self-test mode: HoverDict.exe --test configured  OR  HoverDict.exe --test-cursor
            if (args != null && args.Length >= 1 && (args[0] == "--test" || args[0] == "--test-cursor"))
            {
                try { Console.OutputEncoding = Encoding.UTF8; } catch { }
                try { if (!NativeMethods.SetProcessDpiAwarenessContext(new IntPtr(-4))) NativeMethods.SetProcessDPIAware(); } catch { }
                using (OfflineDictionary d = new OfflineDictionary(Path.Combine(baseDir, "ecdict.db")))
                {
                    if (args[0] == "--test" && args.Length >= 2)
                    {
                        double ratio = args.Length >= 3 ? double.Parse(args[2]) : 0.3;
                        foreach (string cand in OfflineDictionary.ExtractCandidatesAtRatio(args[1], ratio))
                        {
                            DictEntry res = d.Lookup(cand);
                            if (res != null)
                            {
                                Console.WriteLine("HIT(" + cand + "): " + res.Word + " /" + res.Phonetic + "/ -> " + res.Translation.Replace("\n", " | "));
                                return;
                            }
                        }
                        Console.WriteLine("MISS: " + args[1]);
                    }
                    else
                    {
                        NativeMethods.POINT pt;
                        NativeMethods.GetCursorPos(out pt);
                        StringBuilder diag = new StringBuilder();
                        ScreenWordExtractor ex = new ScreenWordExtractor();
                        List<string> cands = ex.ExtractCandidatesAt(pt.X, pt.Y, diag);
                        Console.WriteLine("Cursor=(" + pt.X + "," + pt.Y + ") Candidates=[" + string.Join(", ", cands) + "]");
                        Console.WriteLine(diag.ToString());
                        foreach (string c in cands)
                        {
                            DictEntry res = d.Lookup(c);
                            if (res != null)
                            {
                                Console.WriteLine("MATCHED: " + res.Word + " /" + res.Phonetic + "/");
                                break;
                            }
                        }
                    }
                }
                return;
            }

            bool createdNew;
            using (Mutex mutex = new Mutex(true, @"Local\HoverDictSingleton", out createdNew))
            {
                if (!createdNew) return;

                try
                {
                    // DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = -4
                    if (!NativeMethods.SetProcessDpiAwarenessContext(new IntPtr(-4)))
                        NativeMethods.SetProcessDPIAware();
                }
                catch
                {
                    try { NativeMethods.SetProcessDPIAware(); } catch { }
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                Application.Run(new TrayHostWindow(baseDir));
            }
        }
    }
}
