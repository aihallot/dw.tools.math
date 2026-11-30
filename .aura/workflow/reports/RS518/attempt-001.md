# RS518 Attempt 001 Payload Operations

- Operations: 17
- Changed: 12
- No change: 0
- Verified: 5
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS517/attempt-001.json` | run=RS517 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-R state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-G state=in-progress |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 6 | `files.replace-from-staged` | Changed | `README.md` | bytes=13378 |
| 7 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs` | bytes=67823 |
| 8 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9AssessaPublishedHandoff.cs` | bytes=5241 |
| 9 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs` | bytes=3343 |
| 10 | `files.replace-from-staged` | Changed | `docs/planning/ValidateAssessaM9Admission.cs` | bytes=43404 |
| 11 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM10MigrationAdmission.cs` | bytes=97584 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs` | bytes=61444 |
| 13 | `files.replace-from-staged` | Changed | `docs/planning/ValidateMath20Admission.cs` | bytes=383167 |
| 14 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12NumericalOutputAllocation.cs` | bytes=26369 |
| 15 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M12NumericalOutputOwnershipCorpus.cs` | bytes=6302 |
| 16 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-numerical-output-allocation-experiment-rs518.md` | bytes=2754 |
| 17 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS517/attempt-001.json`
- Summary: run=RS517 attempt=1 lineage=exact
- After SHA-256: `deb679f559a1776f89a364f8c1b3eeebf0a6109ee21abd20e1074a3b57f13d18`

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
- Summary: bytes=13378
- Before SHA-256: `09204e6aa8a8f2e69fbd30334c4996eb8af5c5c9807f8d159f3da82e796b58de`
- After SHA-256: `c71d532bfb32dabb5472c9b54db89f2452d43c32a8a1ac0dca3cd689ef1104e9`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs`
- Summary: bytes=67823
- Before SHA-256: `3d3be54cddd09890cfd44e3a39a26f685780b031ab804e72261cb2654310aa9f`
- After SHA-256: `3259caa1c93456dd29eef4644cbbcfd79929584839b4cb7c13aaf4dee5c3587c`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9AssessaPublishedHandoff.cs`
- Summary: bytes=5241
- Before SHA-256: `4e695b1b48562e30e4f7ae7675637de7f5cf99c3c3fa2d3fe0c376cf9dc9d263`
- After SHA-256: `2babeafc8335933fe09eb1b546be3ae5a74bbc90700f790480e1a059d7af390c`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs`
- Summary: bytes=3343
- Before SHA-256: `bb0393b9cd462b88be471de0cab7601b3e7a1006cdb8f33d216881c1d6f70cda`
- After SHA-256: `c85ddcb89566cfe646a93d4340de1a3fe76cc62dbbef8a920cd5dc92fcefe6f7`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateAssessaM9Admission.cs`
- Summary: bytes=43404
- Before SHA-256: `bd2353279cfa3f593c5d18cecf7a498c219c4dc127663c7cfba657c11cb74fef`
- After SHA-256: `e6d42c731231ae1d76346d4e878e3a783225ac4c68515e9cd217a607506957b1`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM10MigrationAdmission.cs`
- Summary: bytes=97584
- Before SHA-256: `a52b8f2086ed5a1be853806c5fb77e1b4fccdbc73e79c26b377dd9d2667137a3`
- After SHA-256: `7f4084ba9c3e4b9553a2a2720f0b3891fbae8704a80c76c5938fe847cd9602d7`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs`
- Summary: bytes=61444
- Before SHA-256: `00036cad9db2b0704c88d7b60f85a92eb41a0b31f476cab5cd5b013011c4a55f`
- After SHA-256: `da4c67f3dec3fcc01d56c7daa628dde8f7f629f3ed9120073601fc3709414b0e`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateMath20Admission.cs`
- Summary: bytes=383167
- Before SHA-256: `84110d453c39e2d192dfbc7f8194662ed9b3c064267a9984fdfad2f1c3b516b3`
- After SHA-256: `6a451cbc1fbb9acfe7ff3409038abd758de7b56cc69d0650d50d67f26029c2a2`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12NumericalOutputAllocation.cs`
- Summary: bytes=26369
- After SHA-256: `c14d80209d12a27f14a764b5403b9b9ccc1b76c4d9fb6b32402a2e54f9f949da`

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M12NumericalOutputOwnershipCorpus.cs`
- Summary: bytes=6302
- After SHA-256: `9607cf994377e03168b3671095179cb2ffdfb9dc65d17ef772d5e9eb60a05dca`

## 16. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-numerical-output-allocation-experiment-rs518.md`
- Summary: bytes=2754
- After SHA-256: `c079d7f4270eb87bfcd4bf69c34ed74baad5cbf42be90d63f86a3100a1023795`

## 17. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `a8f36031b9ace2e41712195cb290b1a8da49a68b3baef1829e0321714eb21515`
- After SHA-256: `9d345e1109e48c0b16b7e667e158615b086df011ee633cc54d15a2aa676305e0`

