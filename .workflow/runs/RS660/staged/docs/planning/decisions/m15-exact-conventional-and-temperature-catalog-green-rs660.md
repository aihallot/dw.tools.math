# M15 C02 — Selected exact conventional units and tagged temperature extension (RS660)

RS659 delivered at `b87623dc404ad5c0422b1646fddbe95391186747`, attempt 002, correction mode from attempt 001, one allocated attempt failure, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS659/attempt-002.json) records 24/24 focused tests and no mutation boundary violation. The corrected assertion order retains the numerical oracles; the result attests 371 selected prefix entries, 336 physical and 20 information conversion/inverse pairs, mass and lookup boundaries and the preserved historic catalogues. Four structural checks were executed during correction. Preserve these source and evidence; GREEN stays active.

## Exact conventional snapshot

Add `src/projects/dw.quantities.standard/ExactImperialUnitCatalog.cs` as a selected immutable instance of the existing ExactLinearUnitCatalog, identity math.exact-conventional-linear / 2026-12-conventional-v1. Reuse 22 existing definitions from the inherited catalogue (six metric comparison roots, ten imperial units and six US customary units), assigning explicit length, area, mass, volume and speed kinds. Do not copy or modify the historical roster. Seven selected new definitions derive from the existing exact pound and gallon scales:

| ID | Exact relation | Provenance |
| --- | --- | --- |
| imperial.stone | 14 avoirdupois pounds | UK weights and measures |
| imperial.long-ton | 2240 avoirdupois pounds | UK weights and measures |
| us.short-ton | 2000 avoirdupois pounds | NIST HB 44 |
| imperial.quart | 1/4 imperial gallon | UK weights and measures |
| imperial.fluid-ounce | 1/160 imperial gallon | UK weights and measures |
| us.quart | 1/4 US liquid gallon | NIST HB 133 |
| us.fluid-ounce | 1/128 US liquid gallon | NIST HB 133 |

Reference-only review 2026-12-06: [Weights and Measures Act 1985, Schedule 1](https://www.legislation.gov.uk/ukpga/1985/72/schedule/1/2026-10-14); [NIST Handbook 44 (2024), Appendix C, p. C-30](https://www.nist.gov/system/files/documents/2024/01/14/NIST%20HB%2044%202024%20Appendix%20C%20General%20Tables%20of%20Units%20of%20Measurement.pdf); [NIST Handbook 133 (2026), Appendix E, p. 238](https://www.nist.gov/system/files/documents/2025/12/23/2026_NIST_HB133_AppendixE-20251222.pdf). The relationships are independently represented in Math, not imported tables or a claim of legal-for-trade approval. The distinct canonical IDs and profile-qualified presentation symbols are Math identities. No dry-volume or survey-foot substitution, generic unqualified ton/pint/ounce resolution, or kind inference. Explicit selected same-kind cross-system conversion remains valid.

## Tagged exact temperature snapshot

Add `src/projects/dw.quantities.standard/ExactTemperatureUnitCatalog.cs` as a separate immutable fixed snapshot math.exact-temperature / 2026-12-temperature-v1, with existing Kelvin, Celsius and Fahrenheit definitions and the additional Rankine definition (exact factor 5/9 to kelvin, zero offset, absolute-temperature transform). [NIST SP 811 Appendix B.9 temperature equations](https://www.nist.gov/pml/special-publication-811/nist-guide-si-appendix-b-conversion-factors/nist-guide-si-appendix-b9) give the defining Rankine relation; use the exact rational, not a rounded table factor. The existing RS636 reference boundary and qualified tagged temperature arithmetic are retained. The Math provenance token identifies this decision; three definitions are inherited and one is new.

Select canonical IDs only and require TemperatureMeasurement, not an untagged scalar. Reuse source.ToBase and target.FromBase tagged operations; no duplicate affine arithmetic. This ordinary thermodynamic profile refuses points below zero kelvin, including same-unit conversion, without changing historical PureUnitConverter or UnitDefinition. Signed intervals and absolute zero remain admitted. No general negative-absolute-temperature physics, nonlinear/logarithmic conversion, implicit prefixes on temperature points, or new wire admission.

## Expected local evidence

Six new focused methods alongside all 24 retained tests (30 expected): 29 independent exact conventional roster rows, 14 exact conventional conversions and inverses, profile and incompatible-kind refusal; four independent temperature roster rows, six point and five interval golden/inverse pairs; four below-zero and one invalid-tag refusals, lookup boundaries, unchanged legacy behavior; historical catalogue counts, retained prefix and SiV1 snapshots, and new-selector wire refusals. No actual result until the local receipt.

`dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter "FullyQualifiedName~M15ExactConventionalCatalogGreenTests|FullyQualifiedName~M15ExactPrefixCatalogGreenTests|FullyQualifiedName~M15ExactLinearCatalogGreenTests|FullyQualifiedName~M15CatalogPolicyRedTests|FullyQualifiedName~M15CatalogObservationTests" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true`

Four structural preparation checks preserve all prior product/test/configuration and retained evidence except the three new source/test files, native roadmap parity, planning projections and whitespace. The focused run uses locked audited restore. GREEN remains active for the distinct approximate angle/logarithmic contract with explicit domain/reference/precision and final independent compatibility/API disposition. No publication, package candidate rebuild, provider, recipient cutover, Discovery admission, sibling mutation or remote execution. C05 and M13 remain blocked; final Discovery/M20 gates retained. Roadmap 0.1.339.
