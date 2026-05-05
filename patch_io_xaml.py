# -*- coding: utf-8 -*-
import re
from pathlib import Path
root = Path(__file__).resolve().parent
p = root / "WpfApp1" / "Pages" / "IoPage.xaml"
ai = (root / "_gen_ai32.xml").read_text(encoding="utf-8").strip()
ao = (root / "_gen_ao16.xml").read_text(encoding="utf-8").strip()
c = p.read_text(encoding="utf-8")
pat = r"(?s)                        <!-- 模拟量输入（16位） -->.*?                        <!-- 模拟量输出（8位） -->.*?</GroupBox>\s*</Grid>"
rep = (
    "                        <!-- 模拟量输入：32 路，1-8/9-16/17-24/25-32 对应 PLT1-4；每平台第 6-8 路预留 -->\n"
    + ai
    + "\n\n                        <!-- 模拟量输出：16 路，每平台 4 路；第 4 路预留 -->\n"
    + ao
    + "\n                    </Grid>"
)
n, k = re.subn(pat, rep, c, count=1)
if k != 1:
    raise SystemExit(f"replace count={k}")
p.write_text(n, encoding="utf-8")
print("ok", p)
