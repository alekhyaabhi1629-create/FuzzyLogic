INSTRUCTIONS — UiPath fuzzy vendor match (text lists)

Goal
Match source vendor names to canonical vendor names using Levenshtein similarity.

UiPath steps (short):
1. Create a new Sequence in UiPath Studio.
2. Use Read Text File to load vendors_source.txt into a String variable `srcText`.
   - Split into an array: `srcArr = srcText.Split(new String(){Environment.NewLine}, StringSplitOptions.RemoveEmptyEntries)`
3. Read vendors_target.txt into `tgtText` and `tgtArr` similarly.
4. Add two For Each (TypeArgument=String): outer iterates `srcArr`, inner iterates `tgtArr`.
5. Inside inner loop, add Invoke Code (Language: VB): paste code from invoke_code.vb.
   - Arguments:
     - s1 (In) = current source string
     - s2 (In) = current target string
     - distance (Out) As Int32
6. Compute similarity in an Assign activity:
   - similarity = If(Math.Max(s1.Length, s2.Length) = 0, 1.0, 1.0 - (CDbl(distance) / CDbl(Math.Max(s1.Length, s2.Length))))
7. Track best similarity per source name (store best target and score in variables).
8. After inner loop, append results (source, bestTarget, bestScore) to a List(Of String) or DataTable.
9. At end, Write Text File or Write CSV with results.

Tips
- Normalize case and strip punctuation for better results before matching.
- For large target sets, consider blocking (compare only by first N chars or token sets) to speed up.

Files are in uipath-fuzzy-vendor-match/; open the folder and follow steps above.
