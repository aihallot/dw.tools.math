# M12 — Immutable numerical output allocation integration (RS520)

[RS519](https://github.com/aihallot/dw.tools.math/commit/1f0fe53a28785c07632941438549c4144ad4a0a8) independently verified the RS518 candidate eligibility and four negative controls. The measured matrix-add allocation decreased from 65664 to 32856 bytes per operation; median paired latency ratio 0.3807935545352161. All three ordinary changed workloads satisfied the declared median bounds. One budget-product pair exceeded the latency bound; no universal speed claim follows.

Integrate only the seven qualified patches in NumericalMatrices.cs, preserving both previously admitted production deltas, public bounded enumeration and input copying, shape/work guards, finite scans, intermediate refusal and ordered scalar reductions. No SIMD, reassociation, FMA, pooling, unsafe code, public API or unrelated source change.

Reconcile 44 historical graph identities, both prior source deltas, ten original test inputs and the prior contiguous-access test file. Add four persistent tests to the 21 existing focused tests. Require the exact retained candidate source bytes, both retained corpus identities (168 ordered cases, 39 refusals; 36 ownership/addition cases, six refusals and eight controls), existing numerical and quantile self-tests, 25 focused TRX passes, and six fresh assembly identities with consumer copies on locked audited net11 Release builds. Retain the prior experiment and integration evidence. No new performance measurement, package or publication.

A subsequent run independently verifies the retained integration evidence. Elementwise SIMD remains a separate hypothesis.
