# M15 C02 — Close measured catalogue RED and ready exact-linear GREEN (RS657)

RS656 delivered at `fe4d1fea9727a9117f882dad269d3058dd38332e`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS656/attempt-001.json) records eleven of eleven passing tests, a single focused validation with exit zero, and no mutation boundary violation. The four preparation-safe structural checks are attested by [preparation proof](../../../.workflow/runs/RS656/preparation-proof.json). No production code was changed.

## RED disposition

The actual six new observations and five retained observations confirm:

- Three exact linear golden values and three inverses; two tagged affine point goldens and two inverses; two interval goldens and one inverse.
- Two incompatible-dimension refusals and one scalar transform-kind refusal.
- Legacy negative scale is accepted, zero scale is refused; a nonzero offset in a linear non-temperature definition is accepted. Tagged temperature conversion refuses a nonzero offset on a linear definition in both directions. These remain historical contracts, not new physical-unit admission.
- Two current transform names, 78 distinct existing declaration IDs (14 strict, 58 inherited, six electrochemical), 75 linear and three affine definitions, 13 matching conversion tuples without identity merging, and seven absent literal symbols cd, N, J, Hz, Bq, rad, dB.
- Retained profile ambiguity and all three legacy equal-dimension/different-kind controls passed. No kind-aware arithmetic, full external catalogue or nonlinear transform is thereby qualified.

Close only M15-W01-C02-T1-R with its actual evidence. Ready M15-W01-C02-T1-G. Keep C02/T1 in progress and VERIFY not-ready. C05/T2/VERIFY and M13 remain blocked, with the original immutable wire cohort and final Discovery/M20 gates retained.

## First GREEN slice — separate exact-linear admission

Use the existing Standard assembly, not a new project or a parallel arithmetic kernel. The [architecture ADR](m15-quantity-architecture-adr-rs640.md) and [bounded SI/UCUM reference comparison](m15-si-ucum-reference-comparison-rs636.md) control historical compatibility and reference scope. No external code list or catalogue table import. The first proposed contract is additive, not implemented in RS657:

- In `src/projects/dw.quantities.standard/ExactLinearUnitCatalog.cs`, use immutable ExactLinearCatalogEntry (existing UnitDefinition, explicitly declared quantity-kind token and reference/provenance identifier) and ExactLinearUnitCatalog (explicit stable catalogue ID/version, immutable entries, canonical-ID lookup and exact conversion inside that selected catalogue). Admit only defined UnitSystem values, positive rational scale, zero offset, Linear transform, nonblank explicit kind/provenance and bounded canonical ASCII catalogue/version/unit/kind tokens (1–128 characters, letters/digits/dot/hyphen/underscore, ordinal; reject case-insensitive duplicate IDs to avoid alias collisions). Refuse duplicate IDs even with identical definitions; do not merge on equal conversion tuples. Materialize caller entries, do not expose mutable input. A caller-supplied kind/provenance is a declaration, not external scientific certification.
- Exact conversion compares explicit kind and dimension before delegating arithmetic to PureUnitConverter. Unknown IDs, wrong kind or dimension, unsupported transform, invalid scale/offset or malformed identity must refuse. No new public arithmetic or changed legacy constructor; no implicit symbol/alias/profile lookup. Scalar-dimension radian is specifically plane-angle, not unrestricted scalar or arbitrary dimensional identity. Keep version selection explicit and do not enroll this catalogue in historical expression or wire resolvers.
- Built-in immutable instance with independent Math selector `math.si-exact-linear`, version `2026-12-exact-v1`, using the following finite hand-authored definitions. Reuse existing DimensionVector and ExactRational. The numerical references are coherent SI relationships retained under the RS636 reference/provenance limitations, not a claim of an independently authenticated external PDF version. Prefix factors are exact powers of ten. No scientific quantity-kind inference from dimensions.

| Proposed stable unit ID | Symbol | Kind | Exponents L,M,T,I,Theta,N,J,Info | Exact scale |
| --- | --- | --- | --- | --- |
| si.candela | cd | luminous-intensity | 0,0,0,0,0,0,1,0 | 1 |
| si.newton | N | force | 1,1,-2,0,0,0,0,0 | 1 |
| si.joule | J | energy | 2,1,-2,0,0,0,0,0 | 1 |
| si.hertz | Hz | frequency | 0,0,-1,0,0,0,0,0 | 1 |
| si.becquerel | Bq | activity | 0,0,-1,0,0,0,0,0 | 1 |
| si.radian | rad | plane-angle | 0,0,0,0,0,0,0,0 | 1 |
| si.kilonewton | kN | force | 1,1,-2,0,0,0,0,0 | 1000 |
| si.kilojoule | kJ | energy | 2,1,-2,0,0,0,0,0 | 1000 |
| si.kilohertz | kHz | frequency | 0,0,-1,0,0,0,0,0 | 1000 |
| si.kilobecquerel | kBq | activity | 0,0,-1,0,0,0,0,0 | 1000 |
| si.milliradian | mrad | plane-angle | 0,0,0,0,0,0,0,0 | 1/1000 |

All eleven have UnitSystem.Si and zero offsets. Bind provenance to the Math-owned RS636 comparison and specific SI defining relations/prefix definitions, not an invented externally assigned ID. First GREEN tests in `tests/projects/dw.quantities.tests/M15ExactLinearCatalogGreenTests.cs`: independently hard-code complete expected rows (no expected values generated from production), five exact scaled conversions and inverses (2 kN = 2000 N, 3/2 kJ = 1500 J, 1/4 kHz = 250 Hz, 2 kBq = 2000 Bq, 250 mrad = 1/4 rad), same-dimension Hz/Bq refusal both directions, synthetic equal-dimension energy/torque and angle/scalar refusal, distinct-dimension refusal, negative/zero scale, linear nonzero offset and unsupported affine transform refusal, invalid identity/kind/provenance and duplicate/case-collision refusal, snapshot and canonical-ID/alias refusal. Preserve the existing RS635/RS656 eleven tests unchanged. Select explicit catalogue identity; historical exact wire must still reject this new selector. Exact test signatures and any additional bounded guards must be audited against the existing source before implementation.

Planned first GREEN validation (not executed here): `dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter "FullyQualifiedName~M15ExactLinearCatalogGreenTests|FullyQualifiedName~M15CatalogPolicyRedTests|FullyQualifiedName~M15CatalogObservationTests" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true`. Keep locked audited restore and existing source/old-test pins. No external provider, new dependency or public publication.

## Remaining C02 acceptance

The first exact-linear slice alone is not the whole C02 deliverable. GREEN must subsequently refine and qualify exact SI/binary prefix behavior (including collisions and mass-base semantics), selected imperial and tagged affine catalogue extensions, and a separate explicit approximate policy for non-rational angle conversion and logarithmic units (including dB reference, power versus amplitude convention, domain, tolerance, inverse and refusal oracles). Never silently coerce to double, pretend pi is rational or treat dB as affine. Reuse the qualified kernel and historical tagged temperature/pure conversion route, rather than duplicating them. Document bounded admission/deferral of specific unsupported units and distinguish declared kind from physical certification. Preserve all historical catalogue versions, selectors and 78 IDs; verify the new API disposition and retain the final Discovery gate. Do not mark GREEN or C02 done without the complete accepted recipe and evidence.

RS657 itself is documentary and lifecycle reconciliation only, with four structural validations. Canonical roadmap 0.1.335 to 0.1.336. No rebuild of candidate packages, feed write, recipient cutover, remote execution or sibling mutation.
