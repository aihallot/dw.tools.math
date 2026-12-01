# M12 — Retained SplitMix64 RED verification (RS535)

Authenticate [RS534](https://github.com/aihallot/dw.tools.math/commit/bfc380731d42c881d1714777ae860fdbbbf2158e) and its exact retained report. Reconcile 46 inputs, three producer identities and consumer copies, and the exact 73-test TRX roster. Independently recompute the 16 streams and high-53-bit unit values with unsigned modular arithmetic, and bounded and signed transformations with UInt128/Int128 arithmetic. Verify checkpoint and refusal observations and recompute the three delivered row digests. Eight corruption controls exercise source, binary, roster, word, checkpoint, range, refusal and report digest substitution. No rebuild, replay, product invocation, measurement or publication. Stable SDK probes remain separate.

## Attempt 001 correction — unused verifier helper

The allocated attempt applied all three declared mutations without boundary violations. Focused validation stopped at CS8321 because the local Word helper was unused. [Durable failure evidence](https://github.com/aihallot/dw.tools.math/commit/74d4bf5f9f22bbc089132cd1c14e601ca1e0c0c9).

Remove only the unused helper. Preserve the same run, retained mutation provenance, warnings-as-errors, independent oracle, eight corruption controls and validation scope. Attempt 001 did not establish retained evidence verification.
