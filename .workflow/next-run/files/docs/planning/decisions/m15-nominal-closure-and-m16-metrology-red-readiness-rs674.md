# M15 — Close bounded C03 nominal quantities and ready independent M16 metrology RED (RS674)

RS673 delivered at `98646c68f672ff4a45dc7ebb09572df6cecee082`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS673/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS673/preparation-proof.json) attest 98/98 focused cases, eight independent markers, eleven structural checks including all six historical Discovery validators, and no mutation boundary violation. Reconcile actual results, not expected counts.

| Acceptance control | Actual disposition |
| --- | --- |
| Historical and additive type roster | 20 original + 9 nominal core = 29; Standard 18; internal helper excluded; existing assembly reference boundaries unchanged. |
| Compiled nominal API | Nine exact readonly records, 54 synthesized public record methods, four admitted electrical law overloads; approximate five properties / 13 methods / zero public magnitude constructors; exact converter 14 methods. |
| Exact numerical and semantic | 1400 ohms * -9/7000 amperes = -9/5 volts; signed and rate goldens, exact presentation, inverse, zero and domain refusal. |
| Historical wire | Canonical old unknown-kind envelope preserved; inferred nominal kind and new selector refused; explicit caller declaration is separate. |
| Approximate | -60 degrees to approximately -1/6 turn, four inclusive endpoints and six refusals; no certified error bound. |
| Evidence and Discovery | 11 scoped Documented-only types and the actual RS671 eight positive / ten negative compiler controls on three DLLs reconciled; four selected AgentCallable, zero BrokerReady; six read-only validators passed. |

The [RS672 source disposition](../../discovery/qualification/m15-nominal-api-disposition-rs672.json) is immutable historical source evidence; RS673 and this decision establish the subsequent bounded compiled verification. Close VERIFY, T1 and C03 child to parent. This qualifies the selected nominal types and exact/approximate contracts, not exhaustive Math API accounting, universal physics, external package availability, ABI/AOT, or a new agent capability.

## Next admitted work and preserved blockers

C04 explicitly depends on C03, C05 and M13-W02-C05. The latter two gates remain outstanding in the current repository authority. Keep C04/T1/RED/GREEN/VERIFY not ready. Preserve the existing C05/T2/VERIFY HOLD, the immutable exact candidate cohort, and M13 suspension. With no remaining admitted internal M15 leaf, suspend M15-W01 and M15 (in-progress to blocked) without changing their completed C01-C03 children or the original C05 blocker. This does not close M15, bypass a final gate, alter dependencies or authorize promotion.

The owner-approved [RS632 independent-domain plan](math-2.0-independent-domain-replan-rs632.md) makes M16-W01-C01 depend on completed M15-W01-C03, rather than all of M15. M12 is done; ready only the M16, W01, C01, T1, RED chain. Other M16 phases and its final scientific registry gate remain not ready; that final gate still depends on M15-W01-C04 and M13-W02-C05. Prioritize M16 to reuse the freshly qualified quantity model for scientific laws, not parallel redevelopment of quantities. M14 and M17-M19 remain planned.

## M16 C01 — first bounded RED readiness

Start with the exact core and already qualified comparison/rounding/temperature APIs, using the existing quantity MSTest project. First RED is test-only: add `tests/projects/dw.quantities.tests/M16MetrologyRedTests.cs` to measure the following legacy contracts before any metrology implementation.

- Exact numeric representation: decimal lexical trailing zeros are not retained by ExactRational; ExactDecimalFormatter trims display trailing zeros (123/100 at four places is "1.23"), and half-even versus half-away tie behavior preserves the exact input. Decimal and binary-exact 0.1 remain distinct.
- Tolerance is comparison policy, not uncertainty: 100 versus 102 with absolute 1 and relative 1/50 passes the symmetric max bound; 100 versus 103 fails; negative tolerance and incompatible dimension refuse. Inspect actual compiled types for the selected missing explicit measurement/significant-figure contracts, not a global Math absence claim.
- Tagged temperature comparison: absolute points and intervals are different; an absolute tolerance is an interval. Preserve qualified affine semantics and nominal/dynamic kind boundaries.

Use one focused test invocation with the retained formatter and comparison tests:
`dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter "FullyQualifiedName~M16MetrologyRedTests|FullyQualifiedName~M1W01C02Tests|FullyQualifiedName~M1W01C04" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true`

Before execution, inspect the precise retained test roster, expected results and source/compiled API. No new production project, dependency, provider or metrology implementation in RED. Scientific currently has no core project reference; existing statistics paired-sample covariance is not a measurement covariance propagation API. Later RED work must review both actual source inventories and authoritative version-pinned physical constant references (SI/BIPM and CODATA as applicable), significant figures, errors and independent propagation fixtures. Expected-only variance controls for sensitivities (1,1), uncertainties (2,3), covariance 0,+3,-3: 13,19,7, respectively; magnitude above 6 is invalid for that pair. Do not treat pairwise bounds as general positive-semidefinite covariance qualification. Distinguish declared measurement uncertainty, numerical error, and interval enclosure; any approximate square root or coverage claim needs explicit policy. Full M16 C01 acceptance remains unchanged and open.

RS674 itself is documentary/lifecycle only. Four structural checks pin unchanged production, tests, historical Discovery, exact compiler recipe and prior reports; no new test execution, publication, provider, sibling write or candidate rebuild. Canonical roadmap revision 0.1.353.
