# RS506 Attempt 001 Payload Operations

- Operations: 17
- Changed: 12
- No change: 0
- Verified: 5
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS505/attempt-001.json` | run=RS505 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-R state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-G state=in-progress |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 6 | `files.replace-from-staged` | Changed | `README.md` | bytes=13344 |
| 7 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs` | bytes=67823 |
| 8 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9AssessaPublishedHandoff.cs` | bytes=5241 |
| 9 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs` | bytes=3343 |
| 10 | `files.replace-from-staged` | Changed | `docs/planning/ValidateAssessaM9Admission.cs` | bytes=43404 |
| 11 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM10MigrationAdmission.cs` | bytes=97584 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs` | bytes=61444 |
| 13 | `files.replace-from-staged` | Changed | `docs/planning/ValidateMath20Admission.cs` | bytes=349687 |
| 14 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12ExactQuantileSelection.cs` | bytes=22677 |
| 15 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M12ExactQuantileCorpus.cs` | bytes=9018 |
| 16 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-exact-quantile-selection-experiment-rs506.md` | bytes=2769 |
| 17 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS505/attempt-001.json`
- Summary: run=RS505 attempt=1 lineage=exact
- After SHA-256: `eea4c6f072b7698421e7ffd8098b8e244dfa86bc579ff19192c0bd8566a8e329`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C02-T1-R state=done
- After SHA-256: `14ae52fefc8e5b088ba6b023dadac0c5525cc27784eb50736ef00e47c324691c`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C02-T1-G state=in-progress
- After SHA-256: `14ae52fefc8e5b088ba6b023dadac0c5525cc27784eb50736ef00e47c324691c`

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=13344
- Before SHA-256: `d509e79d1fea21af971c6413efca7a2391d0995b0639caac3f2a10ece82b07bf`
- After SHA-256: `5f803a437952cf2a61647e7dfef3a9437246a2b9b559cf1afe475e422a9b1068`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs`
- Summary: bytes=67823
- Before SHA-256: `166479a79d9c6f1d4d47098757f8681a6caf6e8dd7060bb4b412967e2a035954`
- After SHA-256: `53a6b11f18b1096604c6a54d4912ab99aa4fbaf5865bb5ce29131a6b007749d2`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9AssessaPublishedHandoff.cs`
- Summary: bytes=5241
- Before SHA-256: `fec417a0cdac4dd89e4d7ee13c36c1d29820703b45c357fd9867ca90490e1d15`
- After SHA-256: `8b8cf7e25f2a0d19d5a7e80dae7888ccc7e9b9e489b628f543bc624113e17919`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs`
- Summary: bytes=3343
- Before SHA-256: `7033a9e6ead5793874ffdb696ae143a025fa07e9a827a023b2732ca67114b629`
- After SHA-256: `c799fdd3f3709dd4d7119f120418abd5339c5dc63b75e5c51c8fa4fe3a608672`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateAssessaM9Admission.cs`
- Summary: bytes=43404
- Before SHA-256: `2d5cc5061766b1e39535f27c7deb867ddd4032adf73e01310561aa23944fbe3a`
- After SHA-256: `a05cc5f2ec667836fb907f849dc216e86b698a44456e961746cbe2f1a135ff8a`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM10MigrationAdmission.cs`
- Summary: bytes=97584
- Before SHA-256: `5be438ba8b6b7d6851f8c5d270d7492b82bd27e544cf6e6867bfdcd36bb52463`
- After SHA-256: `579ab7ec6d30432bccaaa7badffc0998f4d0a23b35f7555b3827ffac54e8c088`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs`
- Summary: bytes=61444
- Before SHA-256: `4680642fd4ee3f6fa9b8e025cc30e244dff9b0194da10adab8df7dfb1b76e9fe`
- After SHA-256: `6b1c42dc1a63bd6dfac70363679d2600285fe2ce034a71347684bf41e917ee92`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateMath20Admission.cs`
- Summary: bytes=349687
- Before SHA-256: `452f6b617f2babadc76b4b441dfbae88e33284e94ff902e8fbc1f27734091797`
- After SHA-256: `4c28a63d2f339b4cf455e279459a8181ea1acbfeb910f92ce5876e5390ea7777`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12ExactQuantileSelection.cs`
- Summary: bytes=22677
- After SHA-256: `67d8b0218091ac0bb8987900e8fd285ef5f9d8327e2f8d037f70ca1a07a67753`

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M12ExactQuantileCorpus.cs`
- Summary: bytes=9018
- After SHA-256: `0b6dce20f18a543d58fc53f8600bcbe659c67adbd6751030cdfd4c55af9f6193`

## 16. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-exact-quantile-selection-experiment-rs506.md`
- Summary: bytes=2769
- After SHA-256: `275a0bc39c48799fd8e361f6d252ed113f976bd9b0fee577b07ba962d5890dcb`

## 17. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `76ddc2ccdc0131c1d8cff5ba60dacae429efd73a1c244afd3ea7f7d6174613ff`
- After SHA-256: `5d0d04bc6609e0888e0338ffcd1a06ef2dc7f9f53b46e6ff43e88c3a02f3c18a`

