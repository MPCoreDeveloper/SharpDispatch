# SharpDispatch manual

This folder contains the source and the generated PDF of the complete SharpDispatch manual.

- **Generated PDF:** [`SharpDispatch-Manual.pdf`](SharpDispatch-Manual.pdf)
- **Chapters:** [`chapters/`](chapters/) and the curated documentation under `docs/`
- **Build tool:** [`tools/build_manual.py`](../../tools/build_manual.py) with
  [`tools/build-manual.ps1`](../../tools/build-manual.ps1)

## Contents

The manual is assembled from the following sources, in order:

1. About this manual (`chapters/00-about.md`)
2. Getting Started (`docs/getting-started/README.md`)
3. Dispatchers (`docs/guides/dispatchers.md`)
4. Dependency injection and lifetimes (`docs/guides/dependency-injection.md`)
5. Error handling, results and cancellation (`docs/guides/error-handling.md`)
6. Testing commands and handlers (`docs/guides/testing.md`)
7. Decorators (`docs/guides/decorators.md`)
8. Performance tuning (`docs/guides/performance.md`)
9. Native AOT (`docs/guides/native-aot.md`)
10. C# 15 and .NET 11 (`docs/guides/csharp15.md`)
11. Advanced patterns (`docs/guides/advanced-patterns.md`)
12. API reference (`docs/reference/api-reference.md`)
13. Troubleshooting (`docs/reference/troubleshooting.md`)
14. Migrating from 1.x to 2.0 (`docs/reference/migration-1x-to-2x.md`)
15. Appendix (`chapters/99-appendix.md`)

## Regenerate the PDF

Prerequisites:

- Python 3.10+
- `python -m pip install -r tools/requirements-manual.txt`
- Microsoft Edge or Google Chrome (headless printing)

From the repository root:

```powershell
./tools/build-manual.ps1
```

or directly:

```bash
python tools/build_manual.py
```

The script concatenates the chapters, converts Markdown to HTML (Markdig-equivalent Python
`markdown` with tables and a table of contents), renders a cover page with the SharpDispatch logo,
and prints the result to `docs/manual/SharpDispatch-Manual.pdf` using the installed browser in
headless mode.

Useful options:

```bash
python tools/build_manual.py --html-only   # write the intermediate HTML, skip the PDF
python tools/build_manual.py --keep-html   # keep the intermediate HTML in _build/ for debugging
```

## Editing

Edit the Markdown sources, then regenerate. If you add a chapter, add it to the `CHAPTERS` list in
`tools/build_manual.py` and to the contents above. Do not edit the PDF by hand.
