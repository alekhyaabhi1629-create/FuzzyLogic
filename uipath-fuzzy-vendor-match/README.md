UiPath Fuzzy Vendor Match

Overview
- Minimal assets to run fuzzy vendor-name matching in UiPath using a Levenshtein distance Invoke Code activity.

Files
- vendors_source.txt — source vendor names to match
- vendors_target.txt — canonical vendor names to match against
- invoke_code.vb — VB.NET Levenshtein function for UiPath Invoke Code
- INSTRUCTIONS.md — step-by-step for wiring the UiPath sequence

Quick usage
1. Open UiPath Studio and create/open a new Sequence project.
2. Place two Read Text File activities to load vendors_source.txt and vendors_target.txt (one name per line).
3. Use For Each over source names and nested For Each over target names.
4. Add Invoke Code activity with the VB.NET function from invoke_code.vb (see INSTRUCTIONS.md for parameter details).
5. Track best match and write results to a CSV or log.

This repo provides sample vendor lists and the exact Invoke Code snippet to copy into UiPath.
