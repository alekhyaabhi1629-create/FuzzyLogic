INSTRUCTIONS — UiPath Base64 to standard PDF

Goal
Decode a Base64 string (or a file containing one) and write it out as a valid `.pdf`.

UiPath steps (short):
1. Create a new Sequence in UiPath Studio.
2. Get the Base64 text into a String variable `b64Text`:
   - From a file: Read Text File → `b64Text`
   - From an API: HTTP Request → parse the JSON → `JObject.Parse(response)("fileContent").ToString`
   - From a queue: `in_TransactionItem.SpecificContent("fileContent").ToString`
3. Assign the output path, e.g. `outPdf = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "invoice.pdf")`
4. Add an Invoke Code activity (Language: VB) and paste the contents of `invoke_code.vb`.
5. Click Edit Arguments and add exactly these five:

   | Name          | Direction | Type    | Value       |
   |---------------|-----------|---------|-------------|
   | in_Base64     | In        | String  | `b64Text`   |
   | in_OutputPath | In        | String  | `outPdf`    |
   | out_PdfPath   | Out       | String  | `pdfPath`   |
   | out_Success   | Out       | Boolean | `success`   |
   | out_Message   | Out       | String  | `message`   |

   Argument names must match the code exactly — Invoke Code binds by name, and a typo shows up as
   "Compiler error(s) encountered processing expression".
6. Add an If activity on `success`:
   - Then: Log Message (Info) `message`, then continue with `pdfPath`
   - Else: Log Message (Error) `message`, or Throw `New BusinessRuleException(message)`
7. Optional verification — add Read PDF Text on `pdfPath`, or Get File Info and check the size is non-zero.

Notes
- The activity writes bytes verbatim; it does not re-render or convert other formats. If the Base64
  is a DOCX or PNG, step 5 fails with "found no %PDF- header" rather than producing a broken `.pdf` —
  convert those with Word/Excel activities or a document API first.
- Large files: Base64 is ~33% bigger than the raw bytes, and both the string and the byte array sit in
  memory at once. For files over ~50 MB, stream instead — write the Base64 to a temp file and use
  `System.Security.Cryptography.FromBase64Transform` with a `CryptoStream`.
- Password-protected PDFs decode fine; the password is inside the PDF, so downstream Read PDF Text
  activities still need it.
- Windows-legacy vs Windows/cross-platform projects both work — the code only uses `System.IO`,
  `System.Text` and `Convert`.
- Running from Orchestrator: prefer an absolute path or an Orchestrator asset for `in_OutputPath`.
  `Environment.CurrentDirectory` on an unattended robot is the package folder, not your project folder.

Try it
Open `Main.xaml` and run it from the repo root — it converts `sample_base64.txt` (a real one-page PDF)
into `sample_output.pdf` in the same folder, with the same decoding logic inlined and no arguments to wire.
