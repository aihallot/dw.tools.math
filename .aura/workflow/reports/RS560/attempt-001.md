# RS560 Attempt 001 Payload Operations

- Operations: 19
- Changed: 13
- No change: 0
- Verified: 6
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS559/attempt-001.json` | run=RS559 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-R state=done |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-G state=done |
| 5 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 6 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 7 | `files.replace-from-staged` | Changed | `README.md` | bytes=14025 |
| 8 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs` | bytes=67823 |
| 9 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9AssessaPublishedHandoff.cs` | bytes=5241 |
| 10 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs` | bytes=3343 |
| 11 | `files.replace-from-staged` | Changed | `docs/planning/ValidateAssessaM9Admission.cs` | bytes=43404 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM10MigrationAdmission.cs` | bytes=97584 |
| 13 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs` | bytes=61444 |
| 14 | `files.replace-from-staged` | Changed | `docs/planning/ValidateMath20Admission.cs` | bytes=482208 |
| 15 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-ir-codecs-language-verification-closure-rs560.md` | bytes=932 |
| 16 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 17 | `project-plan.converge-node-to-done` | Changed | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-V in-progress->implemented->validated->done |
| 18 | `project-plan.converge-node-to-done` | Changed | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1 in-progress->implemented->validated->done |
| 19 | `project-plan.converge-node-to-done` | Changed | `.aura/workflow/plan/project.json` | node=M12-W02-C03 in-progress->implemented->validated->done |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS559/attempt-001.json`
- Summary: run=RS559 attempt=1 lineage=exact
- After SHA-256: `e01c87e95fadac9187903b659b332a4a221e939dcc3d5de8730a9f9d1fa2e7e9`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C02 state=done
- After SHA-256: `028e39eebfee26bcb9005fa84676089062c463520034ddf982748d94dd35b1cf`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C03-T1-R state=done
- After SHA-256: `028e39eebfee26bcb9005fa84676089062c463520034ddf982748d94dd35b1cf`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C03-T1-G state=done
- After SHA-256: `028e39eebfee26bcb9005fa84676089062c463520034ddf982748d94dd35b1cf`

## 5. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=14025
- Before SHA-256: `65723f0c805ac18cffa7504308a61ba8a5314a72c4fa4516c78badd08799172e`
- After SHA-256: `cdc1a25e5486281f402d0bb2d60076bd986cd15357c45f5b47e26eb7b73620e7`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs`
- Summary: bytes=67823
- Before SHA-256: `f3985ce5e6141a61c652558396f8734e616b19136736772bdcfc4b0865cfbc6c`
- After SHA-256: `19744d4eeb7127a293ca65477a44b01620609fb3bee5fda31a13fa531675764c`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9AssessaPublishedHandoff.cs`
- Summary: bytes=5241
- Before SHA-256: `0a79568506f4054723c66839ffb34cba6fd326c1f2c011548f7194945ef4a28d`
- After SHA-256: `3e6838c00eac548e5667e78d4d6a2f57445e3d65c641973214db199c95888b4d`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs`
- Summary: bytes=3343
- Before SHA-256: `03fb15d43fe4bcbb4b9c96cb9f956696c8f78ca3ac1d5b35f0e8f8c2b7c2179a`
- After SHA-256: `2195eb48083323fb77e14e5e009bf71f5ed636c2bb733e7c5c80d862cc865a27`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateAssessaM9Admission.cs`
- Summary: bytes=43404
- Before SHA-256: `b945932c226cc6e919a457e363277b0ef2870c6c87a53ad0091cbc2f400e3bfd`
- After SHA-256: `3c757a9f9063f5c30beb26251eedd997361cc6eee8a9c1cdef089ef40907ba36`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM10MigrationAdmission.cs`
- Summary: bytes=97584
- Before SHA-256: `ec0c9942515352a709e29ea543702714d5e3e91da70613fce491eb0f779fafdb`
- After SHA-256: `4f5eac6b494baee37459e8c5ce72976ff0b60bb09ad9f295bfa32817315c4f4d`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs`
- Summary: bytes=61444
- Before SHA-256: `60f57fc64c5d2aa890872d006838dd238f2b77fa9e125128387ae605502c7a40`
- After SHA-256: `6edbf993e7be44116d088c69669eaf7d14996b03ef53b1302a82782037c973bd`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateMath20Admission.cs`
- Summary: bytes=482208
- Before SHA-256: `4bf063f0b69ef3dba443e932bb29a62febea2e635c6b54a3b3adfc415525300d`
- After SHA-256: `1b409b11c92944cd224712d826bc8de15a14d4fc9586af27babb3f3a463b1a81`

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-ir-codecs-language-verification-closure-rs560.md`
- Summary: bytes=932
- After SHA-256: `4b191239e12d885b5e9ae553c72a18c5dc8c696d1f4c197312ee6f5b96fbac57`

## 16. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `55af12084ec64efc2be67560fab853585496feee07c4e56603cd43648c7e2f7f`
- After SHA-256: `cab62c781f7108009888f0bf10ee0bcf0291a5c297b9a04d821eeea24ef6cf56`

## 17. `project-plan.converge-node-to-done`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C03-T1-V in-progress->implemented->validated->done
- Before SHA-256: `028e39eebfee26bcb9005fa84676089062c463520034ddf982748d94dd35b1cf`
- After SHA-256: `7c2c4d443115f34b507e0c1d10c22f4444b50624509cc616a83ae27678962a6e`

## 18. `project-plan.converge-node-to-done`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C03-T1 in-progress->implemented->validated->done
- Before SHA-256: `7c2c4d443115f34b507e0c1d10c22f4444b50624509cc616a83ae27678962a6e`
- After SHA-256: `ca49467e25423134467c6f08d3fe50363b8a986bb4334a17eb58a0153c73bbaf`

## 19. `project-plan.converge-node-to-done`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C03 in-progress->implemented->validated->done
- Before SHA-256: `ca49467e25423134467c6f08d3fe50363b8a986bb4334a17eb58a0153c73bbaf`
- After SHA-256: `374a26f5be5bea56f3ae981085856728668725932361e3290aa81a5340321981`

