# M14 C03 — Bounded representation RED closure and exact GREEN readiness (RS821)

RS820 delivered at `83229c2824e4b06d0fa00da9da8075cc10eba886`, attempt 001, first-pass success, executor 0.1.82. All nine delivered RED runs, RS812–RS820, are reconciled. RS812 was corrected after an allocated attempt failure; RS816 was corrected after a preparation failure without attempt allocation. The other seven runs succeeded first pass. Their successful receipts have no mutation-boundary violations and record compiled payloads and four structural rehearsals each.

| Run | Delivered RED evidence | Frozen scope |
| --- | --- | --- |
| [RS812](../../../.aura/workflow/reports/RS812/attempt-002.json) | Pinned source inventory; 76 frozen proposed rows, nine families, zero product-oracle executions | [Contract authority](m14-temporal-representation-red-observation-rs812.md) |
| [RS813](../../../.aura/workflow/reports/RS813/attempt-001.json) | 9 retained positive controls and four actual compiler refusals | [Contract authority](m14-uniform-unix-exact-contract-refinement-rs813.md) |
| [RS814](../../../.aura/workflow/reports/RS814/attempt-001.json) | 11 retained positive controls and four actual compiler refusals | [Contract authority](m14-temporal-rounding-loss-contract-refinement-rs814.md) |
| [RS815](../../../.aura/workflow/reports/RS815/attempt-001.json) | 11 retained positive controls and four actual compiler refusals | [Contract authority](m14-clr-ticks-exact-contract-refinement-rs815.md) |
| [RS816](../../../.aura/workflow/reports/RS816/attempt-001.json) | 11 retained positive controls and four actual compiler refusals | [Contract authority](m14-uniform-timestamp-text-contract-refinement-rs816.md) |
| [RS817](../../../.aura/workflow/reports/RS817/attempt-001.json) | 12 retained positive controls and four actual compiler refusals | [Contract authority](m14-civil-serial-exact-contract-refinement-rs817.md) |
| [RS818](../../../.aura/workflow/reports/RS818/attempt-001.json) | 11 retained positive controls and four actual compiler refusals | [Contract authority](m14-julian-day-exact-contract-refinement-rs818.md) |
| [RS819](../../../.aura/workflow/reports/RS819/attempt-001.json) | 11 retained positive controls and four actual compiler refusals | [Contract authority](m14-ntp-fields-exact-contract-refinement-rs819.md) |
| [RS820](../../../.aura/workflow/reports/RS820/attempt-001.json) | 11 retained positive controls and four actual compiler refusals | [Contract authority](m14-temporal-scale-refusal-contract-rs820.md) |

The eight binary observations total 87 positive controls and 32 isolated negative compiler cases against real rebuilt assemblies. These are counts of observed cases, not unique product tests. Missing types do not prove future method-level safety; retained arithmetic and BCL observations do not implement a product representation adapter. The frozen corpus remains unmodified and its 76 rows remain proposed contract oracles, not executed product-oracle results.

## Complete frozen-row disposition

| IDs | Count | GREEN/VERIFY obligation |
| --- | ---: | --- |
| U01–U08, U10–U13 | 12 | Exact Unix count import/export, rational coordinate, nonintegral and Int64 overflow refusal. |
| U09 | 1 | Actual compiler refusal of a missing or untyped unit; invalid/default enum runtime refusal. |
| Q01–Q07 | 7 | Explicit rounding count, represented coordinate, signed error and provenance. |
| Q08 | 1 | Actual compiler refusal of missing unit or rounding policy. |
| K01–K08 | 8 | Civil and elapsed tick contracts, range/resolution refusal and distinct signed elapsed kind. |
| K09 | 1 | Mandatory authority at civil tick import, no implicit or untyped instant conversion. |
| S01–S11 | 11 | Strict uniform text parse/format, exact resolution and range; all invalid syntax and authority cases including negative zero and leap syntax refuse. |
| O01–O04 | 4 | Exact OLE origin, negative fraction and duplicate civil label. |
| O05 | 1 | Explicit named canonical inverse, origin-day duplicate canonicalizes nonnegative. |
| O06 | 1 | Actual compiler refusal of civil label as implicit instant. |
| E01–E08 | 8 | Exact Excel date-system and fractional civil contracts including phantom-day refusal. |
| E09–E10 | 2 | Actual omitted-system and implicit civil-to-instant compiler refusals. |
| J01–J05 | 5 | Exact uniform JD/MJD epoch and half-day coordinates and inverse. |
| J06 | 1 | Actual missing-scale refusal; explicit facade fixes day and origin. |
| N01–N04, N07 | 5 | Explicit era and exact binary fraction including nonintegral refusal. |
| N05–N06 | 2 | Actual omitted-era and oversized-field compiler refusals; wider decoder is not selected. |
| X01–X03 | 3 | Retained and adapter-level unsupported GPS/TAI/leap-aware UTC scale refusals; actual adapters deferred. |
| X04 | 1 | Retained fixed-offset/zone separation; actual zone resolution handoff to C04, not C03 provider admission. |
| X05 | 1 | Explicit era, offset and scale authority; pure repeatable adapter behavior without ambient inference. |
| X06 | 1 | Actual rounded Unix result must preserve exact source, target resolution, policy, represented coordinate and signed error; do not invent source measurement resolution. |
| Total | 76 | No frozen row is removed, rewritten or silently declared passed. |

The S06 refusal is the chosen restricted negative-zero profile, not a general RFC 3339 assertion. K09 names the explicit uniform zero-offset civil mapping, not a DateTimeKind inference. O05 has an explicit canonical method, not reverse serial identity for ambiguous input. N05/N06 do not admit an unqualified raw packet or unchecked narrowing. X04 is a deferred zone capability with an actual retained separation contract. X06 follows RS814's source-coordinate semantics rather than asserting unavailable measurement metadata. GPS, TAI and leap-aware UTC remain refused until independently qualified authority is admitted; X01–X03 are still actual refusal acceptance obligations, not deleted scope.

## Bounded GREEN implementation sequence

Use the existing temporal project and its existing MSTest project. No new project, provider, package, dependency, lock change or Discovery admission is selected. All source and test paths below are planned, except the existing numeric and core files identified for reuse. Separate local runs implement and qualify one coherent slice at a time; the single GREEN leaf stays in progress until all slices and retained gates are satisfied.

Source prefix: `src/projects/dw.tools.math.temporal/`. Test prefix: `tests/projects/dw.tools.math.temporal.tests/`.

| Order | Exact source mutation candidates | Planned focused test file/class | Contract |
| ---: | --- | --- | --- |
| 1 | UnixTimeUnit.cs; UniformUnixTimeConversions.cs | M14ExactUnixTimeConversionTests.cs | RS813, U01–U13, exact only. |
| 2 | Existing dw.quantities/ExactRationalBudget.cs and ExactDecimalFormatter.cs; extend UniformUnixTimeConversions.cs; add UnixTimeRoundedResult.cs | M14UnixTimeRoundingTests.cs; dw.quantities.tests/M14ExactRoundingBudgetTests.cs | RS814, Q01–Q08 and X06; generic shared rounding decision, preserved historical formatter/reporting behavior. |
| 3 | ClrTickConversions.cs | M14ExactClrTickConversionTests.cs | RS815, K01–K09. |
| 4 | UniformTimestampText.cs | M14ExactUniformTimestampTextTests.cs | RS816, S01–S11; strict 9-digit canonical exact text. |
| 5 | CivilSerialConversions.cs; ExcelDateSystem.cs | M14ExactCivilSerialConversionTests.cs | RS817, O01–O06 and E01–E10. |
| 6 | JulianDayConversions.cs | M14ExactJulianDayConversionTests.cs | RS818, J01–J06. |
| 7 | UniformNtpFields.cs; NtpFieldConversions.cs | M14ExactNtpFieldConversionTests.cs | RS819, N01–N07. |
| 8 | No new scale adapter or redundant registry; consolidate actual refusal and provenance acceptance | M14RepresentationBoundaryTests.cs | RS820, X01–X06, cross-family explicit authority. |

For slice 2 the fully qualified numeric paths are `src/projects/dw.quantities/ExactRationalBudget.cs`, `src/projects/dw.quantities/ExactDecimalFormatter.cs`, and `tests/projects/dw.quantities.tests/M14ExactRoundingBudgetTests.cs`. Prefer one shared internal rounding decision in the existing formatter file; add a separate helper file only if concrete source review establishes a need and declares that path. No temporal dependency on scientific. All earlier exact signatures and refusal, range and budget refinements remain normative candidate contracts; review additional slice-specific witnesses in each cited decision.

### Focused local acceptance recipe

For each planned temporal test class above use the existing runner and the exact filtered class name, replacing CLASS with that class; this is a future command template, not an already qualified test:

`dotnet test tests/projects/dw.tools.math.temporal.tests/dw.tools.math.temporal.tests.csproj --configuration Release --filter FullyQualifiedName~CLASS --logger "console;verbosity=detailed" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror`

First GREEN: CLASS is M14ExactUnixTimeConversionTests. Reuse ExactRationalBudget.TryScaleToInt64 and the existing result statuses. No rounding changes in the first slice. Run the existing M11ExactInt64ScalingTests and M11ExactInt64ScalingVerificationTests profile in dw.quantities.tests with the same locked/audited flags after the exact delta. In slice 2 use the numeric test project with M14ExactRoundingBudgetTests, M1W01C02Tests and retained exact scaling classes; use the scientific test project with M16ReportingAndErrorsGreenTests and M16IndependentMetrologyTests to check existing reporting. Run delta first, then affected retained profiles. No full solution run by default.

Adapt the established actual-binary compiler consumer pattern from VerifyM14CompleteTemporalCompilerContracts.cs to a planned `docs/engineering/VerifyM14RepresentationCompilerContracts.cs` (incremental cases as types become real; `dotnet run --file docs/engineering/VerifyM14RepresentationCompilerContracts.cs -- --check`). Test positive typed consumers and exact isolated refusal diagnostics for missing arguments, wrong kinds and field widths, not missing-type assertions after implementation. Preserve locked restore, audit, binary identity, source/lock hashes and local ignored artifact report. Existing RED missing-type probes remain immutable historical evidence; do not execute those stale missing-type expectations as future GREEN acceptance.

VERIFY independently replays all 76 original rows with explicit runtime, compiler, retained-substrate or deferred-zone/refusal accounting, plus additional boundary tests from each RED contract. It must preserve existing C02, numeric and reporting regressions, assess actual compiled public API shapes and classify the new public API under the existing Discovery gates. Do not equate public API existence with AgentCallable or BrokerReady; no publication or provider admission follows this closure.

## Lifecycle

Roadmap 0.1.488: close only M14-W01-C03-T1-R and ready M14-W01-C03-T1-G. The phase and task remain in progress. VERIFY, C04, W02 and the M13/M15/M16 dependency gates stay unchanged. All new representation implementation and actual product-oracle acceptance remain pending. No production, test, registry, provider, lock or publication mutation in this closure.
