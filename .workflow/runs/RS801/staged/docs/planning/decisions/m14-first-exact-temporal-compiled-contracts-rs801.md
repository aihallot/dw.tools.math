# M14 C02 — First exact temporal compiled kind contracts (RS801)

RS800 delivered at `15e18069dd95e043fe5d955d3e258c7314e8eae8`, attempt 002, executor 0.1.82; first-pass failure (one pre-attempt authoring refusal, one allocated attempt failing MSTEST0032, corrected without weakening analyzers). The [durable receipt](../../../.aura/workflow/reports/RS800/attempt-002.json) records five temporal and nine retained tests passed, with locked replay/audit and unchanged existing lock graph; [preparation proof](../../../.workflow/runs/RS800/preparation-proof.json) records four structural rehearsals. GREEN remains active, roadmap 0.1.473.

This run adapts the retained [actual binary RED probe](../../engineering/ObserveM14TemporalCompilerRed.cs), without changing it. Rebuild the scientific and temporal projects locally from committed locks under net11/C#15 and global.json latestPatch policy, audit all dependencies, retain source/lock hashes and three real DLL identities (dw.quantities, dw.tools.math.scientific, dw.tools.math.temporal). Compile independent isolated consumers referencing those exact binaries; no source stubs, prototype redeclarations, ambient provider or external package. Positive case runs against the actual copied assemblies; expected compiler negatives must fail on their own source line with exactly the specified diagnostic, not restore, warning or infrastructure failure.

Positive witnesses (literal independent results, not generated from the implementation): exact-signed-arithmetic, physical-duration, physical-negative-refused, retained-kinematics, temporal-signed-exact, temporal-instant-difference, temporal-compiled-shapes. The compiled shape control asserts the initial two exported temporal value kinds, readonly signed value, sealed instant, and read-only public value/scale properties. This is a bounded first-slice roster, not a future full-project roster.

| Case | Expected compiler diagnostic |
| --- | --- |
| rational-to-physical-duration | CS0029 |
| physical-duration-to-rational | CS0029 |
| physical-duration-add | CS0019 |
| physical-to-signed-elapsed | CS0029 |
| signed-elapsed-to-physical | CS0029 |
| rational-to-signed-elapsed | CS0029 |
| signed-elapsed-to-rational | CS0029 |
| signed-elapsed-to-quantity | CS0029 |
| quantity-to-signed-elapsed | CS0029 |
| elapsed-to-instant | CS0029 |
| instant-to-elapsed | CS0029 |
| signed-as-physical-kinematics | CS1503 |
| elapsed-plus-elapsed-operator | CS0019 |
| elapsed-seconds-setter | CS0200 |
| instant-seconds-setter | CS0200 |
| instant-scale-setter | CS0200 |
| instant-with-mutation | CS0200 |
| instant-plus-instant-operator | CS0019 |
| instant-as-add-duration | CS1503 |

The 19 negatives include three retained physical-boundary controls and 16 new temporal kind, immutability and operator refusals. The old missing-namespace RED result is not reused as a claim of type safety. Full compiler/runtime output stays in the ignored local artifact; durable validation records marker, SDK/binary identities and report SHA-256. No project, source, test, lock, Discovery, plan or registry mutation; no provider admission or publication.

After successful delivery, continue bounded civil/offset implementation in GREEN. Calendar/age/ISO week, intervals, explicit physical bridge and all other C02 acceptance remain open. No C03/C04 or M13/M15/M16 gate changes.
