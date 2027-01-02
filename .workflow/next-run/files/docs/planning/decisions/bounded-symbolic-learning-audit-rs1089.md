# RS1089 — Bounded symbolic learning audit, first slice

Baseline d370a98852713043822ddeb53d3041e02bbbbd82. Audio envelope observation remains deferred pending workload and acquisition evidence; voice proposal RS1088 remains documentary. Use the independent documentary checkpoint to inspect existing symbolic learning capabilities, without admitting M19.

## Existing evidence

SymbolicExactTransformations.cs (e2cccae39a2aa7690fa689e3b3081bc47a888f77) exposes ExpandSquare, FactorSquare, SubstituteFree and NormalizeRealSqrtSquare, with SymbolicTransformResult(Status, Expression, ProofRule). Closed rules have explicit identifiers, typed assumptions, canonical IR roundtrip and refusal statuses. A rule identifier is not a formal proof certificate. Substitution is not unrestricted equivalence. SymbolicRationalCancellationBridge.cs (8a0ee0c78656693c65669371c4124a517f38e2b8) preserves the excluded pole and exposes exact point evaluation with Excluded and Unsupported statuses. Both retain 128-bit coefficient bounds. No general theorem prover is claimed.

## Candidate representation

Reuse typed IR for each statement and step. A claim envelope would identify definitions, premises, hypotheses, domain, conclusion, source and evidence classification. A step would identify input and output expressions, rule/version, direction (equivalence, implication, substitution), retained and introduced conditions, refusal and independent witness. Distinguish computed, analytically derived, independently verified and formally proved; never infer the last from a successful transformation or finite substitutions. No schema is admitted.

Student example: simplify (x^2-4)/(x-2). State x real and x != 2, factor numerator into (x-2)(x+2), cancel under the retained restriction, conclude x+2 on the original domain. At x=2 the original is undefined, so the unrestricted expression is not equivalent as a partial function. At x=3 both equal 5. Existing bridge can represent the restricted result, not necessarily every intermediate step. Another counterexample: sqrt(x^2)=x fails at x=-1; abs(x) is correct on the real domain.

## Next evidence

Inspect IR codecs, existing tests, plotting/visualization models and explanation traces before proposing a new representation. Compare a no-change adapter over existing closed rules against a bounded step record. Independent acceptance would require replay, direction and domain-loss refusal, canonical roundtrip and bounded costs. Do not rank transformations universally: define goal and admissible rules first, then compare step count or complexity only within that goal. Curriculum owns learning sequence, Assessa assessment, Study Buddy adaptation; Math owns mathematical validity.

M19-W01-C03 and M19-W02-C02 remain planned, with their existing prerequisites. No source, tests, plan, package, dependency, HOLD or DEFER change. This is a first audit slice, not the complete educational disposition.
