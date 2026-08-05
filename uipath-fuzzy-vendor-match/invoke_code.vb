' VB.NET Levenshtein distance function for UiPath Invoke Code
' Parameters expected in Invoke Code activity:
'   s1 As String, s2 As String, ByRef distance As Int32
'
Dim a As String = If(s1, String.Empty).ToLower()
Dim b As String = If(s2, String.Empty).ToLower()
Dim n As Integer = a.Length
Dim m As Integer = b.Length
If n = 0 Then
    distance = m
    Return
End If
If m = 0 Then
    distance = n
    Return
End If
Dim d(n, m) As Integer
For i As Integer = 0 To n
    d(i, 0) = i
Next
For j As Integer = 0 To m
    d(0, j) = j
Next
For i As Integer = 1 To n
    For j As Integer = 1 To m
        Dim cost As Integer = If(a(i - 1) = b(j - 1), 0, 1)
        d(i, j) = Math.Min(Math.Min(d(i - 1, j) + 1, d(i, j - 1) + 1), d(i - 1, j - 1) + cost)
    Next
Next
distance = d(n, m)
