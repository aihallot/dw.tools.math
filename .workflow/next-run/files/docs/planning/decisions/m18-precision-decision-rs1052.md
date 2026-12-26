# RS1052 — M18-W01-C01 bounded precision decision

## Authority

RS1051 succeeded on its first invocation at `77f80b3c6a2f4cf403d70d12991121ea7eccb40d`, with zero boundary violations, 663/663 retained tests, semantic-reference and source-delta gates successful. Its report `.aura/workflow/reports/RS1051/attempt-001.json` and proof `.workflow/runs/RS1051/preparation-proof.json` establish Decision readiness. The six cases, exact runtime and bounded cost from RS1050 are retained in `docs/planning/decisions/m18-decision-readiness-rs1051.md`. No timing replay is required to decide this scope.

## Alternatives and disposition

| RS1048 alternative | Evidence | Disposition |
|---|---|---|
| 1 — Retain existing exact and binary64 contracts | Existing source pins and six bounded BCL observations support reuse without a new dependency; retained regression gates pass | SELECT for the current scope |
| 2 — New narrowly scoped BCL-backed contracts | BigInteger, decimal, double, Complex and generic addition are observed only in six literal cases; no distinct consumer gap or new API qualification established | Candidate for separately scoped refinement only; not admitted here |
| 3 — Third-party precision, interval, tensor or linear-algebra provider | No qualified identity, rights, version/ABI, TFM/RID, costs, independent operation acceptance or source-free consumer | DEFER; no provider admission |

This selects alternative 1 as the bounded research outcome. It does not declare that all future advanced numerics problems can be solved by the existing surface.

## Reuse and limits

- Retain ExactRational, ExactRationalBudget, ExactDecimalFormatter, ExactRationalWireCodec and SymbolicRationalCancellationBridge within their existing contracts. BigInteger generic addition at 256 bits is an observation, not an enlarged public budget or a new exact-transcendental capability.
- Fixed decimal: 1/3 nonrepresentable exactly, 1/8 exact, overflow refusal. Do not equate formatting/rounding with representability or arbitrary precision.
- Retain RationalBinary64Conversion and existing analysis/scientific numerical kernels with their own admitted bounds. The binary64 sum differs from exact 3/10; the literal complex conjugate product is 25 + 0i, not a proof of generally exact complex arithmetic.
- Retain IrMatrix and existing arrays; no sparse/tensor/accelerated kernel is inferred. TemperatureInterval, InstantInterval and statistical confidence intervals are not certified numerical enclosure engines.
- Runtime .NET 11.0.1, SDK 11.0.101, x64, six observed cases and 95,341 / 10,000,000 seconds are limited evidence, not a benchmark, portability guarantee or error certification.

## Preserved review gates

The M7 precision/interval deferral remains in force: require a named consuming need with finite domain and failure contract; exact provenance, licensing/rights/notices, TFM/RID, offline reproducibility, rollback, maintenance and resource budget; independent per-operation inclusion/rounding and refusal oracles plus isolated source-free consumer. Require separate owner acceptance before admission. Tensor deferral likewise requires named shape/operation need, bounded shape/storage/alias/resource policies, reproducible provider and independent consumer qualification, and owner acceptance. None is discharged by RS1050. No external provider, public precision API, package publication, automatic cutover, certified error or runtime/Discovery admission is authorized.

## Executable successor refinement

Decision alone may complete in RS1052; C01 task and phase remain in-progress pending a separate exit review of Question, Observation, Decision and their durable evidence. C02 remains planned/not-ready. Before any C02 RED readiness, inspect existing numeric interval-shaped and exact-to-binary64 primitives against the retained M7 gates. Establish whether a distinct bounded need and a BCL-only candidate can be justified without provider admission or owner-gated promotion. If justified, separately freeze literal exact endpoint/inclusion and zero-crossing, nonfinite, cancellation and resource-refusal oracles, explicit rounding direction, precise source/test paths and executable C# validation command. If the gap or gates are unmet, record the deferral rather than silently admit implementation. No successor code or state transition is authorized here.

M13–M17 HOLDs and all other independent gates remain unchanged.
