# M12 C03 integrated compatibility tests — RS558

Source baseline: ffee2b49980fb36b7d5d81adaaff7ffb7bfff357. RS557 activated VERIFY. This run checks the current production graph through existing independent test projects without changing production or replaying qualified measurements.

## Scope

- Complete IR test project, including the admitted source-generated encoder and historical canonical contracts.
- Complete codecs test project, including canonical notation, LaTeX, MathML, OMML, display and refusal contracts.
- Statistics: the five exact class scopes from RS534, covering SplitMix64 vectors, bounded sampling and checkpoint contracts.

The previous baselines observed 53 integrated IR tests (RS551), 350 codec tests (RS532) and 73 focused random tests (RS534). Actual current counts and outcomes are taken from the durable RS558 validation report, not asserted in advance. All commands use Release, locked restore and NuGet Audit, with net11.0 and C# 15.0 governed by repository build inputs and SDK 11.0.100.

The three focused checks provide distinct diagnostics. Retained binary, exact-vector, and timing proofs remain separate; no claim of new binary equivalence or fresh performance measurement is made. Scoped public API and Discovery verification remains pending; Native AOT/trimming stays in C04.

No production change or package publication.
