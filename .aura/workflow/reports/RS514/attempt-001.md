# RS514 Attempt 001 Payload Operations

- Operations: 16
- Changed: 11
- No change: 0
- Verified: 5
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS513/attempt-001.json` | run=RS513 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-R state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-G state=in-progress |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 6 | `files.replace-from-staged` | Changed | `README.md` | bytes=13362 |
| 7 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs` | bytes=67823 |
| 8 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9AssessaPublishedHandoff.cs` | bytes=5241 |
| 9 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs` | bytes=3343 |
| 10 | `files.replace-from-staged` | Changed | `docs/planning/ValidateAssessaM9Admission.cs` | bytes=43404 |
| 11 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM10MigrationAdmission.cs` | bytes=97584 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs` | bytes=61444 |
| 13 | `files.replace-from-staged` | Changed | `docs/planning/ValidateMath20Admission.cs` | bytes=371330 |
| 14 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12ContiguousNumericalAccess.cs` | bytes=22429 |
| 15 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-contiguous-numerical-access-experiment-rs514.md` | bytes=2714 |
| 16 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS513/attempt-001.json`
- Summary: run=RS513 attempt=1 lineage=exact
- After SHA-256: `723822aef1a82008c63c15f3fcc470dad204347803037e7fdb77f52d658b02d5`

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
- Summary: bytes=13362
- Before SHA-256: `458e582b9ca518c2a3520c3cdb308c2be5ab368901f85422dfcee3431a42beaa`
- After SHA-256: `2e989d92c35b0225406b9d10284165d2f959eccffdcffc09eb2af91471a6bfb9`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs`
- Summary: bytes=67823
- Before SHA-256: `9ad17441e31c63af90a66e010384c82f328b71b6ba161bb5886c234d6a5b64e6`
- After SHA-256: `d590a06baa11c6e5ff736dd6031501c7cfa0cf15b2d8d170e9fd209e85f352a3`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9AssessaPublishedHandoff.cs`
- Summary: bytes=5241
- Before SHA-256: `55f28548ad56fd5e81b572231ffa821ca2410a0f092de1d8f712aebbdc1859ca`
- After SHA-256: `61653d4fbc30dcd56599c9b623bebaa671034f570421a985e20cc0754f22c9f3`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs`
- Summary: bytes=3343
- Before SHA-256: `e8075bdc70e49131a06006c084ac3774fd84ba591200a4ba39029d8ece414736`
- After SHA-256: `89425138cfba25f7fe0b5b6fb90a7409375907ac6cea53b08d9190a59f74a667`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateAssessaM9Admission.cs`
- Summary: bytes=43404
- Before SHA-256: `38dff8f3b914968f2f239963fad316c1e1442264dc45600979a7e388bce1050d`
- After SHA-256: `b074a490b170a896e9d0e2589f2816eb815d2647e601140bdd71ffc32376f824`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM10MigrationAdmission.cs`
- Summary: bytes=97584
- Before SHA-256: `69d7ca66b708f65c664957ca689bc7728fe38a998d55c1f0b9520ce64c34e8ec`
- After SHA-256: `f4b172d4a13196152bc593fd5db3a5173c70326023ceaf2b420d61dd9897a6c2`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs`
- Summary: bytes=61444
- Before SHA-256: `73401259f7a0feb80c8f6b98ee72a3b3cac718fedd4e90b4d121bfdd29f11059`
- After SHA-256: `a6c537070eceb07e3a1c2be18e8d0b90dc0329c10a5d18f804dd1924d843e77d`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateMath20Admission.cs`
- Summary: bytes=371330
- Before SHA-256: `4df84ba8d0e6482597e84251e84e2ff97e3887efc80ad566b441dc478c02ba6b`
- After SHA-256: `fcdf0e11d0640b99b627aead8ea24a348e81711479110edb7b97b48d6406c7ab`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12ContiguousNumericalAccess.cs`
- Summary: bytes=22429
- After SHA-256: `b827d52ab0295b6e93f82a65d7dd39d61616864c460e8ac1ef7984e54c27a3c4`

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-contiguous-numerical-access-experiment-rs514.md`
- Summary: bytes=2714
- After SHA-256: `28df8c3138f89ddbce064cf54eda8bf300286358e141271be85962a80c05bc19`

## 16. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `b478d868128442f235484a20d66688af8fe621e5ef5e01775e8c197e3da93c41`
- After SHA-256: `7ca5d48260d2f5bd07c843663fea93ffb8e2179d2fb06d136b4dd8d1211e69b4`

