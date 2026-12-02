# RS587 Attempt 001 Payload Operations

- Operations: 16
- Changed: 12
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS586/attempt-001.json` | run=RS586 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C01-T1-A state=done |
| 3 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `README.md` | bytes=15393 |
| 6 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs` | bytes=67823 |
| 7 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9AssessaPublishedHandoff.cs` | bytes=5241 |
| 8 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs` | bytes=3343 |
| 9 | `files.replace-from-staged` | Changed | `docs/planning/ValidateAssessaM9Admission.cs` | bytes=43404 |
| 10 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM10MigrationAdmission.cs` | bytes=97584 |
| 11 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs` | bytes=61444 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/ValidateMath20Admission.cs` | bytes=566997 |
| 13 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-discovery-observation-closure-rs587.md` | bytes=1185 |
| 14 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 15 | `project-plan.converge-node-to-done` | Changed | `.aura/workflow/plan/project.json` | node=M13-W01-C01-T1-B in-progress->implemented->validated->done |
| 16 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M13-W01-C01-T1-C not-ready->ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS586/attempt-001.json`
- Summary: run=RS586 attempt=1 lineage=exact
- After SHA-256: `200d86b5776c8847b08d261a9b971b7e00e44f7715367e2e20149a68f901af3e`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C01-T1-A state=done
- After SHA-256: `8531168aeebdaa931d29668f0fd0fbe496ace31119807af9607365b0914108e9`

## 3. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=15393
- Before SHA-256: `14373d75d2b44210d949c50038169aca09bf86b906f0a9d0a4e650e06abe1103`
- After SHA-256: `b1fb37f7168c92244c40c776893343dce317ea2739b415010691b7d1a7528035`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs`
- Summary: bytes=67823
- Before SHA-256: `eb12e02878c2fb7197597440b92ce1bca2311267f68f00ec9f6b465347913671`
- After SHA-256: `4f33eb310981fee1c9624039296b9f80dae3c5ac7345f8af4e0ce649f75249c6`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9AssessaPublishedHandoff.cs`
- Summary: bytes=5241
- Before SHA-256: `745f3b4ee218fa50c290d06824c0c6b1788b80a9b3e6c8f48eb23e8432d24618`
- After SHA-256: `a9bdfa4560d7805412cabc01be6c5d732d1a7c96a1c60cb4c63ce91c8ba5e6fd`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs`
- Summary: bytes=3343
- Before SHA-256: `61f979ed90de0a07e02d2e6b432401f549e28069d4313b5ccb8fc31be59b31c4`
- After SHA-256: `bd663badb7c1b1fcaa8fd4f4e2d00c3eb6faaa61dd99482fe13261f679567f72`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateAssessaM9Admission.cs`
- Summary: bytes=43404
- Before SHA-256: `5b5aaf39ff359ad67b47b3db2cc1d31b9e69d834d13da87d7d46d0e3f736b9ca`
- After SHA-256: `db8bf89ad3d7fab6ffb723dbc52df863d549195ecfbde0dd2afbebfd9a10f666`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM10MigrationAdmission.cs`
- Summary: bytes=97584
- Before SHA-256: `f4757a51e5007674115be00351db2d96eb2460c0fb6eb0d0ad764124522dd4e9`
- After SHA-256: `632bc22faebfff43b9e49bc38401de726996455ba8fe4d511446c70758660a7d`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs`
- Summary: bytes=61444
- Before SHA-256: `3319003f7a58333f9ec19358ba931742afb9caf8b274afa6fb65d43c6d3d84d1`
- After SHA-256: `bd8fe41501cd41ae9470498f2c8ba533ac4cde9c7f955b3c163fe74c4e70c56d`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateMath20Admission.cs`
- Summary: bytes=566997
- Before SHA-256: `ef0b1035b21f516ba840bfb57bee20387e8db2b99453034d7cdfa30663c4f12f`
- After SHA-256: `25155151feaacb44a711817f958ded41bf1026faabbabe74a3d025bf9df4e5ea`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-discovery-observation-closure-rs587.md`
- Summary: bytes=1185
- After SHA-256: `d1e76d51bd4f5ebff3e9636111fb7736eef00873b7f79f455980931a4711a9bd`

## 14. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `7a7c79487cf0515211bb98b159a54c917fd5d8a1485cd98224d14bb9372f190c`
- After SHA-256: `24fa6814fdbab8bf1f5e8d5320abc508df08d49374d45c4ef2fd6bbc7cc6f00a`

## 15. `project-plan.converge-node-to-done`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C01-T1-B in-progress->implemented->validated->done
- Before SHA-256: `8531168aeebdaa931d29668f0fd0fbe496ace31119807af9607365b0914108e9`
- After SHA-256: `357998bac7d7fe5fb98f512f3f56241c1f5ad4a0ea70578356377ef050b5a197`

## 16. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C01-T1-C not-ready->ready
- Before SHA-256: `357998bac7d7fe5fb98f512f3f56241c1f5ad4a0ea70578356377ef050b5a197`
- After SHA-256: `24f0d71a3f316a3cbb83c504c4243da5ec23398bbc8d1c0b866ea3ee089e99b2`

