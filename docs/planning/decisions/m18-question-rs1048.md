# RS1048 — M18-W01-C01 Question

## Authority and current boundary

RS1047 succeeded at `0468d48b7c4d01e357b1ee2717628e330a729be5`. It suspended M17/M17-W02 at the unmet M14-W02-C04 and M13-W02-C05 prerequisites, and made M18-W01-C01 available. This question is limited to the existing M18-W01-C01 scope. It does not reopen M17, M13, M14, M15 or M16, and it does not release any HOLD.

The accepted backlog remains the authority: `docs/planning/backlog.json`, plan version 0.1.714. The native execution hierarchy remains `.aura/workflow/plan/project.json`.

## Decision question

Which bounded numerical representation and provider capabilities, if any, are justified for a future Math-owned precision refinement while preserving exactness, explicit approximation semantics, reproducibility, and a provider-neutral public surface?

The question must distinguish:
- exact integer/rational arithmetic and its explicit resource limits;
- finite-scale decimal arithmetic and representability/overflow;
- binary64 and complex approximations, including what they do not certify;
- interval/enclosure claims, which require demonstrated directed-rounding or equivalent proof rather than an interval-shaped API alone;
- generic-math constraints and the actual APIs available from the repository's pinned .NET 11 SDK.

## Alternatives to compare

1. Retain the current exact and binary64 contracts only; defer new provider work.
2. Use BCL primitives (`BigInteger`, `decimal`, `double`, `Complex`, generic math) behind narrowly scoped, explicitly documented contracts where their semantics and limits are sufficient.
3. Consider a third-party precision, interval, tensor or linear-algebra provider only if rights/licensing, version/ABI, supported target frameworks, maintenance, reproducibility, resource bounds and independent verification can all be established.

No alternative is selected by this Question. Availability, suitability, rights and performance are unverified until the separate Observation phase produces evidence.

## Reusable foundations and bounded scope

Reuse the existing exact-rational, exact-decimal, binary64 conversion, interval-shaped value, statistics confidence-interval and IR matrix sources already pinned in `m18-precision-refinement-rs1046.md`. Reuse existing generic-math and numeric kernels; do not duplicate them or introduce parallel abstractions before source inspection.

The later Observation, if separately activated, is bounded to at most 32 independent cases, operands no larger than 256 bits, BCL-first investigation, no package installation, no production implementation, no publication and no external repository writes.

## Independent decision criteria

The Observation phase must include at least these literal cases:
- `1/3`: not exactly representable at a fixed finite decimal scale;
- `1/8`: exactly representable at a suitable finite decimal scale;
- decimal maximum plus one: explicit overflow/refusal;
- `(3+4i)(3-4i)=25`: independent complex arithmetic oracle;
- binary64 `0.1+0.2`: distinguish observed approximation from exact `3/10`;
- any interval/enclosure proposal: prove containment and rounding direction independently, or explicitly defer it.

A provider cannot be recommended on API presence alone. The evidence must record exact SDK/runtime version, target framework, package/version/ABI where applicable, license and rights evidence, reproducible commands, measured bounded costs, failure behavior and independent oracle results.

## Exit condition for Question

Question is complete when this scope, the alternatives, reusable foundations, limits and independent criteria are recorded. The next admissible work is only a separately prepared Observation readiness review. No Observation, Decision, provider admission, implementation, registry admission or publication is authorized by this document.

## Preserved deferrals

Retain the M7 precision/interval and tensor-provider deferrals and their owner-gated review triggers. Preserve every existing HOLD, including M13 Discovery, M14 temporal dependency, M15 wire promotion, M16 typed scientific laws, and the suspended M17 frontier.
