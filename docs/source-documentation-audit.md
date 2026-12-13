# Source documentation audit

Baseline: `6357e30010febf3eefc3f799f1b3d519c46d6c83` on `main`.

| Inventory | Tracked files | Physical lines, including comments and blanks |
| --- | ---: | ---: |
| Library C# sources | 809 | 80,975 |
| Test C# sources | 224 | 35,644 |
| Benchmark C# sources | 145 | 12,157 |
| PowerShell scripts | 195 | 23,204 |
| GitHub Actions workflows | 3 | 561 |
| Repository files | 1,659 | |

Use `git ls-tree -r --name-only 6357e30010febf3eefc3f799f1b3d519c46d6c83` for the full file inventory. PowerShell scripts include 183 under `docs`, six under `tools`, four under `build`, and two under `benchmarks`.

## API coverage

Run `dotnet build src/MetaheuristicsPlatform/MetaheuristicsPlatform.csproj -c Release -t:Rebuild` to enforce CS1591 for the library. The baseline emits 3,807 CS1591 diagnostics. The current library build emits zero. CS1591 is an error by default for the library. Auxiliary projects retain their existing suppression. This check is stricter than a text search because the compiler determines which declarations are externally visible. It checks the presence of XML comments. Review must still confirm parameter coverage, return contracts, exceptions, and the accuracy of the documentation.

Doxygen retains `EXTRACT_ALL = YES` during the migration so existing generated declarations remain discoverable. With this mode, Doxygen suppresses undocumented-member warnings. Use the compiler for coverage and Doxygen's existing diagnostic gate for generation.

## Repository-wide line inventory

Run `pwsh -NoProfile -File tools/Measure-SourceLineComments.ps1` from the repository root for counts by file. The report uses Roslyn's C# token and comment trivia spans and PowerShell's parser tokens. The count requires a nonempty inline comment on the same physical line. It excludes standalone comments and blank lines. It neither judges explanatory quality nor verifies the language. C# source in inactive preprocessor branches is reported separately. Workflow YAML and embedded commands are listed for manual review.

| Source group | Files measured | Code lines | With an inline comment |
| --- | ---: | ---: | ---: |
| Library C# | 809 | 66,672 | 66,669 |
| Test C# | 224 | 30,341 | 30,335 |
| Benchmark C# | 145 | 10,418 | 10,416 |
| Tool C# | 2 | 149 | 149 |
| PowerShell | 196 | 19,470 | 18,474 |
| **Total** | **1,376** | **127,050** | **126,043**** |

### Cross-cutting contracts

This batch documents the public stopping criteria, the standard optimization result, objective comparison, and the problem and stopping interfaces. The strict compiler run reports no CS1591 diagnostic in the stopping module or on the optimization result. The problem interface, stopping interface, and stopping decision also have a same-line English comment on every one of their 23 code lines.

### Catalog and execution contracts

This batch documents all 155 public algorithm keys against the names in the repository's catalog. The catalog key file and nine lifecycle, classification, and scheduling enums have same-line English comments on all 387 code lines. The batch also documents the execution policy, range executor, configuration, and span-based continuous evaluation contracts. No CS1591 diagnostic remains in the 16 files changed by this batch.

### Evaluation, tests, and automation

The evaluation batch documents cache identity, concurrent lookup, snapshot ownership, and replay of Lamarckian feedback. It also documents evaluation-stage interfaces and the catalog entry record. No CS1591 diagnostic remains in the 14 edited library files. Ten files gained English comments on all 106 of their code lines, including two tests, two benchmark files, the automation preflight, and five library files. Three additional build and syntax-check scripts gained English comments on all 55 of their code lines. Roslyn and a PowerShell token comparison confirmed that comments left the existing executable statements intact.

### Scientific reference declarations

All 122 reference files flagged by the preceding compiler audit now have XML documentation on every public declaration and an English inline comment on all 2,046 code lines. The property summaries use the titles and years already stored in the repository. This batch preserves every bibliographic literal and does not establish independent verification of those publications. The strict check reports zero CS1591 diagnostics in the batch, down from 320. Five compact class declarations were split across lines to attach XML comments to both declarations. The five other reference files already passed CS1591 and were annotated line by line in the same migration. All 127 tracked `*References.cs` files now pass both checks, covering 2,137 code lines.

### Repeated optimizer and configuration contracts

Across 278 library files, the batch adds XML documentation and a same-line English explanation to 680 declarations selected from the preceding compiler diagnostics. The documented declarations cover optimizer descriptors, execution signatures with known common parameter names, default settings, configuration validators, and frequently shared parameters. The compiler comparison matched diagnostics by file and symbol, ignoring line shifts, and found exactly 680 removed with no additions. Full optimizer implementations and their algorithm-specific scientific explanation remain open.

### Algorithm types, phases, and configuration contracts

This batch resolves 373 CS1591 diagnostics across 223 files. It documents 100 optimizer types using the existing catalog names and applicability, plus optimizer overloads, lifecycle phases, checkpoint records, and configuration properties. XML comments on compact declarations required some declarations to begin on new physical lines. The inline-comment count is unchanged.

### Evaluation, neighborhood, and search extension contracts

This batch resolves 136 CS1591 diagnostics across 69 library files. It documents core interfaces for move application, neighborhood enumeration and sampling, trajectory acceptance, DE adaptation and archiving, and tabu search. Roslyn symbol matching was used to transfer matching interface or override summaries to 107 declarations whose contracts agreed. Four interfaces also received English inline comments on all 30 of their code lines.

### Parameter defaults, checkpoint values, and build workflow

This batch resolves 437 CS1591 diagnostics across 144 library files. It documents configuration types, declared defaults, selected algorithm-specific settings, checkpoint values, and lifecycle phases. The build workflow also has English comments on all 43 nonblank lines. Its YAML text outside the embedded command and the PowerShell command tokens were verified unchanged after removing the new comments. Workflow lines are outside the automated C# and PowerShell coverage table.

### Checkpoint records, construction contracts, and component keys

This batch resolves 611 CS1591 diagnostics across 168 library files without adding new ones. It documents 44 positional records and their 274 fields, checkpoint properties, public constructors, optimization and cooling entry points, and 79 catalog component keys. All 179 code lines in the seven component-key files now have English inline comments.

### Final compiler-reported API gaps

This batch documents the remaining 265 compiler-reported declarations in 119 library files. It covers differential evolution buffers and sampling, particle swarm policies, tabu feedback, evaluation instrumentation, hybrid search, and reproducibility. Seven files have complete same-line English comments, adding 95 annotated code lines. A temporary undocumented public type verified that the default library build fails with CS1591. The probe was removed after the check.

### Source, test, benchmark, and script line comments

This batch adds 16,212 English inline comments in 1,044 files. It explains shared optimization contracts, validation and cancellation checkpoints, reproducible test and benchmark setup, and the inputs and checks used by the documentation scripts. Five matched multiobjective fixtures now have an English comment on every code line, including their objective equations and pairwise dominance assertions. That batch brought C# and PowerShell coverage to 20,389 of 127,050 physical code lines.

### Workflow lines and code contracts

The next batch adds 4,642 same-line C# and PowerShell comments across 794 files. It surfaces existing member and argument contracts at their declaration lines, identifies indexed iteration, and explains how the documentation scripts locate and validate their inputs. That batch left 102,019 C# and PowerShell code lines without a same-line comment.

All three GitHub Actions workflows have English annotations for each of their 463 nonblank original lines. Of these, 415 have same-line comments. The other 48 release lines have adjacent notes to keep quoted jq programs, Bash continuations, and the topology marker intact. Removing the new comments reproduces the previous workflow sources. The embedded PowerShell token check, Bash syntax check, and repository topology check passed. The checks were local and did not publish a release or deploy Pages.

### Catalog records and verification fixtures

This batch adds 11,816 English inline comments in 1,002 files. All 2,192 code lines of the main algorithm catalog now carry same-line comments, including lookup behavior and each positional metadata field. The recorded citations and scientific metadata are preserved. Other additions describe common optimizer call arguments, validation and lifecycle checkpoints, test expectations, benchmark input preparation, and required evidence in PowerShell validation scripts. That batch brought coverage to 36,847 of 127,050 lines.

### Exact-repair fixtures and search stages

This batch adds 15,233 English inline comments in 851 C# and PowerShell files. It documents the repeated exact-repair fixture methods, including assignment enumeration, objective and distance calculations, feasibility restrictions, and how ranking uses the repair mode. Nine exact-repair test files and nine benchmark files now have comments on every code line. The production comments cover differential-evolution generation boundaries, donor and trial handling, evaluation and adaptation accounting, and shared search contracts. PowerShell comments cover validation checks and artifact, catalog, and page inputs. That batch brought coverage to 52,080 of 127,050 lines. The Doxygen compatibility filter now accepts same-line comments on the closing braces around GuidedDescentResult while continuing to keep that private helper out of Doxygen input.

### Shared search state, hyper-heuristics, and audit tools

This batch adds 13,461 English same-line comments across 835 tracked C# and PowerShell files. It explains search-state transfers, evaluation and progress bookkeeping, optional-data branches, and fixture setup and assertions. All 24 matched hyper-heuristic test and benchmark fixtures and both C# audit tools now have same-line comments on every code line. The PowerShell pass documents continued commands, output paths, and iteration over validation data. No changes were made to the simulated annealing transition benchmark in the batch where an insertion failed Roslyn's equivalence check. The audit reports 65,541 of 127,050 lines with a same-line comment and 61,509 remaining.

### Search boundaries and fixture inputs

This batch adds 4,470 qualifying same-line English annotations in 658 C# and PowerShell files. It documents search and validation branches, state and result construction, fixture arguments, and script helper and cleanup boundaries. Some script continuation annotations fall outside the same-line metric. The audit reports 70,011 of 127,050 lines with an inline comment and 57,039 remaining.

### Call arguments, buffer updates, and artifact paths

This batch adds 9,185 qualifying English inline annotations across 683 files. It documents fixture expectations and actual results, search arguments and output parameters, indexed writes, loop boundaries, and script artifact paths. The audit reports 79,196 of 127,050 code lines with a same-line comment and 47,854 remaining. Tentative insertions were excluded in SimulatedAnnealingTransitionBenchmarks.cs, CachedEvaluationPipelineTests.cs, and ReactiveTabuSearchAdvancedTests.cs when the per-file Roslyn check rejected them.

### Expression inputs and guarded updates

This batch adds 13,480 qualifying same-line English annotations across 912 C# and PowerShell files. It documents fixture assertions, call inputs, range checks, conditional paths, coordinate arithmetic, and script reads and transformations. Per-insertion Roslyn comparisons allowed safe edits to proceed even in files where a proposed annotation affected the parse. The audit reports 92,676 of 127,050 code lines with a same-line comment and 34,374 remaining.

### Call continuations and script operations

This batch adds 9,739 qualifying same-line English annotations across 1,014 C# and PowerShell files. It covers call arguments, assignment and return paths, generic contracts, sequence transformations, and script output and validation operations. The audit reports 102,415 of 127,050 lines with an inline comment and 24,635 remaining. Proposed insertions that changed the Roslyn parse or PowerShell tokens were excluded.

### Type contracts, fixture intent, and script data

This batch adds 12,023 qualifying same-line English annotations across 866 C# and PowerShell files. It documents generic slots and interface contracts, search state declarations, benchmark setup, test assertions, script parameters, and generated artifact records. PowerShell here-string payloads remain literal because inserting comments inside them would change the generated text. The audit reports 114,438 of 127,050 code lines with a same-line comment and 12,612 remaining. Roslyn and PowerShell parser checks excluded proposed insertions that changed significant syntax.

### Residual expressions and script continuations

This batch adds 5,431 qualifying same-line English annotations in 650 C# and PowerShell files. It documents search guards and state transitions, argument and expression boundaries, and script transformations and validation checks. It also removes 2,454 duplicate PowerShell continuation annotations without changing non-comment tokens. The audit reports 119,869 of 127,050 code lines with same-line comments and 7,181 remaining. Inline insertions that changed the significant source tokens were excluded.

### Declaration boundaries and literal HTML templates

This batch adds 5,170 English same-line annotations in 938 C# and PowerShell files. It documents remaining declaration headers, nested calls, guard boundaries, and script inputs. Adjacent notes cover 538 literal HTML lines in 14 scripts while preserving the generated markup. Of 2,011 lines without a same-line comment, 538 have adjacent notes, leaving 1,473 lines without either form of annotation in this audit. The 71 C# lines without same-line comments include candidate insertions rejected by the Roslyn equivalence check.

The Doxygen compatibility filter now accepts a trailing comment on the private GuidedDescentResult declaration as well as on its closing braces. This retains the workaround for the containing Guided Local Search type without changing compiled optimizer code.

### Final line-annotation audit

All 127,050 measured C# and PowerShell code lines have an English annotation. The same-line audit counts 126,043 lines with inline comments. Adjacent notes cover the other 1,007 lines (11 C# and 996 PowerShell). This last batch adds 1,004 inline comments and 469 adjacent notes. The adjacent PowerShell notes identify the specific template or continuation line they describe. They preserve literal markup, shell continuation, and other syntax for which an inline edit is unsuitable. The audit matched each adjacent note to the corresponding code line. The three GitHub Actions workflows were reviewed separately, with annotations for all 463 nonblank original lines.

Line annotation and the CS1591 check measure coverage. Detailed API-contract review and verification of the full catalog's scientific claims remain separate quality tasks.

## Source equivalence

From the repository root, run `dotnet run --project tools/VerifySourceSyntax -- 6357e30010febf3eefc3f799f1b3d519c46d6c83`. This compares tracked library, test, and benchmark C# trees with Roslyn, ignoring comments and whitespace. It checks preprocessor directives and disabled source text separately. The check does not measure throughput, allocations, or scheduling, and does not compare caller-line metadata, PDBs, or generated version metadata. PowerShell and build configuration also fall outside this C# check.

## Validation

The Release solution build succeeded with zero errors and zero warnings. All 887 tests passed both at the baseline and after the documentation changes. The Roslyn check accounted for all 1,178 production, test, and benchmark C# paths and found zero differences after parsing the modified C# files. Dedicated performance benchmarks have not been run.

## Remaining work

This draft adds English documentation to 782 library C# files and selected test, benchmark, and PowerShell files. It records the Metropolis probability and its effective-temperature notation against the primary publications (Metropolis et al., DOI 10.1063/1.1699114, and Kirkpatrick et al., DOI 10.1126/science.220.4598.671). Every code line in the geometric and linear cooling schedules, the delegate initializer adapter, the cooling and initialization interfaces, the temperature calibration helper, and the cooling metadata descriptor has an English comment. The same line-by-line pass now covers the annealing state, cooling context and kind, statistical cooling marker and accumulator, and shared trajectory step result, quality, and counters. The two sets account for 398 source lines across 15 files. Detailed API contract review and the literature and implementation review for the catalog remain open.

### Public options, callbacks, and algorithm state

This batch adds XML contracts for 579 declarations across 151 library files, including options, constructors, callback signatures, state accessors, and enum values. It adds 85 inline comments, including complete coverage of the simple enum files selected for this pass. At the end of that batch, the strict library build reported 265 remaining CS1591 diagnostics and introduced none.
