# M16 C01 — Independent retained metrology diagnostic package verification (RS686)

RS685 delivered at `a33d736c2b751795fc47eb57d5240b6d3191c83e`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS685/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS685/preparation-proof.json) attest the isolated four-package candidate construction, source-free consumer and four structural checks without mutation-boundary violations. This is measured diagnostic qualification, not release authorization.

## Retained exact candidate identities

| Package | Diagnostic version | Archive bytes | Archive SHA-256 | net11 DLL SHA-256 |
| --- | --- | ---: | --- | --- |
| dw.quantities | 20260.20261207.1001-rs685 | 20042 | `67e04ba82c5a803a13bd0c190c9d29f145050b2a1ddc0359c60c08937fcae615` | `5d34666790773c9f04dc735020dbc39b34cdd4f7e3e88ced48405b4add48e883` |
| dw.tools.math.ir | 20260.20261207.1002-rs685 | 40994 | `9868ba0260cf742d91a61cf861be70109f97b10640e494dc0f1c0fee8b3e3747` | `568e599f6b94d18b33f42ead91ddcc9543192f08750118035fd655787c79c020` |
| dw.tools.math.symbolics | 20260.20261207.1003-rs685 | 34540 | `babaf4b9f86d426dc3f68134a86d7c1df3c7c2702779cb63b88acdd6f5b3e185` | `0a7bcb7375d2bf9c105eda3569734254a8388baa590a202a4b3d6622d9c2eb31` |
| dw.tools.math.scientific | 20260.20261207.1004-rs685 | 47328 | `412342e2d8e49fb31e463c4653aa9a2b7b2be4711af1d70df280620a59ca82fa` | `c441f5d4ba06d931f17af22ee40528dce57b853b196839126667b996c0517219` |

Total original archive bytes: 142904. Three exact direct edges: IR -> Quantities, Symbolics -> IR, Scientific -> Quantities. Consumer has exact direct Symbolics and Scientific references and four-package closure; IR and Quantities are transitive.

| Lock owner | Package count | SHA-256 |
| --- | ---: | --- |
| dw.quantities | 0 | `cede08d375a6b412b026cd3a06c711daa6808045098246abac7657674971ecb9` |
| dw.tools.math.ir | 1 | `4f857db19b4f424d3b6f5996d452bc5fc107bb3907e5060c261bcd7bb6508e71` |
| dw.tools.math.symbolics | 2 | `5628becb45459645861782b937ba2690f6fd642e490f257effe0daa6ff5f231d` |
| dw.tools.math.scientific | 1 | `4f857db19b4f424d3b6f5996d452bc5fc107bb3907e5060c261bcd7bb6508e71` |
| consumer | 4 | `6bfd7d98992a7be369523e4c46072338a31ad3cf324f2a59f0563430725058a1` |

Actual original workspace: `build/artifacts/m16-rs685-7640f019adb14020b592472048b0749d`. Retained manifest: `candidate-identities.json`, 15787 bytes, SHA-256 `07f69cc12131d6630008ab31ae3a6b5de119e824f3f054808383336d72257192`. The receipt linked above is the durable reference for those locally retained bytes; the actual manifest and archive bytes have not been independently reopened remotely. Ten fresh audited caches (two per producer and consumer) and four loaded DLL identities passed. The original source-free consumer reported exactly:

`M16-METROLOGY-BINARY|assemblies=4|constants=12|varianceAccept=7|varianceRefuse=6|roots=7|reports=3|errors=3|coreControls=3|symbolic=3|historical=1|PASS`

## Independent physical and lock evidence

Reuse the independently qualified RS653 readback/isolation/refusal/recovery recipe, adapted to the four-package diagnostic graph. Re-open only the actual original manifest, archives, transformed projects and original locks from the pinned workspace. Refuse missing, redirected, substituted or changed bytes. Compare manifest length and SHA-256 to RS685, four archive lengths/digests, actual nuspec identities/exact dependencies, embedded net11 DLL hashes and the exact four-package consumer lock. Check the original producer and consumer project/lock digests and source-input byte continuity. The frozen fixture/oracle byte digests are retained in the pinned manifest, not independently guessed from text; the unchanged repository blobs are `307dbc346eefab56e70d93a83c9e0f72ece9f4fb` and `6f048dca3f2a66819dff392baea7666a047f4f3a`. Reconcile source and manifest identity without producer compilation.

Use fresh isolated package-only workspaces, explicit complete/missing private feed snapshots and original consumer lock bytes. Use SDK 11.0.100, net11/C#15, exact Symbolics and Scientific references only, no ProjectReference or ambient resolution, NuGet Audit all with nuget.org audit-only. Baseline locked restore must match cached archive/DLL and NuGet content hash identities; replay the frozen fixture and require its exact aggregate and four loaded DLL markers. Missing transitive Quantities must refuse NU1101 or NU1102; a changed Quantities content hash must refuse NU1403. Require both locks to remain unchanged during refusal. Restore the original lock and full snapshot in a fourth fresh cache; verify the same four identities and replay the unchanged fixture.

Rehash original manifest, archives, snapshots, consumer lock, fixture and oracle; ensure the selected shared-feed archive roster and hashes are unchanged within this run, and all four diagnostic identities are absent from that feed. Preserve M15's historical dossier and held candidate identities; no separate historical rebuild or publication. Two independent binary replays, two acquisition refusals, one same-identity recovery and four fresh caches are expected, not yet observed. VERIFY remains in progress pending the actual result. No installed-product rollback, general ABI, AOT/trimming or broader platform claim, no reservation, new capability enrollment, publication or sibling mutation. M13 and M15 stay blocked. Canonical roadmap revision 0.1.365.
