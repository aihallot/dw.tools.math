# MATH-XR-009 — retained producer source and qualification review (RS1039)

## Authority and scope

The recipient baseline is aihallot/dw.tools.math ccc5b5930ea0a7de1dc7d401d8712ac3d4d10d0d, RS1038 attempt 2 (one allocated failure, no boundary violation, executor 0.1.83). The durable report and preparation proof are required inputs. The first attempt's owner-ledger mismatch remains recorded; retry 1 confirms the precise historical Param projection, rather than a blanket reason exception. All 663 selected regression tests passed on attempt 2. This documentary run replays the existing semantic probe and preserves the same regression selection; local success is not presumed.

Producer authority is aihallot/dw.tools. The frozen contract is 614bab026ef65efb977ef4782674839ca9658dbd, dw.tools.nuget/docs/math-xr-009-method-attribute-contract-rs838.md. The retained candidate is dw.tools.nuget 20260.20261217.1001, 349388 bytes, archive SHA-256 153425b20e95fc5456e002c02daf617b4a1a3d7f1d6f0d87d259eb198d9367fc, DLL SHA-256 7223117f1582a81f87b8cfbca5c1974d125b996ecbaed1a7a5d8b853f8684db5. Producer lock SHA-256 9f5a6af0f225c87c93cdacdc5a693bbfb62be8a5f2c7169a2616484d3fcd05fa; producer consumer lock SHA-256 77d524302792de1edc8fd006ff9b1fd5e0fe0b3d41340bc9082fafe9784c76a1 (not the Math recipient lock). Producer RS847 ledger: 9eec7017841d78b6401adc24f481e3802e8cd288, dw.tools.nuget/docs/math-xr-009-retained-candidate-qualification-rs847.json, blob ae7d812fc4a33591a68acb30bc2ff68fc7055ccb. Its 129 VERIFY and 85 historical assertions are producer evidence, not independent recipient evidence.

## Producer delta

Remote Git tree identity was compared at these three immutable commits (not a source build):

- RS843 source closure bfe7b7f2712a360a9c04f82118c348c367fbdb7c
- Candidate retention 2101c683da0fc2e4b6f62ff60268bbdfe27b7af4
- Observed producer main ead1cbc76ed55db80f29c0574ff44453c5690b6d

The following paths relative to dw.tools.nuget have identical Git object IDs at all three commits:

| Path | Git object ID |
| --- | --- |
| AGENTS.md | 47f2d3ba3760b741d94c1af40175137606fb70cf |
| Directory.Build.props | f5062a1dc06e71a8eb85b51a50715ea7bb21a43a |
| NuGet.Config | cdf4c5e66b7fc93d6bade0b449831b3ff7b3ac6a |
| README.md | 93e201b66dd0aac1023e8e4965c2401b8f424f2d |
| catalog.slnx | 486539ac58fc4701011845419b872fcb60b26538 |
| dw.tools.nuget.slnx | 0ea0d4edbeda251e05a559fda848c7312b665c4a |
| scripts | 349b9f99988f4a96a688fee905d4a03885b416a2 |
| src | 6ce471cbafaaed4912d67cbc5cffb4fec2e26e2e |
| tests | 5524b21033008963e497ee2cf53a5891a24cb031 |

Thus the entire six-project src tree and tests tree are unchanged within this bounded comparison, including the following independently read source blobs:

| Path relative to dw.tools.nuget | Git blob |
| --- | --- |
| src/dw.tools.nuget/inspection/DotNetApiAccountingReader.cs | 414aecab811d715dcff68c17dfe71a4ec77146bb |
| src/dw.tools.nuget/inspection/DotNetApiAccountingParameterAttributes.cs | 06c8bcaad975a27c51b30bb4d3f7c31a894f4b24 |
| src/dw.tools.nuget/inspection/DotNetApiAccountingParameterDefaults.cs | f5b7cc532c2bcef2e710acd69ec3ec3327d77af9 |
| src/dw.tools.nuget/inspection/DotNetApiAccountingMethodAttributes.cs | f871e5fcd9e1ecd9e96fc79fa342f276e2300e98 |
| src/dw.tools.nuget/inspection/DotNetApiAccountingContract.cs | 2391262ca98f82d6ba6fc99f9ca7c456e8749300 |
| src/dw.tools.nuget/dw.tools.nuget.csproj | 99e45253a878d0d2c175ff500ee781b0739292d0 |

The docs and tools directories differ. At retention, observe-math-xr-009-candidate-preview.cs and retain-math-xr-009-candidate.cs were added; their blobs remain identical at the observed tip. At the observed tip, qualify-math-xr-009-retained.cs and qualify-exact-host-path-isolation.cs were added and observe-exact-core-release-preview.cs and qualify-exact-host-package.cs changed. These are qualification/release tooling differences, not reader-source changes. The documentary and tooling deltas are not represented as a proof of whole-repository equality, build reproducibility or qualification of newer packages. No producer write, rebuild, or feed operation is authorized.

## Recipient obligation reconciliation

| Contract | Retained local evidence | Disposition |
| --- | --- | --- |
| MA01 | RS1034 distinct public overload keys and exact facts | Bounded observed |
| MA02 | RS1034 PublicOnly protected exclusion and ledger | Bounded observed |
| MA03 | RS1034 PublicAndProtected protected exact fact | Bounded observed |
| MA04 | RS1032 physical oracle, three unselected methods | Bounded observed |
| MA05 | RS1032 distinct declarations sharing opt-in ID | Bounded observed |
| MA06 | RS1032 optional signature and declaration parity | Bounded observed |
| MA07 | RS1033/1034 wrong and absent scopes | Bounded observed |
| MA08 | RS1036 eight incompatible constructor rows, both policies | Bounded observed |
| MA09 | RS1035 null fixed string | Bounded observed |
| MA10 | RS1035 invalid UTF-8 | Bounded observed |
| MA11 | RS1035 named arguments | Bounded observed |
| MA12 | RS1035 truncated blob | Bounded observed |
| MA13 | RS1037 duplicate physical rows | Bounded observed |
| MA14 | RS1037 conflicting physical rows | Bounded observed |
| MA15 | RS1038 two unsupported owner variants, both policies | Bounded observed with explicit Param precedence |
| MA16 | RS1038 admitted source byte boundary and six resource refusals per policy | Bounded observed; aggregate blob accounting, not isolated selected-blob-first refusal |
| MA17 | RS1033 pre-cancellation under both policies | Bounded observed |
| MA18 | RS1032/1038 same-candidate legacy declaration and unrelated ledger parity | Partial: independent historical-package comparison remains outstanding |
| MA19 | RS1032 and subsequent deterministic replay | Bounded observed |
| MA20 | RS1032 fixture and Discovery dependency not loaded | Partial: independently observable constructor side-effect sentinel remains outstanding |

MA15 retains both physical row and typed unsupported fact without selection. The TypeDef row matches the typed fact; Param retains historical Excluded/attribute-not-in-v1-policy and typed Unsupported/method-attribute-owner-unsupported. The independently observed legacy Param fact equals its ledger; both policy witnesses are required by the retained probe. The difference follows reader projection precedence, not a change to the frozen producer contract.

The producer source observation and the bounded synthetic recipient matrix do not establish complete independent recipient qualification. Before admission, add the explicit MA20 observable side-effect negative and independent MA18 historical-package comparison (or explicitly document any unavailable historical authority and retain the gate). Separately, RS632 requires actual Math source/assembly/public-API delta review against the suspended M13 snapshot and requalification of the existing VERIFY leaf before admission; this run does not attempt it. Do not equate exact package recovery or the selected method facts with a normalized Math registry, semantic permission, runtime binding or scientific correctness.

## Preservation and next action

No production change, dependency migration, package publication, AgentCallable/BrokerReady or operational admission, no HOLD release and no project-node status transition. M13-W01-C03 and downstream gates stay blocked; M17-W02 remains in-progress. Next: independently qualify the observable constructor side-effect sentinel against the retained candidate, preserving the legacy and Math-delta gates.
