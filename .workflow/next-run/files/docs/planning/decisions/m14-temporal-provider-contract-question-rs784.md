# M14 C01 — Temporal provider and contract Question (RS784)

RS783 delivered at `c0605d0b02c4a6a24abc251152fab4465ac0d5ac`, attempt 001, first-pass success, executor 0.1.82, four structural rehearsals, no mutation-boundary violations. Its readiness decision and the owner-approved RS632 independent-domain plan authorize only Question activation. The roadmap advances from 0.1.462 to 0.1.463. M13, M15 and the M16 registry gate remain held; Observation and Decision remain planned.

## Existing source inventory at the exact baseline

- `src/projects/dw.quantities/Duration.cs`: nonnegative exact rational elapsed seconds, default typed zero, explicit dimension/kind/provenance bridge. Provenance is a declaration, not authentication. `DimensionVector.TimeDimension`, `Quantity`, `ExactRational` and the nominal bridge remain the existing authority. No widening of physical Duration to signed differences, civil periods or timestamps.
- `src/projects/dw.tools.math.scientific/ExactKinematics.cs` uses positive elapsed Duration in its physical laws, and `M16KinematicsNominalGreenTests` and `M16KinematicsGreenTests` already protect the zero, sign, bridge and positive-law boundaries.
- `src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs` exposes dated discount and IRR using DateOnly and explicit FinancialDayCountConvention64. The retained BoundedFinancialMath64AliasTests cover Actual365Fixed and refusal of unspecified convention. The delegated implementation is M6W02C04Boundary64.cs. Keep this bounded financial contract; it is not a general civil/elapsed or calendar engine.
- `dw.quantities` and `dw.tools.math.scientific` projects and their net11.0 lock files are pinned. The first has no locked package dependencies and the second locks only its project reference to dw.quantities. The central package authority contains the test SDK/framework/adapter, not NodaTime. SDK policy is 11.0.100 with latestPatch and no prerelease. This is a bounded repository source inspection, not proof of absence of every temporal use or a runtime observation. The next executable inventory must search production/test references and lock files for DateTime, DateTimeOffset, DateOnly, TimeOnly, TimeSpan, TimeZoneInfo, TimeProvider and NodaTime as well as Duration and day-count uses.

## Alternatives and semantic boundaries

| Concept | Candidate BCL / exact substrate | Candidate Noda Time | Question to resolve |
| --- | --- | --- | --- |
| Instant | DateTimeOffset normalized to a chosen epoch; exact rational bridge as needed | Instant | Explicit time scale, range, granularity and equality of instants; do not identify local fields with an instant. |
| Signed elapsed difference | TimeSpan or a separate exact rational value; existing physical Duration only through checked nonnegative bridge | Duration | Preserve signed differences and reject precision/range loss unless explicitly specified. |
| Calendar period and local date/time | DateOnly, TimeOnly, explicit calendar arithmetic | Period, LocalDate, LocalTime, LocalDateTime | Month/day arithmetic and order, calendar identity, month-end rule; not a fixed number of seconds. |
| Offset date/time | DateTimeOffset | OffsetDateTime | Offset is not a time-zone identifier; distinguish same instant from same local representation. |
| Zone-resolved representation | TimeZoneInfo with explicit rules/identity | ZonedDateTime, DateTimeZone, explicit mapping | Reject ambiguity/gap by default unless a separately selected rule is explicit; record source, version and platform. |
| Clock | TimeProvider passed at boundary | IClock passed at boundary | Pure conversions must not read current time, system zone or locale implicitly. |

Candidate comparison only: BCL plus existing exact arithmetic, versus Noda Time 3.3.7 as an isolated alternative. The [exact NuGet version](https://www.nuget.org/packages/NodaTime/3.3.7) was inspected: version dated 2026-10-28, net8.0 and netstandard2.0 assets, net8.0 dependency group empty, netstandard2.0 declares System.Runtime.CompilerServices.Unsafe >= 6.1.2. These are published metadata, not a local restore result. The [3.3-series concepts](https://www.nodatime.org/3.3.x/userguide/concepts) and [type reference](https://nodatime.org/3.3.x/userguide/core-types) describe candidate semantics, not an exact assembly qualification. Noda Time's documented license is Apache-2.0; exact archive license, hash, signature/source identity, selected asset, audit, dependency graph, source version and actual TZDB version must be captured before candidate admission. Record the actual .NET SDK/runtime, assembly versions, OS and zone-rule source. No package is acquired, installed, referenced or admitted by RS784; do not substitute another version silently.

For BCL, document Gregorian date range 0001–9999, TimeSpan signed tick range, DateTimeOffset +/-14-hour offset bound, 100 ns ticks, and effective representable UTC limits as hypotheses to verify locally. For Noda Time, independently verify nanosecond granularity, Instant/Duration/LocalDate bounds and offset limits rather than treating documentation as observed behavior. The proposed common contract must distinguish exact representation, explicit rounding with disclosed loss, overflow/refusal, unsupported scale and unknown zone versions. Leap-second input (second 60) and unsupported time scales are refusal cases unless a later explicit contract admits them; Unix-like epoch seconds are not a claim of TAI/UTC leap-second fidelity.

## Finite independent observation criteria

Freeze literal input/expected rows before candidate execution. Use Gregorian arithmetic and integer/rational calculations independent of either candidate; compare each provider separately and keep the raw outcome, not provider agreement as an oracle.

| ID | Input / independent expected boundary |
| --- | --- |
| T01 | Gregorian 2000-02-29 valid; 1900-02-29 invalid; 2000-02-28 + 1 day = 2000-02-29. |
| T02 | 2024-01-31 + 1 calendar month under explicitly clamped policy = 2024-02-29; 2023 analogue = 2023-02-28. If another policy is investigated, label it separately; fixed elapsed-day arithmetic is not month arithmetic. |
| T03 | Epoch 1970-01-01T00:00:00Z = 0; 1969-12-31T23:59:59Z = -1 second; end minus start over reversed one-second interval = -1, not physical Duration. |
| T04 | 2024-01-01T00:00:00+02:00 and 2023-12-31T22:00:00Z are the same instant, distinct local/offset fields. |
| T05 | 1 tick = 1/10000000 s; 1 ns = 1/1000000000 s; exact tick conversion of 1 ns must refuse or report explicit rounding and loss, never silently equal zero. Round-trip exact 100 ns and signed -100 ns. |
| T06 | Synthetic zone: base UTC+01, forward to +02 at local 02:00 on 2024-03-31; 02:30 has zero candidates. Backward to +01 at local 03:00 on 2024-10-27; 02:30 has two instants 00:30Z and 01:30Z. Test rejection, explicit earlier/later where supported, and fixed offset conversion separately. |
| T07 | BCL boundary 0001-01-01 and 9999-12-31; one day beyond each refuses. Test offset +14:00 accepted at safe interior date, +14:01 outside BCL range, and UTC-bound overflow. Determine candidate-specific limits separately, with literals from versioned authorities before running. |
| T08 | 2016-12-31T23:59:60Z unsupported under proposed baseline; TAI and unnamed/unknown zone-rule versions are not silently reinterpreted. |
| T09 | Physical Duration(-1) refusal, default typed zero, exact bridge 1/3 s retained; signed temporal delta requires distinct representation. Existing physical and dated finance regressions retained. |

For named zones, pin a TZDB source and release identifier or an explicitly recorded OS rule version; otherwise report that evidence unavailable, not a cross-platform guarantee. A synthetic gap/fold is independent of installed zone data. Include failure classification (invalid input, overflow, ambiguous, skipped, precision loss, unsupported or unavailable authority), exact source and fixture hashes, commands and output. Record ranges/resolutions/offset bounds, provider dependencies/license, environment, deterministic operation and public type leakage risk; compare BCL/exact-only, provider adapter, or deferred admission. Source inventory, isolated BCL probe, and isolated exact-version candidate probe must be refined in subsequent controlled runs. Preserve existing locks and production projects; do not infer package availability, provider selection, broad time-zone support, release, or Discovery admission. Decision follows observed evidence only.

RS784 is documentary Question activation, not completion or executable observation. Local DWF structural checks preserve the source, tests, historical evidence and previous decisions and validate native/canonical plan parity and rendered projections.
