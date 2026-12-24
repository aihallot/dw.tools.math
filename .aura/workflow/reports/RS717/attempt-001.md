# RS717 Attempt 001 Payload Operations

- Operations: 29
- Changed: 5
- No change: 0
- Verified: 24
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS716/attempt-001.json` | run=RS716 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS716/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS716/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS716/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS716/attempt-001.json` | pointer=/validations/1/Id |
| 6 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS716/attempt-001.json` | pointer=/validations/1/ExitCode |
| 7 | `require.json-value-equals` | Verified | `.workflow/runs/RS716/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=in-progress |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01 state=in-progress |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01 state=done |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C02 state=done |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03 state=in-progress |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1 state=in-progress |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-R state=done |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-G state=done |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-V state=in-progress |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04 state=not-ready |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=not-ready |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 24 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 25 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM16ElectricalPackageCandidates.cs` | bytes=19806 |
| 26 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M16ElectricalBinaryConsumer.cs` | bytes=28022 |
| 27 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m16-electrical-diagnostic-package-consumer-rs717.md` | bytes=5113 |
| 28 | `files.replace-from-staged` | Changed | `README.md` | bytes=18369 |
| 29 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS716/attempt-001.json`
- Summary: run=RS716 attempt=1 lineage=exact
- After SHA-256: `cafbc45e1a2221aeb882d2eb72cfe4fd703be4f3c311ad3c00c5ce6d62ad839c`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS716/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS716/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS716/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS716/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS716/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 7. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS716/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=in-progress
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01 state=in-progress
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01 state=done
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C02 state=done
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03 state=in-progress
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1 state=in-progress
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-R state=done
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-G state=done
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-V state=in-progress
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04 state=not-ready
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=not-ready
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 24. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 25. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM16ElectricalPackageCandidates.cs`
- Summary: bytes=19806
- After SHA-256: `f40f4432c7e391cf19f947a00d97e9a41ce9f7a3d6a8abd93c3f2646d10a610e`

## 26. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M16ElectricalBinaryConsumer.cs`
- Summary: bytes=28022
- After SHA-256: `3f33b838d3b39ab624c51eb772fb9b93753273aa79615ea279fe3fda3b1c7e41`

## 27. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m16-electrical-diagnostic-package-consumer-rs717.md`
- Summary: bytes=5113
- After SHA-256: `264ce5de285c904e3249d51d323a1699be5b333435bfd878dc06d0b9e07adb3b`

## 28. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=18369
- Before SHA-256: `05730aaf78b2b1026424fd798dfd793baf9c8d09797a94b805ed0faa895e34c7`
- After SHA-256: `6c6c5e29bc0636abe414f1e872767aab2c1742600b4e68dbcbb509be2155b930`

## 29. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `28fa9980f4065a625a0e2f7070f4c17d6aca9900fe646d27a91e20e8cbaea467`
- After SHA-256: `b15b1cd65f2646526d9c6d50fd9c2281efccf6bde0b54aa2a861366c59ea0217`

