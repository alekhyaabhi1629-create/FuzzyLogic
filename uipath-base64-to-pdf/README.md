UiPath Base64 to PDF

Overview
- Minimal assets to turn a Base64-encoded file (string, .txt file, or API response) into a standard `.pdf` on disk, using a single Invoke Code activity — no external packages or Document Understanding needed.

Files
- invoke_code.vb — VB.NET snippet for Invoke Code, driven by arguments (recommended for reuse)
- Main.xaml — runnable sequence that converts `sample_base64.txt` to `sample_output.pdf`
- sample_base64.txt — a real Base64-encoded one-page PDF for testing
- INSTRUCTIONS.md — step-by-step for wiring the UiPath sequence

What the code handles
- Line-wrapped Base64 (76-char lines from files or MIME payloads)
- `data:application/pdf;base64,...` data URI prefixes
- URL-safe Base64 (`-` and `_`) returned by many REST APIs
- Missing `=` padding, and stray quotes/whitespace from JSON or copy/paste
- Validates the decoded bytes start with the `%PDF-` header, trimming a BOM or leading junk, so you get a file viewers actually open rather than a `.pdf` full of garbage
- Creates the output folder if it does not exist

Quick usage
1. Open UiPath Studio and create/open a Sequence project.
2. Add an Invoke Code activity (Language: VB) and paste `invoke_code.vb`.
3. Define the arguments listed at the top of that file (`in_Base64`, `in_OutputPath`, `out_PdfPath`, `out_Success`, `out_Message`).
4. Feed `in_Base64` from wherever the data comes from — Read Text File, an HTTP Request response, a queue item, or an Outlook attachment.
5. Check `out_Success` and log `out_Message`; use `out_PdfPath` downstream (Read PDF Text, attach to mail, move to a share).

To try it end to end, run `Main.xaml` from the repo root — it reads `sample_base64.txt` and writes `sample_output.pdf` next to it.
