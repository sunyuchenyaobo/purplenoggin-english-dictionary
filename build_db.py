import csv
import os
import sqlite3
import sys
import urllib.request
import zipfile

BASE_DIR = os.path.dirname(os.path.abspath(__file__))
CSV_PATH = os.path.join(BASE_DIR, "ecdict.csv")
LEMMA_PATH = os.path.join(BASE_DIR, "lemma.en.txt")
DB_PATH = os.path.join(BASE_DIR, "ecdict.db")

ECDICT_ZIP_URL = "https://github.com/skywind3000/ECDICT/releases/download/1.0.28/ecdict-sqlite-28.zip"
ECDICT_CSV_ZIP_URL = "https://github.com/skywind3000/ECDICT/archive/refs/heads/master.zip"
LEMMA_URL = "https://raw.githubusercontent.com/skywind3000/ECDICT/master/lemma.en.txt"

TAG_MAP = {
    "zk": "中考",
    "gk": "高考",
    "cet4": "四级",
    "cet6": "六级",
    "ky": "考研",
    "toefl": "托福",
    "ielts": "雅思",
    "gre": "GRE",
}


def download_file(url, dst):
    print(f"Downloading {url} -> {dst} ...")
    req = urllib.request.Request(url, headers={"User-Agent": "Mozilla/5.0"})
    with urllib.request.urlopen(req, timeout=60) as resp, open(dst, "wb") as out:
        while True:
            chunk = resp.read(1024 * 256)
            if not chunk:
                break
            out.write(chunk)


def ensure_sources():
    if not os.path.exists(LEMMA_PATH):
        try:
            download_file(LEMMA_URL, LEMMA_PATH)
        except Exception as e:
            print(f"Warning: could not download lemma.en.txt ({e}), continuing with ECDICT exchange field.")

    if not os.path.exists(CSV_PATH):
        # Try downloading stardict.db from ECDICT official release first (smaller & faster),
        # or fall back to ECDICT master zip containing ecdict.csv
        zip_path = os.path.join(BASE_DIR, "ecdict_master.zip")
        try:
            download_file(ECDICT_CSV_ZIP_URL, zip_path)
            with zipfile.ZipFile(zip_path, "r") as zf:
                for name in zf.namelist():
                    if name.endswith("/ecdict.csv") or name == "ecdict.csv":
                        with zf.open(name) as src, open(CSV_PATH, "wb") as dst:
                            while True:
                                buf = src.read(1024 * 512)
                                if not buf:
                                    break
                                dst.write(buf)
                        print(f"Extracted {CSV_PATH}")
                        break
        finally:
            if os.path.exists(zip_path):
                os.remove(zip_path)

    if not os.path.exists(CSV_PATH):
        raise FileNotFoundError(
            f"Missing {CSV_PATH}. Please download ecdict.csv from https://github.com/skywind3000/ECDICT and place it in {BASE_DIR}"
        )


def format_tags(tag_str, oxford, collins):
    parts = []
    if oxford == "1":
        parts.append("牛津核心")
    if collins and collins.isdigit() and int(collins) >= 3:
        parts.append(f"柯林斯{collins}星")
    if tag_str:
        for t in tag_str.split():
            if t in TAG_MAP:
                parts.append(TAG_MAP[t])
    return " · ".join(parts[:4])


def build():
    ensure_sources()

    if os.path.exists(DB_PATH):
        os.remove(DB_PATH)

    conn = sqlite3.connect(DB_PATH)
    cur = conn.cursor()
    cur.execute("PRAGMA synchronous = OFF;")
    cur.execute("PRAGMA journal_mode = MEMORY;")
    cur.execute("""
        CREATE TABLE words (
            k TEXT PRIMARY KEY,
            word TEXT NOT NULL,
            phonetic TEXT,
            translation TEXT NOT NULL,
            tags TEXT,
            root TEXT
        ) WITHOUT ROWID;
    """)
    cur.execute("""
        CREATE TABLE lemmas (
            k TEXT PRIMARY KEY,
            root TEXT NOT NULL
        ) WITHOUT ROWID;
    """)

    lemma_batch = []
    if os.path.exists(LEMMA_PATH):
        with open(LEMMA_PATH, "r", encoding="utf-8", errors="ignore") as f:
            for line in f:
                line = line.strip()
                if not line or line.startswith(";") or "->" not in line:
                    continue
                left, right = line.split("->", 1)
                root = left.split("/")[0].strip()
                if not root:
                    continue
                for inf in right.split(","):
                    inf_w = inf.strip().lower()
                    if inf_w and inf_w != root.lower():
                        lemma_batch.append((inf_w, root))
        cur.executemany("INSERT OR IGNORE INTO lemmas (k, root) VALUES (?, ?);", lemma_batch)
        conn.commit()
        print(f"Loaded {len(lemma_batch)} lemma mappings.")

    csv.field_size_limit(10 * 1024 * 1024)
    word_batch = []
    extra_lemmas = []
    count = 0
    with open(CSV_PATH, "r", encoding="utf-8", errors="ignore") as f:
        reader = csv.reader(f)
        header = next(reader, None)
        for row in reader:
            if len(row) < 4:
                continue
            word = row[0].strip()
            translation = row[3].strip()
            if not word or not translation:
                continue
            k = word.lower()
            phonetic = row[1].strip() if len(row) > 1 else ""
            collins = row[5].strip() if len(row) > 5 else ""
            oxford = row[6].strip() if len(row) > 6 else ""
            tag = row[7].strip() if len(row) > 7 else ""
            exchange = row[10].strip() if len(row) > 10 else ""

            translation = translation.replace("\\n", "\n").replace("\\r", "").strip()
            tags_fmt = format_tags(tag, oxford, collins)

            root_word = ""
            if exchange:
                for item in exchange.split("/"):
                    if item.startswith("0:"):
                        root_word = item[2:].strip()
                    elif ":" in item:
                        etype, val = item.split(":", 1)
                        val = val.strip()
                        if etype in ("p", "d", "i", "3", "r", "t", "s") and val and val.lower() != k:
                            extra_lemmas.append((val.lower(), word))

            word_batch.append((k, word, phonetic, translation, tags_fmt, root_word))
            count += 1
            if len(word_batch) >= 20000:
                cur.executemany(
                    "INSERT OR IGNORE INTO words (k, word, phonetic, translation, tags, root) VALUES (?, ?, ?, ?, ?, ?);",
                    word_batch,
                )
                word_batch.clear()

    if word_batch:
        cur.executemany(
            "INSERT OR IGNORE INTO words (k, word, phonetic, translation, tags, root) VALUES (?, ?, ?, ?, ?, ?);",
            word_batch,
        )
    if extra_lemmas:
        cur.executemany("INSERT OR IGNORE INTO lemmas (k, root) VALUES (?, ?);", extra_lemmas)

    conn.commit()
    cur.execute("VACUUM;")
    conn.close()
    size_mb = os.path.getsize(DB_PATH) / (1024 * 1024)
    print(f"Built {DB_PATH}: {count} entries ({size_mb:.1f} MB)")


if __name__ == "__main__":
    build()
