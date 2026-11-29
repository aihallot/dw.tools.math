# RS463 Attempt 001 Payload Operations

- Operations: 22
- Changed: 12
- No change: 0
- Verified: 10
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS462/attempt-001.json` | run=RS462 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M10 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M11 state=done |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W01-C02 state=done |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W01-C03 state=in-progress |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W01-C03-T1 state=in-progress |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W01-C03-T1-R state=done |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W01-C03-T1-G state=in-progress |
| 9 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 10 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 11 | `files.replace-from-staged` | Changed | `README.md` | bytes=12945 |
| 12 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs` | bytes=67823 |
| 13 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9AssessaPublishedHandoff.cs` | bytes=5241 |
| 14 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs` | bytes=3343 |
| 15 | `files.replace-from-staged` | Changed | `docs/planning/ValidateAssessaM9Admission.cs` | bytes=43404 |
| 16 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM10MigrationAdmission.cs` | bytes=97584 |
| 17 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs` | bytes=61444 |
| 18 | `files.replace-from-staged` | Changed | `docs/planning/ValidateMath20Admission.cs` | bytes=177806 |
| 19 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12QuantitiesCompatibility.cs` | bytes=50360 |
| 20 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-linear-algebra-budget-rs463.md` | bytes=3129 |
| 21 | `files.replace-from-staged` | Changed | `docs/engineering/m12-binary64-conversion-evidence-rs462.json` | bytes=6147 |
| 22 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS462/attempt-001.json`
- Summary: run=RS462 attempt=1 lineage=exact
- After SHA-256: `932e67b6967adab5f7019e5ce8bcee9b77ae93842ae685dde0eff213f51ff3e1`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M10 state=done
- After SHA-256: `de13b9449eaa5d24cf59905bfc3735f4276ebc6ff124581484ede4c710f67505`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M11 state=done
- After SHA-256: `de13b9449eaa5d24cf59905bfc3735f4276ebc6ff124581484ede4c710f67505`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W01-C02 state=done
- After SHA-256: `de13b9449eaa5d24cf59905bfc3735f4276ebc6ff124581484ede4c710f67505`

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W01-C03 state=in-progress
- After SHA-256: `de13b9449eaa5d24cf59905bfc3735f4276ebc6ff124581484ede4c710f67505`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W01-C03-T1 state=in-progress
- After SHA-256: `de13b9449eaa5d24cf59905bfc3735f4276ebc6ff124581484ede4c710f67505`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W01-C03-T1-R state=done
- After SHA-256: `de13b9449eaa5d24cf59905bfc3735f4276ebc6ff124581484ede4c710f67505`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W01-C03-T1-G state=in-progress
- After SHA-256: `de13b9449eaa5d24cf59905bfc3735f4276ebc6ff124581484ede4c710f67505`

## 9. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 10. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=12945
- Before SHA-256: `3cdf5526b4b88d6d747ec07e802fe606c0b616c60a52ebef6c554df8733b2613`
- After SHA-256: `4be3a4d68a15a12d5c2500cc83eb479af4a04c1f7a5a6e3a15dc4bafe97b2520`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs`
- Summary: bytes=67823
- Before SHA-256: `101c005ca6e0d7162dd91cc6d61ead4f24f9ec75dfeab0ea3fdffc68518cad98`
- After SHA-256: `bccccacf31950be8607fa93a3ca2c1b3cc5a9e9d3d642d02b3da99f24278ed60`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9AssessaPublishedHandoff.cs`
- Summary: bytes=5241
- Before SHA-256: `27caed3c4a8f60a451c1fde08838e596bc22f82f5e28448e7d9c976f1b9915a8`
- After SHA-256: `46304cf5ced050b67ebb8170174d39e11e0bbbf517f10799590ab104c3b785b1`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs`
- Summary: bytes=3343
- Before SHA-256: `87340f926cda39806693383e388bf875ae8fe78d28c306aa80b5f0d6c403217b`
- After SHA-256: `084835fd60fbdda0b678ad5409949b4cc6fdccc78b468ac1dfd2eadfb551992a`

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateAssessaM9Admission.cs`
- Summary: bytes=43404
- Before SHA-256: `cbc2c7e99540d656d927c360a9c1038e8a138ace54be57ac965f995a99bc68e1`
- After SHA-256: `ad8a42b7f113d4d2e750cf75a294ff9d9429e5d9875d8f525468add824c7290f`

## 16. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM10MigrationAdmission.cs`
- Summary: bytes=97584
- Before SHA-256: `ad2fc57baafbf4e9cdac2791e25924c42c428daac2a7a9c30f478231397a9794`
- After SHA-256: `7b7dcec6e105faaf27243f6650e942285c37bb3a69925aa4afd2310106538402`

## 17. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs`
- Summary: bytes=61444
- Before SHA-256: `0fef6cea03a52542377335c07012df52818864839cd606a2d2e4198db1f550dc`
- After SHA-256: `33e0aa94521fb8975e19edf0d129168ee4954bd84c9a81131948d826128039f3`

## 18. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateMath20Admission.cs`
- Summary: bytes=177806
- Before SHA-256: `8e75434bdcf1bb9cd11a5f3f14cfd2413d0c040a67fa8eaef17633fccef86ce8`
- After SHA-256: `498f248ea5acbe3784a6b99b66466acb6ad02fee01a4ecb3d397e78f52cde22a`

## 19. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12QuantitiesCompatibility.cs`
- Summary: bytes=50360
- Before SHA-256: `2be75c7818742bb134de8c42edc9eeee3d6c8f3b19298dc9bb6aa6380e8f3260`
- After SHA-256: `0cce18293be4532d85c5e090d40ad06c809de5c83f123befaa8ab5927eef1bcb`

## 20. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-linear-algebra-budget-rs463.md`
- Summary: bytes=3129
- After SHA-256: `d1eab3716f4ba26310f10ed4ab6764794e0fb1f78b46489aa3c8694b8a33fc27`

## 21. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-binary64-conversion-evidence-rs462.json`
- Summary: bytes=6147
- After SHA-256: `8e90b2074e9cfa95c85a7b0f401fa0ec88ef63de94f33872e506ad50aa33a962`

## 22. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `6f497b4a1c5e06cc7abcd5108503c446df2475f99edc6e98f8b478c57544588d`
- After SHA-256: `29c101d7abac53c429db7c0d646b45e90f008440b9265b4628349bce700351e1`

