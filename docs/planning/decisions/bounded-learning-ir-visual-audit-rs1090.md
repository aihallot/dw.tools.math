# RS1090 — Bounded learning IR and visual evidence audit

Baseline 3f36414b6cb0321a150e31250b6f2b9b52926e23. RS1089 first symbolic audit slice; no M19 admission.

## Reuse evidence

IrModel.cs (9c32a913337056d3d9b47542f459d93ff9294352) distinguishes exact rational and finite binary64 scalars, free/bound symbol identities, quantity units/dimensions, typed operations and restricted expressions. Relations are limited to symbol versus exact scalar equality, inequality and greater-or-equal; not arbitrary quantified propositions. IrCanonicalJsonCodec.cs (68bcc1c1f9134bc74235281c1a58ee6b4f9fc0c0) uses math-ir/1 and 262144 characters. IrGraphLimits.cs (45bb0f1c57c8d244f908717a982c8781ffa91852) caps nodes at 1024, depth 32, matrix elements 4096. IrCanonicalHashes.cs (8bbab3059acfad2ee6863a6fd98703798bac688d) separates semantic structural and presentation hashes; structural identity is not mathematical equivalence.

Existing test source M2W01C03Tests.cs (277b49dc24de63d826ff2d970fa2fce7775cb8a1) covers exact rational roundtrip, negative zero, units, symbol identity and rational exclusion. M4W01C02T1Tests.cs (883ad3f86ba5acc490492af4a0e7e19602570cf2) covers excluded poles and exact point witnesses including fractional poles. These are inspected historical tests, not newly executed results.

## Renderer-neutral boundary

docs/distribution/m7-plotmodel-deferral.md (3d26b61b01e0e09018ef71eb5f74c44bc95d7e56) explicitly defers public PlotModel, adaptive sampling and renderer. Retain the research oracle of at most eight points and two segments for reciprocal sampling, including a break across a known singularity even when zero is omitted. No public plot API established by this audit.

Candidate portable representation: expression and step references to existing IR; separate axes with quantity/unit, finite points, segment boundaries, excluded domain points, provenance, exact/approximate status and accessible textual/table fallback. For (x^2-4)/(x-2), show a hole at (2,4), not a filled point; the graph is a witness, not proof. For 1/x, never connect negative and positive segments across zero. Rendering, interaction and accessibility presentation belong to clients. Retain all three M7 review triggers.

## Smallest route

Prefer a no-change consumer adapter using existing IR, closed rule identifiers and restricted results; explicitly mark unrepresented intermediate steps as externally derived or unverified. Only propose a new step envelope if a named consumer requires portable step replay, direction and assumption provenance beyond existing APIs. Candidate aggregate budgets must separately bound steps, total IR nodes, serialized bytes and verification work; existing per-expression limits do not bound an entire proof. Independent acceptance: exact positive and negative witnesses, domain-loss refusal, stable identity under display rename, roundtrip, discontinuity and accessible fallback, and refusal of unsupported proof claims. No universal transformation ranking.

M19-W01-C03, M19-W02-C01 and C02 remain planned. No code, tests, package, dependency, provider, plan or HOLD/DEFER changes. Audio observation remains deferred pending coordination evidence. This documentary audit can support a bounded owner disposition, not implementation admission.
