# M15 C02 — Bounded approximate angle and relative logarithmic catalogue (RS661)

RS660 delivered at `7de84ef91f8bfd6751b5dd29aa208413140c67cc`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS660/attempt-001.json) records 30/30 focused tests, including 29 conventional definitions, 14 exact conventional conversion/inverse pairs, four tagged temperature scales, six point and five interval golden/inverse pairs and domain/refusal/separation controls. Four structural preparation checks are attested by [preparation proof](../../../.workflow/runs/RS660/preparation-proof.json); no mutation boundary violation. Preserve all earlier exact sources and evidence.

## Separate approximate contract

The [RS640 ADR](m15-quantity-architecture-adr-rs640.md) separates exact, approximate and kind semantics; the [RS636 SI/UCUM reference comparison](m15-si-ucum-reference-comparison-rs636.md) retains the angle/logarithmic and byte/bel distinctions and reference limitations. The present Math-owned finite policy uses elementary mathematical relations, not imported external unit definitions or a claim of standards compliance.

Add `src/projects/dw.quantities.standard/ApproximateUnitCatalog64.cs` in the existing Standard project. Use a fixed immutable snapshot, explicit canonical catalogue/version (math.approximate-unit64 / 2026-12-approximate-v1) and policy math.binary64-bounded-unit-v1. Seven descriptors carry canonical ID, display symbol, declared kind, scalar exponent vector, transform, reference convention and Math provenance. The two ratio conventions deliberately have separate IDs although both use the same presentation symbols. No alias lookup or implicit choice of convention.

| ID | Display | Kind | Canonical relation |
| --- | --- | --- | --- |
| si.radian | rad | plane-angle | radian |
| angle.degree | deg | plane-angle | 1 degree = pi/180 radian |
| angle.turn | turn | plane-angle | 1 turn = 2 pi radians |
| ratio.power | ratio | power-ratio | caller-normalized positive power ratio |
| log.power-decibel | dB | power-ratio | 10 log10(ratio); inverse 10^(level/10) |
| ratio.amplitude | ratio | amplitude-ratio | caller-normalized positive amplitude ratio |
| log.amplitude-decibel | dB | amplitude-ratio | 20 log10(ratio); inverse 10^(level/20) |

The caller must supply a dimensionless positive ratio already normalized to the chosen reference, so unity maps to 0 dB. No implicit reference quantity, physical level, impedance, power-to-amplitude equivalence, dBm/dBV or generic untyped dB conversion. The amplitude convention is for a positive amplitude-magnitude ratio; interpreting it as a power relation requires additional physical conditions outside this contract. Kind and reference must match, even for equal dimensions. Angles are not wrapped or treated as arbitrary scalars.

Input is explicitly binary64; no ExactRational-to-double conversion or approximate UnitDefinition rational scale. Reuse BCL Math.PI, Math.Tau, Math.Log10 and Math.Pow; the existing correctly-rounded rational conversion lives in a separate Numerics/IR graph and is neither duplicated nor added as a Standard dependency. Results carry source/target IDs, selected catalogue/version, kind and policy ID; ErrorBoundGuaranteed is false, including valid identity conversions. No claim of correct rounding of transcendental functions or certified interval.

The finite v1 domain, applied to both input and output (no clamping): angles zero or magnitude in [1e-100, 1e6] in the selected unit; normalized ratios in [1e-12, 1e12]; power levels in [-120,120] dB and amplitude levels in [-240,240] dB. A valid input can still be refused when the target magnitude lies outside this envelope. These are engineering scope bounds, not scientific limits. Refuse nonfinite inputs, zero/negative ratios, invalid IDs, cross-kind/reference and out-of-envelope results; unknown unit combinations fail without a numeric result. No promise of invertibility for every representable boundary-adjacent binary64 value.

## Expected local evidence (not yet executed)

Seven new focused methods alongside the 30 retained tests (37 expected): seven independent descriptor rows; eight independent angle golden/inverse pairs and a nonzero tiny-angle relative oracle; seven power and seven amplitude golden/inverse pairs including unity and both endpoint ratios; eight cross-kind refusals, eight unsupported lookups, two missing conversion refusals; 14 ratio, six angle, four level, two output-bound and one oversized-ID refusals; exact catalogue and wire separation. Golden decimal expected values are literal mathematical oracles, not produced with the production Math calls. Compare the observed binary64 representation with the exact decimal oracle using existing ExactBinaryNumber and ApproximateEquivalence. Test thresholds are max(1e-12 absolute, 2e-13 relative) for angle and dB golden/inverse values and purely 2e-13 relative for positive ratio and tiny-angle checks. Thresholds qualify only the tested cases; no uniform error guarantee. Preserve old exact numerical contracts and all previous tests.

`dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter "FullyQualifiedName~M15ApproximateCatalogGreenTests|FullyQualifiedName~M15ExactConventionalCatalogGreenTests|FullyQualifiedName~M15ExactPrefixCatalogGreenTests|FullyQualifiedName~M15ExactLinearCatalogGreenTests|FullyQualifiedName~M15CatalogPolicyRedTests|FullyQualifiedName~M15CatalogObservationTests" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true`

Four structural preparation checks pin existing product/test/configuration and retained evidence except the two new files, native roadmap parity, planning projections and whitespace. The focused run uses locked audited restore. GREEN remains active until actual local evidence and the full C02 acceptance/API disposition are reviewed; independent VERIFY remains not-ready. No publication, candidate rebuild, provider, new dependency, wire/Discovery admission, recipient cutover, sibling mutation or remote execution. C05 and M13 remain blocked; final Discovery/M20 gates retained. Roadmap 0.1.340.
