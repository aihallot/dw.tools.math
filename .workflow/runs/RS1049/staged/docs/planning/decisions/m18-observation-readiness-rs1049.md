# RS1049 — M18-W01-C01 Observation readiness

## Authority and boundary

RS1048 succeeded at `f952f1ec847d1bc73be405d01e20d5251d036293`, attempt 1 after one pre-attempt correction; Question is done. This run makes only Observation ready. It does not execute the new witness, establish numerical or provider qualification, or decide any alternative. M18 remains the only active hierarchy. M13–M17 remain blocked as before.

Reuse the source pins recorded in `docs/planning/decisions/m18-precision-refinement-rs1046.md`: ExactRational, ExactDecimalFormatter, ExactRationalBudget, RationalBinary64Conversion, TemperatureInterval, IrMatrix, ConfidenceIntervalStatistics64, SymbolicRationalCancellationBridge and InstantInterval. In particular, the exact formatter rounds explicitly; a temperature interval denotes a physical difference, not a certified numeric enclosure. The existing binary64 conversion has its own 4096-bit admission bound; this research uses a stricter 256-bit operand limit and does not change it. The M7 witness cannot be replayed as a current readiness gate because it pins its historical backlog version. Its single-tenth enclosure evidence is not an interval engine.

## Frozen independent witness

`docs/planning/ObserveM18BoundedPrecision.cs` is a new bounded, BCL-only witness rather than a production implementation or replacement for the existing M7 oracle. It uses no project/package references, executes exactly six cases, no loops with input-dependent iteration, and no input other than the exact mode flag. All operands fit within 256 bits. Expected independent results:

| Case | Oracle |
|---|---|
| BigInteger generic addition | 2^255 + 1 stays within 256 bits; difference exactly 1 |
| decimal 1/3 | 10^28 modulo 3 = 1; literal rounded decimal has 28 threes, not exact 1/3 |
| decimal 1/8 | exactly 0.125; doubling gives 0.25 |
| decimal maximum plus one | OverflowException; no partial result |
| binary64 0.1 + 0.2 | bits 0x3fd3333333333334; exact represented rational 1351079888211149 / 4503599627370496 differs from 3/10 |
| Complex conjugate product | exactly 25 + 0i for the literal operands; sum 6 + 0i |

The generic addition constraint is IAdditionOperators<T,T,T>, not a claim that Complex implements an ordered real-number contract. No interval arithmetic is proposed; certified enclosures, arbitrary precision providers, tensor providers and error bounds remain deferred.

## Subsequent local execution contract

Run from the repository root with its retained global.json (11.0.100, latestPatch):

- `dotnet --version` — record the exact SDK observed.
- `dotnet run --file docs/planning/ObserveM18BoundedPrecision.cs -- --observe` — execute only in a separately authorized Observation run.

Require successful process exit, the six unique PASS markers, exact runtime/TFM/architecture, and bounded cost marker. Record the single-run elapsed ticks and Stopwatch frequency as observation, not a benchmark, theorem or portable limit. Retain the prior source and regression gates. Bound the future witness process to 120 seconds. No new package, provider, public API, registry admission or rights transfer is authorized. BCL usage follows the existing repository toolchain; no third-party license or ABI is qualified. Any provider proposal must satisfy the M7 rights, provenance, source-free consumer and owner review triggers separately.

## Completion condition

Readiness requires the source witness and this contract to be tracked, the source pins and historical evidence retained, and the canonical/native plan to agree that Observation alone is ready. Observation and Decision are not completed. No HOLD release, provider admission, package publication, runtime admission or source mutation is allowed.
