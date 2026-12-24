# M14 C02 — Compiled RED and first GREEN contract (RS798)

RS797 delivered at `d29fef7a2d1678110461ff934621ac3b4c1ab8eb`, attempt 001, first-pass success, executor 0.1.82. Its [durable receipt](../../../.aura/workflow/reports/RS797/attempt-001.json) records three passing tests covering six existing arithmetic witnesses, including the 2049-bit result accepted by the existing 4096-bit helper. The [four structural rehearsals](../../../.workflow/runs/RS797/preparation-proof.json) and receipt show no mutation-boundary violations. Roadmap 0.1.471; RED remains active, GREEN and VERIFY remain planned.

## Actual compiled baseline, not a prototype

The [new probe](../../engineering/ObserveM14TemporalCompilerRed.cs) adapts the retained mechanics compiler probe without changing it. It rebuilds the exact existing scientific/quantities graph using committed locks and audit, copies and hashes both real assemblies, then compiles isolated consumers against binary references, without linked sources or fake temporal declarations. SDK selection follows global.json 11.0.100/latestPatch (11.0.1xx), not the obsolete exact installed patch assumption. Source and consumer locks and source hashes must remain unchanged.

Positive runtime witnesses: signed exact rational arithmetic, positive/fractional physical Duration and typed zero, refusal of negative physical Duration, retained kinematics. Three actual compiler refusals: implicit rational-to-physical-duration and physical-duration-to-rational (CS0029), and addition of two physical Duration values (CS0019). One scoped missing namespace/API probe expects CS0234 for Dw.Tools.Math.Temporal.TemporalInstant, together with absence of the proposed project directories/solution registration. This is a missing namespace control, not separate proof that every future type or negative case is absent across all assemblies. Validate exactly the expected diagnostic and source location; a build/restore/infrastructure failure is not RED evidence. Retain the report under ignored build/artifacts and emit its SHA-256 and concise witnesses in the durable validation output.

## First GREEN API proposal: exact elapsed and instant only

Selected names/signatures below bind the first implementation slice, not current public APIs. Namespace Dw.Tools.Math.Temporal, no external package or NodaTime. Reuse ExactRational and ExactRationalBudget from dw.quantities. Use explicit 2048-bit normalized numerator/denominator admission and 4096-bit intermediate arithmetic policy per RS797; validate constructed inputs and every returned normalized value, use bounded comparison on admitted values, retain existing conservative preflight. No new arithmetic engine.

| Type | Proposed public members |
| --- | --- |
| readonly record struct SignedElapsedDuration | SignedElapsedDuration(ExactRational seconds); ExactRational Seconds { get; }; SignedElapsedDuration Add(SignedElapsedDuration other); SignedElapsedDuration Subtract(SignedElapsedDuration other); int CompareTo(SignedElapsedDuration other). Default is canonical zero; negatives allowed. |
| sealed record TemporalInstant | const string UniformUnixSecondsScaleId = "uniform-unix-seconds-v1"; TemporalInstant(string scaleId, ExactRational epochSeconds); string ScaleId { get; }; ExactRational EpochSeconds { get; }; TemporalInstant Add(SignedElapsedDuration duration); SignedElapsedDuration DifferenceFrom(TemporalInstant other); int CompareTo(TemporalInstant other). Difference is this minus other; equality is structural scale and exact seconds. Null, unsupported scale and incompatible operations refuse. No default valid reference instance or implicit clock. |

No implicit conversion to/from Duration, Quantity, rational, CLR time or provider values. Do not expose a physical bridge in the first slice: it remains a separately explicit boundary, negative physical conversion is already refused by the retained constructor, and the original physical contract remains unchanged. No general operator overloads beyond compiler-generated value equality. Reject null/unknown scale or invalid argument distinctly from ArithmeticException budget refusal. Constructors and properties are immutable; no set/init exposure. Exact instant arithmetic does not impose civil-date range or tick granularity. Compare only same supported scale; unsupported scales cannot be constructed, so a mixed-scale operation must not be manufactured as a fake successful input. Existing DateOnly/financial and typed physical APIs remain immutable.

Planned first GREEN unit cases: literal D01–D06, I01–I05, L05a–c/L06a–b, B01–B06 preserved as substrate reference (not double-counted as temporal product evidence); exact default, equality/comparison, argument/refusal paths, boundary numerator/denominator, zero/cancellation cannot bypass admission, and retained historical physical negative/default regression. Compiler negatives after real implementation: implicit rational/physical/dynamic cross-kind conversion, passing signed elapsed to physical kinematics, using instant as duration or vice versa, mutation of properties and absence of implicit arithmetic operators. Qualify against actual compiled new and retained assemblies, not the current missing namespace error. Use independent literal expectations from RS796/RS797; do not generate expected outcomes using the implementation.

## Exact proposed first GREEN mutation and validation boundary

- `dw.tools.math.slnx`
- `src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj`
- `src/projects/dw.tools.math.temporal/packages.lock.json`
- `src/projects/dw.tools.math.temporal/TemporalExactPolicy.cs`
- `src/projects/dw.tools.math.temporal/SignedElapsedDuration.cs`
- `src/projects/dw.tools.math.temporal/TemporalInstant.cs`
- `tests/projects/dw.tools.math.temporal.tests/dw.tools.math.temporal.tests.csproj`
- `tests/projects/dw.tools.math.temporal.tests/packages.lock.json`
- `tests/projects/dw.tools.math.temporal.tests/M14ExactElapsedInstantTests.cs`

New SDK projects net11/C#15 under existing Directory.Build.props; production references only existing dw.quantities, test project references only the new temporal project plus central MSTest/Test SDK packages. Register both in existing .slnx; keep all existing references/locks and central versions unchanged. New lock files must be generated locally from the exact authored project graph (not invented); initial restore for new projects only, then locked replay with audit enabled, all dependencies, warnings as errors. Freeze generated locks in the same controlled local result and verify existing locks unchanged. The new project is justified by RS797 ownership review; no provider dependency. Do not stage a production project in this RED.

Proposed focused GREEN validation (after project creation): `dotnet test tests/projects/dw.tools.math.temporal.tests/dw.tools.math.temporal.tests.csproj --configuration Release --filter FullyQualifiedName~M14ExactElapsedInstantTests --logger "console;verbosity=detailed" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all`. Also retain the existing physical Duration and rational witness focused tests, with exact compile-negative observation separately. Actual commands and generated lock custody must be bound in GREEN preparation, not run remotely.

Civil/offset, calendar/age/week and interval-set implementation remain subsequent slices within C02; every RS796/RS797 row remains in the acceptance ledger, including the explicit physical bridge boundary. C03 representations, C04 zones, NodaTime admission, Discovery/package qualification, publication and other milestone gates remain held. After durable RS798 evidence, close bounded RED and ready GREEN only, then implement the first slice in a separate run.
