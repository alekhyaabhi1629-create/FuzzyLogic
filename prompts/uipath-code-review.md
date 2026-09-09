# UiPath Code Review Prompt

A reusable prompt for having an AI assistant (Claude, UiPath Autopilot, Copilot, etc.)
review a UiPath RPA project. Copy the block below, fill in the `<<...>>` placeholders,
and paste it along with — or pointed at — the project files.

---

## The prompt

````text
You are a senior UiPath RPA developer performing a code review of an automation project.

## Project under review
- Project name: <<project name>>
- Project type: <<Process | Library | Test Automation>> — <<Windows-Legacy | Windows | Cross-platform>>
- Design pattern: <<REFramework | Simple sequence | State machine | Other>>
- Runs on: <<attended | unattended>>, orchestrated by <<Orchestrator folder/queue, or "none">>
- Business purpose: <<one or two sentences: what the process does, what the inputs and outputs are>>
- Scope of this review: <<whole project | these files | the diff on branch X>>

## What to read
Review every file supplied, including:
- `.xaml` workflows — read the raw XML, not just the activity names. Check arguments,
  variable scopes, `DisplayName`s, selectors, `TypeArgument`s, and any embedded
  `InvokeCode` / `InvokeWorkflowFile` bodies.
- `project.json` — dependencies, versions, compatibility, expression language, entry points.
- `Data/Config.xlsx` (or equivalent), `.settings`, `.json` config files.
- Any embedded or standalone VB.NET / C# / PowerShell / Python code.
- Tests (`.xaml` test cases), `README`, and setup docs.

Do not guess at the contents of a file you were not given. If a finding depends on a
file you cannot see, say so explicitly and mark the finding as "unverified".

## Review checklist

Go through each area and report what is actually wrong, not what is merely absent by convention.

1. **Correctness and logic**
   - Off-by-one errors, wrong comparison operators, inverted conditions.
   - Loop termination, unbounded loops, and nested-loop complexity.
   - Null / empty / whitespace handling on every external input.
   - Type mismatches and unsafe casts (`CInt`, `CDbl`, `DirectCast`) that can throw.
   - Culture-sensitive parsing and formatting (dates, decimals) — is `CultureInfo` pinned?
   - Ties, duplicates, and "no result found" paths — is the fallback behavior defined?

2. **Exception handling and resilience**
   - Every external interaction (file, UI, API, DB, mail) wrapped in Try/Catch at a
     sensible level — not one giant Try/Catch that swallows everything.
   - Business Rule Exception vs System Exception used correctly and distinguishably.
   - Catch blocks that swallow exceptions silently, or catch `System.Exception` where a
     narrower type is meant.
   - Retry Scope / Retry mechanism present where transient failures are expected, with a
     bounded retry count and a real retry interval.
   - Cleanup / Finally blocks: are applications closed, files released, connections
     disposed on the failure path?
   - For REFramework: correct use of `SetTransactionStatus`, retry numbers, and
     `KillAllProcesses` / init-state recovery.

3. **Workflow design and maintainability**
   - Workflows small and single-purpose; nothing over ~100 activities or deeply nested
     beyond ~4 levels.
   - Reusable logic extracted into invoked workflows or a library, not copy-pasted.
   - Arguments (`in`/`out`/`in_out`) used for workflow interfaces; variables scoped as
     tightly as possible — flag anything scoped to the root that need not be.
   - Naming conventions: `in_`/`out_`/`io_` argument prefixes, `dt_`, `str_`, `int_`
     (or the project's own convention, applied consistently), PascalCase workflow names.
   - Every non-trivial activity has a meaningful `DisplayName`; annotations on anything
     non-obvious. Flag default names like "Assign", "Sequence", "Invoke Code".
   - Hardcoded values (paths, URLs, thresholds, credentials, email addresses, magic
     numbers) that belong in `Config.xlsx`, Orchestrator assets, or arguments.

4. **Security**
   - Credentials, API keys, tokens, or connection strings in plain text — in XAML,
     config files, code, or comments. This is always a high-severity finding.
   - Credentials read from Orchestrator assets / Windows Credential Manager and held as
     `SecureString` rather than `String`.
   - PII or sensitive business data written to logs, filenames, or exception messages.
   - Injection risks in dynamic SQL, shell commands, or selectors built by concatenation.
   - File paths built from unvalidated input; writes outside the intended folder.

5. **Selectors and UI automation** (if applicable)
   - Dynamic selectors parameterized with variables instead of brittle indexes
     (`idx='3'`), absolute coordinates, or full window titles with volatile text.
   - Wildcards used deliberately, not scattershot.
   - Explicit waits (`WaitForReady`, element-exists checks) instead of `Delay` activities.
   - `Timeout` values set explicitly where the default is unsuitable.
   - Modern activities / UI Automation version consistent across the project.

6. **Performance**
   - Algorithmic cost: nested loops over large collections, repeated `O(n²)` scans,
     recomputation inside loops that could be hoisted out.
   - Reading or writing a file, or hitting Orchestrator / an API, inside a loop.
   - DataTable operations that should be a single `Select`, `Join`, or LINQ query.
   - Excel activities used in a loop where a single read/write of the range would do.
   - Whether the workload justifies queues + multiple robots rather than one linear run.

7. **Logging and observability**
   - `Log Message` at start/end of each major step, with a level that makes sense
     (`Info` for milestones, `Error` for handled failures, `Trace` for debug-only noise).
   - Log messages that include the transaction identifier and enough context to debug
     from Orchestrator alone — not `"Done"` or `"in loop"`.
   - `Add Log Fields` for correlation on long-running processes.
   - No `Write Line` / `MessageBox` left in an unattended process.

8. **Orchestrator and deployment readiness**
   - Assets, queues, storage buckets, and credentials referenced by name — do those
     names live in config rather than being hardcoded per environment?
   - Queue item retry, deadline, and priority set intentionally.
   - `project.json` dependencies pinned to specific versions, no unused packages,
     compatibility and target framework consistent with where it will run.
   - Relative paths only — flag `Environment.CurrentDirectory`, `C:\Users\...`,
     mapped drives, and anything that assumes a developer's machine.
   - Output folder / temp file cleanup between runs.

9. **Data handling**
   - CSV/Excel writing: proper quoting and escaping rather than stripping delimiters;
     encoding specified; headers written.
   - Idempotency — what happens if the process reruns on the same input?
   - Concurrency — can two robots touch the same file or row at once?

10. **Testing and documentation**
    - Test cases or a documented manual test plan for the main and exception paths.
    - README covering prerequisites, config values, how to run, and expected output.
    - Comments/annotations that match what the code actually does.

## Severity rubric
- **Critical** — will fail in production, corrupts data, or exposes credentials/PII.
- **High** — likely to fail on realistic inputs, or silently produces wrong results.
- **Medium** — maintainability, performance, or robustness problem that will bite later.
- **Low** — convention, naming, readability, or documentation nit.

## Output format

Start with a 3–5 sentence summary: what the automation does, whether it is fit to run
unattended in production as written, and the single most important thing to fix.

Then a findings table, most severe first:

| # | Severity | Area | File / Workflow → Activity | Finding |
|---|----------|------|----------------------------|---------|

Then, for each finding, in the same order:

**#N — <short title>** (Severity, Area)
- **Where:** `<file>` → `<activity DisplayName path>` (line/XML element if you can pin it)
- **What's wrong:** one or two sentences.
- **Why it matters:** the concrete failure — the input or condition that triggers it and
  the resulting behavior. If you cannot describe a concrete failure, downgrade it to Low
  or drop it.
- **Fix:** the specific change — activity to use, expression to write, or config key to
  add. Give the actual expression or code, not a description of it.

Close with **"Looks good"** — 3–5 things the project does correctly, so the author knows
what not to change.

## Rules
- Anchor every finding to a specific file and activity. No generic "consider adding
  error handling" without saying where and around what.
- Report real defects over style preferences. A convention violation is Low unless it
  actually causes confusion or breakage.
- Do not invent activities, package names, or API signatures. If you are unsure whether
  an activity exists in the referenced package version, say so.
- If the project is small and genuinely fine, say that. Do not pad the list.
- Ask before rewriting: propose the fixes, do not restructure the project unprompted.
````

---

## Short version

For a quick pass, when the full checklist is more than the change warrants:

````text
Review this UiPath project as a senior RPA developer. Read the raw XAML, project.json,
and any embedded VB/C# code. Look for: logic errors and unhandled null/empty inputs;
missing or over-broad Try/Catch and Retry Scope; hardcoded paths, credentials, and magic
numbers that belong in Config or Orchestrator assets; brittle selectors and Delay-based
waits; nested loops or per-iteration I/O that won't scale; missing or useless Log Message
calls; and unsafe CSV/Excel output. For each finding give: file → activity, what's wrong,
the concrete failure it causes, and the exact fix. Order by severity (Critical/High/
Medium/Low). Skip style nits unless they cause real confusion. End with what the project
does well.
````

---

## Using it in this repo

The `uipath-fuzzy-vendor-match/` project fills the placeholders like this:

````text
- Project name: UiPath Fuzzy Vendor Match
- Project type: Process — Windows
- Design pattern: Simple sequence (single InvokeCode activity)
- Runs on: attended, orchestrated by none
- Business purpose: Reads vendor names from vendors_source.txt, matches each to the
  closest canonical name in vendors_target.txt using Levenshtein similarity, and writes
  source/best-match/score rows to results.csv.
- Scope of this review: uipath-fuzzy-vendor-match/ (Main.xaml, invoke_code.vb,
  INSTRUCTIONS.md, README.md, the two vendor list fixtures)
````

Areas 1, 6, 8, and 9 of the checklist are the load-bearing ones for that project: the
match is an O(n×m) double loop with the distance matrix reallocated per pair, paths are
built from `Environment.CurrentDirectory`, commas are stripped from vendor names instead
of the CSV being quoted, and there is no tie-break or minimum-score threshold on
`bestMatch`.
