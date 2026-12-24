# RS512 Attempt 001 Payload Operations

- Operations: 17
- Changed: 12
- No change: 0
- Verified: 5
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS511/attempt-001.json` | run=RS511 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-R state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-G state=in-progress |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 6 | `files.replace-from-staged` | Changed | `README.md` | bytes=13365 |
| 7 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs` | bytes=67823 |
| 8 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9AssessaPublishedHandoff.cs` | bytes=5241 |
| 9 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs` | bytes=3343 |
| 10 | `files.replace-from-staged` | Changed | `docs/planning/ValidateAssessaM9Admission.cs` | bytes=43404 |
| 11 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM10MigrationAdmission.cs` | bytes=97584 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs` | bytes=61444 |
| 13 | `files.replace-from-staged` | Changed | `docs/planning/ValidateMath20Admission.cs` | bytes=366125 |
| 14 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12MomentsMerge.cs` | bytes=17479 |
| 15 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M12MomentsMergeCorpus.cs` | bytes=10763 |
| 16 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-streaming-moments-merge-experiment-rs512.md` | bytes=3731 |
| 17 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS511/attempt-001.json`
- Summary: run=RS511 attempt=1 lineage=exact
- After SHA-256: `b84d9237cedffb45e53c3911b0dace75f53a751ea3736734cc7575857b721f63`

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
- Summary: bytes=13365
- Before SHA-256: `4c17a22c9fe8a7ae1355faac7189172d813a26fc44fbafa3b4225ec925f9f1c7`
- After SHA-256: `458e582b9ca518c2a3520c3cdb308c2be5ab368901f85422dfcee3431a42beaa`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs`
- Summary: bytes=67823
- Before SHA-256: `132344cbe2e50d0db920f361502f3251e5cb73fe418bac794a5192a13566155e`
- After SHA-256: `9ad17441e31c63af90a66e010384c82f328b71b6ba161bb5886c234d6a5b64e6`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9AssessaPublishedHandoff.cs`
- Summary: bytes=5241
- Before SHA-256: `50f369d4d1f9dca7dc0ea768093fc246b2d00fa1d0458a8228a6a0ad8498bccd`
- After SHA-256: `55f28548ad56fd5e81b572231ffa821ca2410a0f092de1d8f712aebbdc1859ca`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs`
- Summary: bytes=3343
- Before SHA-256: `ce3db9eb24e29965a2d52100d85ad280e67d6f98074914c8b2c3aef15af085bc`
- After SHA-256: `e8075bdc70e49131a06006c084ac3774fd84ba591200a4ba39029d8ece414736`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateAssessaM9Admission.cs`
- Summary: bytes=43404
- Before SHA-256: `b27c8536c4f944875538ee604e4f3bed5b588e33cc697ad2ca7c7891fb3c4e5a`
- After SHA-256: `38dff8f3b914968f2f239963fad316c1e1442264dc45600979a7e388bce1050d`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM10MigrationAdmission.cs`
- Summary: bytes=97584
- Before SHA-256: `c1e16ece9ef85b431b6ca24cbae87343f3c1e9067ac4e42325e2ada90680d42b`
- After SHA-256: `69d7ca66b708f65c664957ca689bc7728fe38a998d55c1f0b9520ce64c34e8ec`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs`
- Summary: bytes=61444
- Before SHA-256: `9fafbec8ca6478ad6708b9e94fcb75fb435c39d996dd4c542cc09f52f7e389e7`
- After SHA-256: `73401259f7a0feb80c8f6b98ee72a3b3cac718fedd4e90b4d121bfdd29f11059`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateMath20Admission.cs`
- Summary: bytes=366125
- Before SHA-256: `28c0060f4c39d2f090196f03d75a42cbe3bc5a96fb68a281fdefc9ed0f6498a9`
- After SHA-256: `4df84ba8d0e6482597e84251e84e2ff97e3887efc80ad566b441dc478c02ba6b`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12MomentsMerge.cs`
- Summary: bytes=17479
- After SHA-256: `6dedff91e5804f713bd1c5c207358a6d534d88650cdd76a6ec48b671d5c83120`

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M12MomentsMergeCorpus.cs`
- Summary: bytes=10763
- After SHA-256: `7cac138bcb0b6da09ee11dda184db9784dbbab8262bc061bd8089de245887bf7`

## 16. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-streaming-moments-merge-experiment-rs512.md`
- Summary: bytes=3731
- After SHA-256: `ae44cd382ef914f55daedddcae6ec00d28f23e538e48c9a4d268919230f66213`

## 17. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `0d92c7e125f671c6a164ed915d0f8870394374f8c08402573e96fe5e5e5c7bbf`
- After SHA-256: `8eee0734aac847fa2cec59635091ffa584e82a9eb14efa32fae560578f4e44fb`

