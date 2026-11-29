# Local Math delivery and consumption

## Current source and delivery boundary

The accepted bounded M0–M11 roadmap is reconciled at RS429. Math 2.0 development is in progress. The current source targets `net11.0` / C# 15 with SDK `11.0.100`; this source policy does not establish a new package publication. The RS365 private package observations below remain historical evidence. The historical local source-package roster below is **not** an inventory of the current private feed. For actual immutable private Statistics `20260.20261120.1001` and exact Quantities `20260.20261102.1001` identity, Windows and Linux/WSL locked .NET 11 consumption, use the [bounded sampling contract](bounded-integer-sampling.md) and [physical readback evidence](m9-statistics-physical-private-publication-readback.md). For the opt-in package-only Discovery export use the [M8 portable bundle guide](../discovery/qualification/m8-portable-discovery-bundle.md). No public NuGet release or full platform/ABI guarantee is claimed.

## Historical qualified snapshot — 2026-10-21

**Historical scope:** the Math source and its **bounded local** acceptance results at RS129/RS130, not a public registry release or promise of stable binary compatibility. See [repository README](../../README.md) for current product status. All commands here are local; no other GitHub repository is modified.

## Verified package roster (13 packable projects)

| PackageId | Source-declared preview version | Qualified local boundary |
|---|---|---|
| `dw.tools.math.foundation` | `0.1.0-preview.1` | Local net10 ZIP identity in RS127; no fresh independent foundation client |
| `dw.quantities` | `0.2.0-preview.1` | Exact quantities, rational arithmetic; source-free exact smoke |
| `dw.quantities.standard` | `0.2.0-preview.1` | Standard unit catalogue and conversions; source-free exact smoke |
| `dw.quantities.expression` | `0.2.0-preview.1` | Bounded unit/expression parser; source-free exact smoke |
| `dw.tools.math.ir` | `0.3.0-preview.1` | Typed exact IR; bounded domain/source checks |
| `dw.tools.math.composition` | `0.3.0-preview.1` | Exact composition and bounded replay; distribution consumer |
| `dw.tools.math.numerics` | `0.4.0-preview.4` | Finite vector/matrix contracts; independent M3 consumer |
| `dw.tools.math.statistics` | `0.4.0-preview.6` | Bounded statistics/distributions; independent M3 consumer |
| `dw.tools.math.symbolics` | `0.5.0-preview.10` | Explicit-domain finite symbolics; independent M4 consumer |
| `dw.tools.math.codecs` | `1.0.0-preview.8` | Text/JSON/Markdown/OMML bounded conversion; independent M5 consumer |
| `dw.tools.math.distribution` | `1.0.0-preview.4` | Seven-package exact/numerical/symbolic distribution; independent package-graph consumer |
| `dw.tools.math.analysis` | `1.1.0-preview.6` | Numerical analysis/differential boundaries; independent M6 consumer |
| `dw.tools.math.scientific` | `1.1.0-preview.14` | Finite scientific functions/dated finance; independent M6 consumer |

All 13 source projects declare `IsPackable=true` and are present in the `dw.tools.math.slnx` solution with 11 test projects. RS127 freshly packed and SHA/nuspec/net10-inspected this 13-package roster on **.NET 10.0.402 / win-x64**. Packages and their dependency edges are not public support guarantees.

## Verified evidence by run

| Evidence | What actually ran | First-pass truth |
|---|---|---|
| [RS124](../planning/evidence/RS124-post-m7-delivery-qualified.json) | Locked restore, Release solution build/tests, 3 representative local archives | NO; 1 pre-attempt refusal |
| [RS125](../planning/evidence/RS125-post-m7-nuget-consumers-qualified.json) | 2 independent source-free analysis/scientific clients, 16 numbered probes | YES |
| [RS126](../planning/evidence/RS126-post-m7-distribution-qualified.json) | 7 local dependency-closure archives, 1 independent client, 8 numbered probes and current API fingerprints | YES |
| [RS127](../planning/evidence/RS127-post-m7-complete-packaging-qualified.json) | 13 fresh local packages, 2 independent clients, 31 M3 probes and 1 unnumbered exact smoke | NO; 2 pre-attempt refusals |
| [RS128](../planning/evidence/RS128-post-m7-symbolic-codec-qualified.json) | 4 local packages, 2 independent M4/M5 clients, 40 numbered probes | YES |
| [RS129](../planning/evidence/RS129-post-m7-delivery-portfolio-qualified.json) | Source-pinned consolidation of these 5 historic receipts, **no new package/test run** | YES |

**Correct total:** 7 independent *consumer executions* over RS125–RS128; 16+8+31+40 = **95 numbered probes** plus one unnumbered exact-quantity smoke. The repository's 47 historical `tests/consumers/` directories are not 47 fresh consumer executions. The 13 archives are a unique roster, **not a sum of all packages repacked in different runs**.

## Current local developer workflow

For the current checkout, install stable SDK 11.0.100 as pinned by `global.json` (roll-forward disabled, prerelease disabled). `Directory.Build.props` targets `net11.0` and C# 15. The ordinary controlled development command is `dwf run next`; the following manual source commands are for deliberate inspection and broad qualification, not a mandatory full suite after every run:

```powershell
dotnet --version
dotnet restore dw.tools.math.slnx --locked-mode -p:NuGetAudit=true -p:NuGetAuditMode=all
dotnet build dw.tools.math.slnx -c Release --no-restore
dotnet test dw.tools.math.slnx -c Release --no-build --no-restore
dotnet run --file docs/planning/ValidatePlan.cs -- --check
```

For a new isolated package qualification, use the authorized DWF candidate recipe with exact archive identities, an isolated local feed and cache, locked restore and NuGet Audit enabled. Do not reconstruct or overwrite an immutable candidate, infer physical feed availability from a source version, or bypass a failed audit. See the [M10 migration evidence](../planning/versions/M10.md) and the independent [M11 private promotion disposition](m11-private-promotion-blocked-rs433.md).

The RS130 historical offline recipe used a source-built dependency closure and isolated local source/cache with `-p:NuGetAudit=false`; that is historical evidence only, not an instruction for current candidate promotion or qualification. Historical source example directories: `tests/consumers/exact-math-smoke` (quantities), `tests/consumers/m3-gate` (numerics/statistics), `tests/consumers/m4-gate` (symbolics), `tests/consumers/m5-w01-c04-t2` (codecs), `tests/consumers/m5-w02-c02-t2` (distribution), `tests/consumers/m6-w01-c03-t2` (analysis), and `tests/consumers/m6-w02-c04-t2` (scientific).

**Do not** install packages from an untrusted remote feed, assume a specific historical local archive persists in a fresh clone, or count a source-only consumer directory as an executed test. This guide does not imply the command to package one csproj also creates all dependent `.nupkg` archives.

## Historical release and agent gates at RS130

The statements below describe that checkpoint, not later M8/M9 qualifications. In particular, M8 now has a qualified generated skill and portable export; actual downstream authorization and public publication remain separate.

No public NuGet packages, stable source/binary ABI guarantee, inherited-rights/license grant, non-Windows RID certification, advanced M7 tensor/precision/interval/DAG/PlotModel/formal engine, or complete arbitrary Office document fidelity is established. `docs/discovery/` is a protocol and API **candidate**, not a generated Math skill or qualified broker runtime. The AURA, Decision and MCDM request files remain **unsent drafts**.

The owner-authorized order at that historical checkpoint was **documentation reconciliation → Math Discovery/AURA qualification → authorized cross-repository coordination**, with the distinct next scopes separately DWF prepared and tested. No source-free package consumption implies transmission rights.
