"""Fails the build if RoboFlox contains names or marks of the project it was derived from.

    python tools/check_branding.py            # sources
    python tools/check_branding.py --bin DIR  # also scan build output in DIR

Scans file contents (UTF-8 and UTF-16) and file names. The only allowed exception is
THIRD-PARTY-NOTICES.txt, which must keep the original MIT copyright notices.
The word list is base64-encoded so the list itself doesn't count as a mention.
Exit code 1 when anything is found, so it can gate CI.
"""
import argparse
import base64
import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
SRC = ROOT / "src" if (ROOT / "src").exists() else ROOT
WORDS = base64.b64decode("ZmlzaHN0cmFwCmJsb3hzdHJhcApyZXR1cm5ycXQKZmlzaGpvCnBpenphYm94ZXIKYmx1ZXBpbGxlZGdyZWF0CmZpc2h0cmFwCmZyb3N0c3RyYXAKY29yZXN0cmFwCjdhMzlmYgo5ODFiZmUKNGQzZGZmCmJsb3hzaGFkZQp4U3NhbWpBVTg0ClNSczV6YjlCSmQKZGlzY29yZApnaF91c2Vy").decode().split("\n")
PATTERN = re.compile("|".join(map(re.escape, WORDS)), re.I)
ALLOWED = {"THIRD-PARTY-NOTICES.txt", "check_branding.py"}
SKIP_DIRS = {".git", "bin", "obj", ".vs", "docs"}


def scan_tree(base: pathlib.Path, include_build: bool = False):
    hits = []
    for f in base.rglob("*"):
        rel = f.relative_to(base)
        if not include_build and any(p in SKIP_DIRS for p in rel.parts):
            continue
        if f.name in ALLOWED:
            continue
        if PATTERN.search(f.name):
            hits.append(f"{rel}: file name")
        if f.is_file():
            data = f.read_bytes().lower()
            for w in WORDS:
                for enc in ("utf-8", "utf-16-le"):
                    if w.lower().encode(enc) in data:
                        hits.append(f"{rel} ({enc})")
                        break
    return hits


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--bin", type=pathlib.Path, help="build output folder to scan as well")
    a = ap.parse_args()

    hits = scan_tree(SRC)
    for f in (SRC / "RoboFlox").rglob("*.xaml") if (SRC / "RoboFlox").exists() else []:
        if "obj" in f.parts or "bin" in f.parts:
            continue
        if re.search(r'Icon="[^"]*Fish', f.read_text(encoding="utf-8-sig")):
            hits.append(f"{f.relative_to(SRC)}: fish-shaped icon")
    if a.bin:
        hits += [f"[bin] {h}" for h in scan_tree(a.bin, include_build=True)]

    if hits:
        print("Found:")
        print("\n".join("  " + h for h in sorted(set(hits))))
        return 1
    print("ok: clean")
    return 0


if __name__ == "__main__":
    sys.exit(main())
