#!/usr/bin/env python3
"""Build the SharpDispatch manual PDF from curated Markdown chapters.

Markdown -> styled HTML (cover page with logo, table of contents, print CSS)
-> headless Microsoft Edge/Google Chrome -> PDF.

Requires: markdown (see tools/requirements-manual.txt). pypdf is optional and
used to report the page count.

Usage:
    python tools/build_manual.py
    python tools/build_manual.py --html-only
    python tools/build_manual.py --keep-html
"""

from __future__ import annotations

import argparse
import base64
import datetime as dt
import html
import os
import re
import subprocess
import sys
import tempfile
from pathlib import Path

import markdown

ROOT = Path(__file__).resolve().parents[1]
MANUAL_DIR = ROOT / "docs" / "manual"
BUILD_DIR = MANUAL_DIR / "_build"
PDF_PATH = MANUAL_DIR / "SharpDispatch-Manual.pdf"
HTML_PATH = BUILD_DIR / "manual.html"
LOGO_PATH = ROOT / "SharpDispatch.jpg"

# Order matters: each file becomes one chapter, starting on a new page.
CHAPTERS = [
    "docs/manual/chapters/00-about.md",
    "docs/getting-started/README.md",
    "docs/guides/dispatchers.md",
    "docs/guides/dependency-injection.md",
    "docs/guides/error-handling.md",
    "docs/guides/testing.md",
    "docs/guides/decorators.md",
    "docs/guides/performance.md",
    "docs/guides/native-aot.md",
    "docs/guides/csharp15.md",
    "docs/guides/advanced-patterns.md",
    "docs/reference/api-reference.md",
    "docs/reference/troubleshooting.md",
    "docs/reference/migration-1x-to-2x.md",
    "docs/manual/chapters/99-appendix.md",
]

LINK_RE = re.compile(r"\[([^\]]+)\]\(([^)\s]+)\)")

CSS = """
:root { --ink:#0f172a; --muted:#475569; --accent:#1d4ed8; --line:#cbd5e1; --code:#f6f8fa; }
* { box-sizing:border-box; }
html, body { margin:0; padding:0; }
body { font-family:"Segoe UI","Inter",system-ui,-apple-system,sans-serif; color:var(--ink);
       font-size:10.5pt; line-height:1.55; }
a { color:var(--accent); text-decoration:none; }
p { margin:0 0 .55em; }
h1,h2,h3,h4 { font-weight:650; line-height:1.25; break-after:avoid; }
h1 { font-size:22pt; margin:0 0 14pt; padding-bottom:6pt; border-bottom:2px solid var(--accent); }
h2 { font-size:15pt; margin:16pt 0 7pt; color:#1e3a8a; }
h3 { font-size:12pt; margin:12pt 0 5pt; }
h4 { font-size:10.5pt; margin:10pt 0 4pt; }
main > h1 { break-before:page; }
ul, ol { margin:0 0 .6em 1.1em; padding:0; }
li { margin:0 0 .25em; }
code { font-family:"Cascadia Mono","Consolas",monospace; font-size:8.8pt;
       background:var(--code); padding:1px 4px; border-radius:3px; }
pre { background:var(--code); border:1px solid #e2e8f0; border-radius:5px;
      padding:8pt 10pt; margin:0 0 .8em; overflow:hidden; }
pre code { background:none; padding:0; font-size:8.2pt; line-height:1.4;
           white-space:pre-wrap; word-break:break-word; }
table { width:100%; border-collapse:collapse; margin:0 0 .9em; font-size:8.8pt; }
th, td { border:1px solid var(--line); padding:4pt 6pt; text-align:left; vertical-align:top; }
th { background:#eff6ff; font-weight:600; }
tr, img, table, pre, blockquote { break-inside:avoid; }
blockquote { margin:0 0 .8em; padding:6pt 10pt; border-left:4px solid var(--accent);
             background:#f8fafc; color:var(--muted); }
blockquote p:last-child { margin-bottom:0; }
hr { border:none; border-top:1px solid var(--line); margin:12pt 0; }
.toc-page { break-after:auto; }
.toc-title { font-size:22pt; border-bottom:2px solid var(--accent); }
.toc ul { list-style:none; margin:0; padding:0; columns:2; column-gap:18mm; }
.toc > ul > li { margin:0 0 5pt; break-inside:avoid; font-weight:600; }
.toc ul ul { columns:1; margin:2pt 0 0 8pt; font-weight:400; font-size:9.3pt; }
.toc a { color:var(--ink); }
.cover { height:297mm; padding:30mm 24mm; color:#fff; display:flex;
         flex-direction:column; justify-content:space-between;
         background:linear-gradient(155deg,#0b1220 0%,#12224a 55%,#1d4ed8 100%);
         break-after:page; -webkit-print-color-adjust:exact; print-color-adjust:exact; }
.cover .logo-card { width:96mm; align-self:center; background:#fff; border-radius:14px;
                    padding:10mm; box-shadow:0 12px 40px rgba(0,0,0,.35); }
.cover .logo-card img { width:100%; display:block; }
.cover .eyebrow { margin:14mm 0 2mm; text-align:center; letter-spacing:.18em;
                  text-transform:uppercase; font-size:9pt; color:#c7d2fe; }
.cover h1 { border:none; margin:0; font-size:38pt; text-align:center; color:#fff; }
.cover .subtitle { margin:3mm 0 0; text-align:center; font-size:15pt; color:#dbeafe; }
.cover .lede { margin:8mm auto 0; max-width:120mm; text-align:center; font-size:10.5pt; color:#bfdbfe; }
.cover .cover-meta { display:flex; justify-content:space-between; font-size:9.5pt;
                     color:#dbeafe; border-top:1px solid rgba(255,255,255,.25);
                     padding-top:5mm; }
@page { size:A4; margin:18mm 16mm 20mm 16mm; }
@page :first { margin:0; }
@page { @bottom-center { content:counter(page); font-size:8pt; color:#64748b; } }
@page :first { @bottom-center { content:none; } }
""".strip()


def project_version() -> str:
    text = (ROOT / "src" / "SharpDispatch" / "SharpDispatch.csproj").read_text(encoding="utf-8")
    match = re.search(r"<Version>([^<]+)</Version>", text)
    return match.group(1) if match else "0.0.0"


def rewrite_links(text: str, source: Path) -> str:
    """Point relative Markdown links at GitHub so they work from the PDF."""

    def replace(match: re.Match[str]) -> str:
        label, target = match.group(1), match.group(2)
        if target.startswith(("http://", "https://", "#", "mailto:", "data:")):
            return match.group(0)
        path_part, _, anchor = target.partition("#")
        if not path_part:
            return match.group(0)
        resolved = (source.parent / path_part).resolve()
        try:
            relative = resolved.relative_to(ROOT).as_posix()
        except ValueError:
            return match.group(0)
        kind = "tree" if resolved.is_dir() else "blob"
        url = f"https://github.com/MPCoreDeveloper/SharpDispatch/{kind}/master/{relative}"
        if anchor:
            url += f"#{anchor}"
        return f"[{label}]({url})"

    return LINK_RE.sub(replace, text)


def load_chapters() -> str:
    chunks: list[str] = []
    for relative in CHAPTERS:
        path = ROOT / relative
        if not path.exists():
            raise SystemExit(f"Chapter not found: {relative}")
        text = path.read_text(encoding="utf-8").lstrip("\ufeff")
        chunks.append(rewrite_links(text, path).strip())
    return "\n\n".join(chunks)


def build_html(body_html: str, toc_html: str, version: str) -> str:
    logo = base64.b64encode(LOGO_PATH.read_bytes()).decode("ascii")
    today = dt.date.today().isoformat()
    title = f"SharpDispatch {version} - Developer Manual"
    return f"""<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="author" content="MPCoreDeveloper">
<title>{html.escape(title)}</title>
<style>
{CSS}
</style>
</head>
<body>
<section class="cover">
  <div>
    <div class="logo-card"><img src="data:image/jpeg;base64,{logo}" alt="SharpDispatch logo"></div>
    <p class="eyebrow">CQRS command dispatching for .NET 11</p>
    <h1>SharpDispatch</h1>
    <p class="subtitle">The complete developer manual</p>
    <p class="lede">Zero-dependency command dispatch, Native AOT and a zero-allocation hot
    path &mdash; from your first command to production tuning.</p>
  </div>
  <div class="cover-meta">
    <span>Version {html.escape(version)}</span>
    <span>{today}</span>
    <span>MIT License</span>
  </div>
</section>
<section class="toc-page">
  <h1 class="toc-title">Contents</h1>
  {toc_html}
</section>
<main>
{body_html}
</main>
</body>
</html>
"""


def find_browser() -> Path:
    import shutil

    candidates: list[str] = [
        os.environ.get("EDGE_PATH", ""),
        os.environ.get("CHROME_PATH", ""),
        r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
        r"C:\Program Files\Microsoft\Edge\Application\msedge.exe",
        r"C:\Program Files\Google\Chrome\Application\chrome.exe",
        r"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe",
        "/usr/bin/google-chrome",
        "/usr/bin/chromium",
        "/usr/bin/chromium-browser",
        "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome",
        "/Applications/Microsoft Edge.app/Contents/MacOS/Microsoft Edge",
    ]
    for name in ("msedge", "google-chrome", "chromium", "chrome"):
        found = shutil.which(name)
        if found:
            candidates.append(found)

    for candidate in candidates:
        if candidate and Path(candidate).exists():
            return Path(candidate)

    raise SystemExit(
        "Microsoft Edge or Google Chrome was not found. Install one or set EDGE_PATH/CHROME_PATH."
    )


def render_pdf(source_html: Path, target_pdf: Path) -> None:
    browser = find_browser()
    target_pdf.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory(prefix="sharpdispatch-pdf-") as profile:
        command = [
            str(browser),
            "--headless=new",
            "--disable-gpu",
            "--no-pdf-header-footer",
            "--run-all-compositor-stages-before-draw",
            "--virtual-time-budget=15000",
            f"--user-data-dir={profile}",
            f"--print-to-pdf={target_pdf}",
            source_html.as_uri(),
        ]
        result = subprocess.run(command, capture_output=True, text=True, timeout=180)

    if result.returncode != 0 or not target_pdf.exists() or target_pdf.stat().st_size == 0:
        sys.stderr.write(result.stdout + result.stderr)
        raise SystemExit("PDF generation failed.")


def pdf_page_count(path: Path) -> int:
    try:
        from pypdf import PdfReader

        return len(PdfReader(str(path)).pages)
    except Exception:
        data = path.read_bytes()
        return data.count(b"/Type /Page") - data.count(b"/Type /Pages")


def main() -> int:
    parser = argparse.ArgumentParser(description="Build the SharpDispatch manual PDF.")
    parser.add_argument("--html-only", action="store_true", help="only write the HTML")
    parser.add_argument("--keep-html", action="store_true", help="keep the intermediate HTML")
    args = parser.parse_args()

    if not LOGO_PATH.exists():
        raise SystemExit(f"Logo not found: {LOGO_PATH}")

    BUILD_DIR.mkdir(parents=True, exist_ok=True)
    version = project_version()

    chapters = load_chapters()
    converter = markdown.Markdown(
        extensions=["extra", "toc", "sane_lists", "attr_list"],
        extension_configs={"toc": {"toc_depth": "1-2", "permalink": False}},
    )
    body_html = converter.convert(chapters)
    toc_html = getattr(converter, "toc", "")

    HTML_PATH.write_text(build_html(body_html, toc_html, version), encoding="utf-8")
    print(f"HTML: {HTML_PATH}")

    if args.html_only:
        return 0

    render_pdf(HTML_PATH, PDF_PATH)
    pages = pdf_page_count(PDF_PATH)
    size_kb = PDF_PATH.stat().st_size / 1024
    print(f"PDF:  {PDF_PATH} ({pages} pages, {size_kb:.0f} KB)")

    if not args.keep_html and HTML_PATH.exists():
        HTML_PATH.unlink()

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
