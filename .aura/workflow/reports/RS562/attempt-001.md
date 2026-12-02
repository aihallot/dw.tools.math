# RS562 Attempt 001 Payload Operations

- Operations: 20
- Changed: 15
- No change: 0
- Verified: 5
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS561/attempt-001.json` | run=RS561 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02 state=in-progress |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03 state=done |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 6 | `files.replace-from-staged` | Changed | `README.md` | bytes=14095 |
| 7 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs` | bytes=67823 |
| 8 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9AssessaPublishedHandoff.cs` | bytes=5241 |
| 9 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs` | bytes=3343 |
| 10 | `files.replace-from-staged` | Changed | `docs/planning/ValidateAssessaM9Admission.cs` | bytes=43404 |
| 11 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM10MigrationAdmission.cs` | bytes=97584 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs` | bytes=61444 |
| 13 | `files.replace-from-staged` | Changed | `docs/planning/ValidateMath20Admission.cs` | bytes=494105 |
| 14 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12AotIrConsumer.cs` | bytes=6844 |
| 15 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M12AotIrConsumer.cs` | bytes=3030 |
| 16 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-aot-ir-red-baseline-rs562.md` | bytes=1097 |
| 17 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 18 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M12-W02-C04 ready->in-progress |
| 19 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1 ready->in-progress |
| 20 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-R ready->in-progress |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS561/attempt-001.json`
- Summary: run=RS561 attempt=1 lineage=exact
- After SHA-256: `8b279afc4602394fa460cbb2bf3e23ca3ad2a20598036a9bb3289090258c531c`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02 state=in-progress
- After SHA-256: `67589ed89d9d1b804cb05c2f1970144201b289ec4260d16b89c1fd955f728b3d`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C03 state=done
- After SHA-256: `67589ed89d9d1b804cb05c2f1970144201b289ec4260d16b89c1fd955f728b3d`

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
- Summary: bytes=14095
- Before SHA-256: `06fb8b4f4d99e7e73ddf2406eb0233b97d3e0dd6daf7411f6e65634c0b5fee8e`
- After SHA-256: `fccc9e8690acab7344643bd306a1cec994334574a9014d86eed178685542292d`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs`
- Summary: bytes=67823
- Before SHA-256: `39bd8d24809616eb3f29f466c83be33248deb7b6159900fe07520895f5b31c09`
- After SHA-256: `5acdb4ed7ab2acab3a31423151c5f7bc2454efa469d29e56cdb464771537ec43`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9AssessaPublishedHandoff.cs`
- Summary: bytes=5241
- Before SHA-256: `67c5e9b6c5e71b3c567c3ade73e02388dd0dbbd7738cd294cdf4e4dc1c9f1025`
- After SHA-256: `caf7724086ea7938ba30ce595eb5821b370414b1d06de164d77ddc0d3160d9ab`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs`
- Summary: bytes=3343
- Before SHA-256: `e442928ce83ea0dafac8a548ca4274d01be12eadd0dcd6a700664182efbd8aa1`
- After SHA-256: `658fd46125c57f8e2779f28bc613feb3f53473c93950addd03cd63a386feb6b1`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateAssessaM9Admission.cs`
- Summary: bytes=43404
- Before SHA-256: `cd71aee205654984266a97d177c0d47aa729f8a1c4d676b0cd89394fcca668fc`
- After SHA-256: `799a51072c0be902c86e968d2806b1be33f6f33eac66bc5470f5d047164b6eb1`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM10MigrationAdmission.cs`
- Summary: bytes=97584
- Before SHA-256: `7cedf1d719337082bce447acf72bfbf1895a05b1874b9b08763445b7d7b06d9c`
- After SHA-256: `a5c4321e82b4b11ab810c47cbea81daa7ea8fe08c05ce2d1f1b3c4a9a395952c`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs`
- Summary: bytes=61444
- Before SHA-256: `496b8927ea61609759e4c1876f660866716ceb2f05f591f4b526090e79ffd16b`
- After SHA-256: `c62a08ac2b107aa81e737c4b86a225bdd2bcdd3abc16fdcae4aea20fd810f3cf`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateMath20Admission.cs`
- Summary: bytes=494105
- Before SHA-256: `93b397fa617518ddb9dc42be9b96c213ef9a487581c4f47941879dba845e9c72`
- After SHA-256: `6f0789c9d8c9c6280c22c6d6beec55ac12f96c17bb6ce750e8fba0fbbd05f6c5`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12AotIrConsumer.cs`
- Summary: bytes=6844
- After SHA-256: `bcff407addbe8f09af2a529b63a7a36e628d4a630c4f9444daf872e07e899921`

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M12AotIrConsumer.cs`
- Summary: bytes=3030
- After SHA-256: `5565b90fc56ef388dc370dc86d81da9c1db5c97f7bd1d91748db416730e27658`

## 16. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-aot-ir-red-baseline-rs562.md`
- Summary: bytes=1097
- After SHA-256: `e6e774371e90792773c8e6ec8cb3f9720749cbeda814513213004fcdda14916c`

## 17. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `27fdeabf3fdf4db6c3f2d97f8662859765d0193da8ee15a071172d948dd6f099`
- After SHA-256: `a747c6e926bd12c57181b4e9c27c758c1551495f592718a0fe44042765d39edd`

## 18. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04 ready->in-progress
- Before SHA-256: `67589ed89d9d1b804cb05c2f1970144201b289ec4260d16b89c1fd955f728b3d`
- After SHA-256: `9ab92f6e883d6d9be98f96fab833caa20a7084f80afbd98b411e27be680eaa7d`

## 19. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1 ready->in-progress
- Before SHA-256: `9ab92f6e883d6d9be98f96fab833caa20a7084f80afbd98b411e27be680eaa7d`
- After SHA-256: `b8acb769c575e1f97867e70dd49b112ebd18b51085502a4bc81199f89926cbe7`

## 20. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1-R ready->in-progress
- Before SHA-256: `b8acb769c575e1f97867e70dd49b112ebd18b51085502a4bc81199f89926cbe7`
- After SHA-256: `17730626606a1d23099c380c3eeeaed3b36751665263e93008cdd997620b185e`

