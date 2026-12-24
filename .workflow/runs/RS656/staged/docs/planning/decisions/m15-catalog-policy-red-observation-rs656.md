# M15 C02 — Activate RED and observe existing catalogue conversion policy (RS656)

RS655 delivered at `24a492c4b20ee45d29dc34df5fb0b97b46a475de`, attempt 001 after one pre-attempt authoring correction, no allocated-attempt failure, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS655/attempt-001.json) and its four preparation validations confirm C05/T2/VERIFY blocked and C02/T1/RED ready, with no mutation boundary violation. Activate only those three ready C02 nodes; no completion claim.

## Independent finite observations

Reuse the unchanged exact/dynamic kernel, inherited and strict catalogues, tagged temperature and pure converter. The [RS635 observed roster](m15-catalog-observation-rs635.md), [RS636 selected reference facts](m15-si-ucum-reference-comparison-rs636.md), [RS640 ADR](m15-quantity-architecture-adr-rs640.md) and [RS655 disposition](m15-wire-promotion-disposition-and-catalog-red-readiness-rs655.md) are the retained authority, not a complete imported catalogue or a new numerical policy.

The only new code is the test-owned M15CatalogPolicyRedTests class in the existing quantity MSTest project. Six expected test cases:

- Linear: 5 inch = 127/1000 metre, 250 gram = 1/4 kilogram, 3 KiB = 3072 bytes; inverse conversions recover the exact inputs.
- Affine: 32 degrees Fahrenheit = 0 degrees Celsius = 5463/20 kelvin as points; 18 Fahrenheit degrees = 10 Celsius degrees = 10 kelvin as intervals, with inverse checks. Offsets must not leak into tagged intervals.
- Refusals: incompatible scalar dimensions, incompatible tagged temperature dimensions and incompatible scalar transform kinds.
- Legacy gap: a test-only negative-scale linear definition is accepted and maps 3 to -6 with exact inverse; zero scale refuses. This observes existing behavior, not an accepted new physical-unit policy.
- Legacy gap: a test-only linear scale 2/offset 1 maps 3 to 7 and inverses exactly, while the tagged temperature path refuses nonzero offsets for a linear definition in both conversion directions. No production mutation or tightening of historical UnitDefinition.
- Finite coverage: two current transform enum names, 78 distinct existing IDs, and absent literal symbols cd, N, J, Hz, Bq, rad, dB. This is not a claim about aliases, full SI/UCUM coverage or whether the core can represent their dimensions.

The existing M15CatalogObservationTests five cases remain unmodified and are replayed in the same focused invocation. Expected total: eleven tests; actual results, not these expectations, determine the next decision. The new observations should pass when the documented existing gaps are measured; unexpected behavior fails the run. Do not equate observed legacy acceptance with future admissibility.

## Validation and boundary

`dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter "FullyQualifiedName~M15CatalogPolicyRedTests|FullyQualifiedName~M15CatalogObservationTests" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true`

Four structural preparation checks pin the existing product/test/configuration and historical evidence, native roadmap parity, planning projections and whitespace; the focused local test is the runtime observation. No full suite, source/project/dependency/package changes, historical catalogue or wire-selector changes, provider selection, publication or external transmission. C05 remains blocked with its exact immutable cohort retained; M13 remains blocked and M20/final Discovery gates unchanged. Future GREEN must be scoped from actual RED evidence and meet the existing complete C02 acceptance through bounded independently qualified slices, with explicit provenance, numeric and transform policies. Canonical roadmap revision 0.1.335.
