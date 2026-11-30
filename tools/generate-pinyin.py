"""Build the local workshop search dictionary from the Windows ICU Han-Latin data."""
import ctypes as c
import pathlib
import unicodedata

icu = c.CDLL("icu.dll")
icu.utrans_openU.restype = c.c_void_p
error = c.c_int()
handle = icu.utrans_openU(c.c_wchar_p("Han-Latin"), -1, 0, None, 0, None, c.byref(error))
assert handle and error.value <= 0
rows = []
for code in range(0x3400, 0xa000):
    buf = c.create_unicode_buffer(chr(code), 64)
    length = c.c_int(1)
    limit = c.c_int(1)
    icu.utrans_transUChars(c.c_void_p(handle), buf, c.byref(length), 64, 0, c.byref(limit), c.byref(error))
    assert error.value <= 0
    syllable = "".join(x for x in unicodedata.normalize("NFD", buf.value).replace("u\u0308", "v") if x.isascii() and x.isalpha()).lower()
    if syllable:
        rows.append(chr(code) + syllable)
icu.utrans_close(c.c_void_p(handle))
path = pathlib.Path(__file__).resolve().parents[1] / "src/BetterCards/Modular/Pinyin.txt"
path.write_text("\n".join(rows), encoding="utf8")
