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

Run `dotnet build src/MetaheuristicsPlatform/MetaheuristicsPlatform.csproj -c Release -t:Rebuild -p:VerifyApiDocumentation=true` to enforce CS1591 for the library. The baseline emits 3,807 CS1591 errors and this change reduces the count to 3,778. This check is stricter than a text search because the compiler determines which declarations are externally visible. It checks the presence of XML comments. Review must still confirm parameter coverage, return contracts, exceptions, and the accuracy of the documentation.

Doxygen retains `EXTRACT_ALL = YES` during the migration so existing generated declarations remain discoverable. With this mode, Doxygen suppresses undocumented-member warnings. Use the compiler for coverage and Doxygen's existing diagnostic gate for generation. Enable the compiler check by default once the backlog is clear.

## Source equivalence

From the repository root, run `dotnet run --project tools/VerifySourceSyntax -- 6357e30010febf3eefc3f799f1b3d519c46d6c83`. This compares tracked library, test, and benchmark C# trees with Roslyn, ignoring comments and whitespace. It checks preprocessor directives and disabled source text separately. The check does not measure throughput, allocations, or scheduling, and does not compare caller-line metadata, PDBs, or generated version metadata. PowerShell and build configuration also fall outside this C# check.

## Validation

The Release solution build succeeded with zero warnings and zero errors. All 887 tests passed both at the baseline and after the documentation changes. The Roslyn check accounted for all 1,178 production, test, and benchmark C# paths and found zero differences after parsing the modified C# files. Dedicated performance benchmarks have not been run.

## Remaining work

This draft adds English documentation to eleven library C# files and one test file. It records the Metropolis probability and its effective-temperature notation against the primary publications (Metropolis et al., DOI 10.1063/1.1699114, and Kirkpatrick et al., DOI 10.1126/science.220.4598.671). Every code line in the geometric and linear cooling schedules and the delegate initializer adapter now has an English comment. That accounts for 95 source lines across three files. Repository-wide line coverage, API coverage, test and script intent, and the literature and implementation review for the catalog remain open.
