# RS520 Attempt 001 Payload Operations

- Operations: 18
- Changed: 13
- No change: 0
- Verified: 5
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS519/attempt-001.json` | run=RS519 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-R state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-G state=in-progress |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 6 | `files.replace-from-staged` | Changed | `README.md` | bytes=13360 |
| 7 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs` | bytes=67823 |
| 8 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9AssessaPublishedHandoff.cs` | bytes=5241 |
| 9 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs` | bytes=3343 |
| 10 | `files.replace-from-staged` | Changed | `docs/planning/ValidateAssessaM9Admission.cs` | bytes=43404 |
| 11 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM10MigrationAdmission.cs` | bytes=97584 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs` | bytes=61444 |
| 13 | `files.replace-from-staged` | Changed | `docs/planning/ValidateMath20Admission.cs` | bytes=389951 |
| 14 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.numerics/NumericalMatrices.cs` | bytes=11101 |
| 15 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.numerics.tests/M12NumericalOutputAllocationIntegrationTests.cs` | bytes=4485 |
| 16 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12IntegratedOutputAllocation.cs` | bytes=18962 |
| 17 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-numerical-output-allocation-integration-rs520.md` | bytes=1663 |
| 18 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS519/attempt-001.json`
- Summary: run=RS519 attempt=1 lineage=exact
- After SHA-256: `e93708740f1e9244a42a018538c9d66f5c09d11b13e9430e6cfb74c6c0acc3ce`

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
- Summary: bytes=13360
- Before SHA-256: `c71d532bfb32dabb5472c9b54db89f2452d43c32a8a1ac0dca3cd689ef1104e9`
- After SHA-256: `3f8d23941c31e75b360da6559a5aec5e332c3c217a25dd9546eae4038fa7be13`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs`
- Summary: bytes=67823
- Before SHA-256: `3259caa1c93456dd29eef4644cbbcfd79929584839b4cb7c13aaf4dee5c3587c`
- After SHA-256: `ef667d8e96a2307482fdcb6d43ac9743e47fc6c923f26f15a3f75a2c8d2e6408`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9AssessaPublishedHandoff.cs`
- Summary: bytes=5241
- Before SHA-256: `2babeafc8335933fe09eb1b546be3ae5a74bbc90700f790480e1a059d7af390c`
- After SHA-256: `7ef199bf1e50bcc51c0a6bcf5ea3abf2beaf9c5cf4cb343ab65656785cb0ac77`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs`
- Summary: bytes=3343
- Before SHA-256: `c85ddcb89566cfe646a93d4340de1a3fe76cc62dbbef8a920cd5dc92fcefe6f7`
- After SHA-256: `002793f2e365114731d82de7990db98d193954e2341e0cf2b961bcab6f3834be`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateAssessaM9Admission.cs`
- Summary: bytes=43404
- Before SHA-256: `e6d42c731231ae1d76346d4e878e3a783225ac4c68515e9cd217a607506957b1`
- After SHA-256: `b3645d2b6016db9f99e2bf1a10c786b0313c836a4d8fee8785379ccd6969e0e8`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM10MigrationAdmission.cs`
- Summary: bytes=97584
- Before SHA-256: `7f4084ba9c3e4b9553a2a2720f0b3891fbae8704a80c76c5938fe847cd9602d7`
- After SHA-256: `5af4d63103d07dd8cdd5b66d803236134a0446f147d18e6a5446fd68b7edee49`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs`
- Summary: bytes=61444
- Before SHA-256: `da4c67f3dec3fcc01d56c7daa628dde8f7f629f3ed9120073601fc3709414b0e`
- After SHA-256: `6b7d3791c0c451fd8e92099460871615f82168d1463deadfa6f4b3d04bc3fbd3`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateMath20Admission.cs`
- Summary: bytes=389951
- Before SHA-256: `6a451cbc1fbb9acfe7ff3409038abd758de7b56cc69d0650d50d67f26029c2a2`
- After SHA-256: `12156c733017ae940992ebe850df1b16956eca221277f5765ac10a33ec37cf74`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.numerics/NumericalMatrices.cs`
- Summary: bytes=11101
- Before SHA-256: `51ae884bc08b82682cc1d278e9f4b473b46b53fbada41184708b01494ab9c3f3`
- After SHA-256: `e11b5d200880e7e2796011e47b140da3e21cc1e1dc938e9600d772c1e0e41bfe`

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.numerics.tests/M12NumericalOutputAllocationIntegrationTests.cs`
- Summary: bytes=4485
- After SHA-256: `5b4b98e15f37428ca49d6511860aab9aeed1b3394463f421a66420cb1456f740`

## 16. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12IntegratedOutputAllocation.cs`
- Summary: bytes=18962
- After SHA-256: `5bd46e0601d50c690fcdd83892e2038aebf3db12c7aac9257735fabc8286dfd3`

## 17. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-numerical-output-allocation-integration-rs520.md`
- Summary: bytes=1663
- After SHA-256: `f94fdc37aa179820852ad92471143c60091346fb38ceee5ea01741d435c1a39d`

## 18. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `648cd46dcb02efdad329b9be6dd052408d1ddedd5b71679557e9ce583f119b6e`
- After SHA-256: `c5a263b67a28b9acb9a1e020170a29a0e0a32addd9dd929c70019ed5131a93a1`

