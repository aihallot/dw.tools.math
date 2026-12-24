# M12 — Independent retained benchmark verification (RS452)

RS451 delivered first-pass GREEN closure and Verification readiness under DWF 0.1.82 ([result](https://github.com/aihallot/dw.tools.math/commit/b148dac72aba76b21a198282612e9d81b835ec35), [receipt](https://github.com/aihallot/dw.tools.math/blob/b148dac72aba76b21a198282612e9d81b835ec35/.aura/workflow/reports/RS451/attempt-001.json)). RS452 reconciles the canonical state and activates Verification. It does not complete the Verification subtask, task, phase or milestone.

Read the exact retained RS449/RS450 artifacts in place. Verify the durable report markers, expected SHA256 and size, pinned source/lock and binary identities, collector archive, raw sample roster, independently recomputed summaries and startup/memory observations, exact two filtered TRX rosters, attachment copies and Cobertura root counts. Cross-check class-level source-line and available branch details without counting method-level copies twice. Where repeated source-line mappings or absent condition detail preclude a unique reconstruction, expose the limitation explicitly; reject inconsistent unambiguous counts. Negative controls operate on in-memory copies only. No benchmark/test replay, no new optimization, no publication, no production code change, no full-solution or complete API coverage claim.

Historical qualification and the M13-W01-C02 gate stay in force. After actual verification succeeds, review the observed detail limitations and durable result before deciding whether C02 may close.

## Preparation correction

The initial RS452 invocation was refused by the strict payload-compilation gate before attempt allocation (IL2026/IL3050 at four generic JsonArray.Add calls; no payload execution or repository mutation). Preserve the [durable preselection evidence](https://github.com/aihallot/dw.tools.math/commit/56f0c85f478449b27f9299c30e849ac2a3e4936a). The same RS452 now uses the SDK's AOT-safe StringArray helper and aligns the exact canonical refinement text with its validator. No qualification claim, mutation boundary or validation scope changes.
