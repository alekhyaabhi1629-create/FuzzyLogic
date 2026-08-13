' VB.NET Base64 -> standard PDF converter for UiPath Invoke Code
' Arguments to define on the Invoke Code activity:
'   in_Base64      In    String    Base64 text (raw, line-wrapped, or a data: URI)
'   in_OutputPath  In    String    Full path of the .pdf to write (folders are created if missing)
'   out_PdfPath    Out   String    Path actually written (empty on failure)
'   out_Success    Out   Boolean   True when a valid PDF was written
'   out_Message    Out   String    Failure reason, or a short success note
'
out_PdfPath = String.Empty
out_Success = False
out_Message = String.Empty

Dim raw As String = If(in_Base64, String.Empty).Trim()
If raw.Length = 0 Then
    out_Message = "Base64 input was empty."
    Return
End If

' 1. Drop a data URI prefix, e.g. "data:application/pdf;base64,JVBERi0xLj..."
Dim marker As Integer = raw.IndexOf("base64,", StringComparison.OrdinalIgnoreCase)
If marker >= 0 AndAlso raw.StartsWith("data:", StringComparison.OrdinalIgnoreCase) Then
    raw = raw.Substring(marker + 7)
End If

' 2. Strip line breaks, spaces and quotes left over from files, JSON payloads or copy/paste
Dim sb As New System.Text.StringBuilder(raw.Length)
For Each ch As Char In raw
    If Not Char.IsWhiteSpace(ch) AndAlso ch <> """"c Then
        sb.Append(ch)
    End If
Next
Dim b64 As String = sb.ToString()

' 3. URL-safe Base64 (common in REST responses) -> standard alphabet, then restore padding
b64 = b64.Replace("-"c, "+"c).Replace("_"c, "/"c).TrimEnd("="c)
Dim remainder As Integer = b64.Length Mod 4
If remainder = 1 Then
    out_Message = "Base64 length " & b64.Length.ToString() & " is invalid - the string looks truncated."
    Return
ElseIf remainder > 0 Then
    b64 = b64.PadRight(b64.Length + (4 - remainder), "="c)
End If

' 4. Decode
Dim bytes As Byte() = Nothing
Try
    bytes = Convert.FromBase64String(b64)
Catch ex As FormatException
    out_Message = "Input is not valid Base64: " & ex.Message
    Return
End Try
If bytes.Length = 0 Then
    out_Message = "Base64 decoded to zero bytes."
    Return
End If

' 5. A standard PDF starts with "%PDF-". The spec tolerates junk (BOM, stray header) in front of
'    it, but many viewers do not, so trim anything ahead of the marker.
Dim head As String = System.Text.Encoding.ASCII.GetString(bytes, 0, Math.Min(1024, bytes.Length))
Dim offset As Integer = head.IndexOf("%PDF-")
If offset < 0 Then
    out_Message = "Decoded " & bytes.Length.ToString() & " bytes but found no %PDF- header - this Base64 is not a PDF."
    Return
ElseIf offset > 0 Then
    Dim trimmed(bytes.Length - offset - 1) As Byte
    Array.Copy(bytes, offset, trimmed, 0, trimmed.Length)
    bytes = trimmed
End If

' 6. Resolve the target path and make sure the folder exists
Dim target As String = If(String.IsNullOrWhiteSpace(in_OutputPath), System.IO.Path.Combine(Environment.CurrentDirectory, "output.pdf"), in_OutputPath.Trim())
If Not target.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) Then
    target &= ".pdf"
End If
target = System.IO.Path.GetFullPath(target)
Dim folder As String = System.IO.Path.GetDirectoryName(target)
If Not String.IsNullOrEmpty(folder) AndAlso Not System.IO.Directory.Exists(folder) Then
    System.IO.Directory.CreateDirectory(folder)
End If

System.IO.File.WriteAllBytes(target, bytes)

' 7. Report. A complete PDF ends with %%EOF; flag it when missing instead of failing, because
'    the file is still usually readable and the caller may want to log the warning.
Dim tailLength As Integer = Math.Min(1024, bytes.Length)
Dim tail As String = System.Text.Encoding.ASCII.GetString(bytes, bytes.Length - tailLength, tailLength)
out_PdfPath = target
out_Success = True
If tail.IndexOf("%%EOF") < 0 Then
    out_Message = "Wrote " & bytes.Length.ToString() & " bytes to " & target & " (warning: no %%EOF trailer - the source may be incomplete)."
Else
    out_Message = "Wrote " & bytes.Length.ToString() & " bytes to " & target & "."
End If
