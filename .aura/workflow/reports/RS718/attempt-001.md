# RS718 Attempt 001 Payload Operations

- Operations: 26
- Changed: 4
- No change: 0
- Verified: 22
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS717/attempt-001.json` | run=RS717 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS717/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS717/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS717/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.workflow/runs/RS717/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=in-progress |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01 state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01 state=done |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C02 state=done |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03 state=in-progress |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1 state=in-progress |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-R state=done |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-G state=done |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-V state=in-progress |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04 state=not-ready |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=not-ready |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 22 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 23 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM16ElectricalPackageCandidates.cs` | bytes=24319 |
| 24 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m16-electrical-retained-package-verification-rs718.md` | bytes=4714 |
| 25 | `files.replace-from-staged` | Changed | `README.md` | bytes=18433 |
| 26 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS717/attempt-001.json`
- Summary: run=RS717 attempt=1 lineage=exact
- After SHA-256: `c4bcc7e5e8b8da9fd67c81afbaf36d8503f07f2504f586aa93f4fb3f3947b0a7`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS717/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS717/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS717/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS717/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=in-progress
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01 state=in-progress
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01 state=done
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C02 state=done
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03 state=in-progress
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1 state=in-progress
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-R state=done
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-G state=done
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-V state=in-progress
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04 state=not-ready
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=not-ready
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `f385cf35575f1704ff312ad0413999854443c97ea565b1e8690ddc579f9bc2cf`

## 22. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 23. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/VerifyM16ElectricalPackageCandidates.cs`
- Summary: bytes=24319
- After SHA-256: `b30949b2cc3411e43ab1c276df927f17939fd761e58b46f33f2477f8299aafda`

## 24. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m16-electrical-retained-package-verification-rs718.md`
- Summary: bytes=4714
- After SHA-256: `614e4aab3d9e2dba90e3f03bfd348d1f81872ba29357bf92f27c894d7de338ca`

## 25. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=18433
- Before SHA-256: `6c6c5e29bc0636abe414f1e872767aab2c1742600b4e68dbcbb509be2155b930`
- After SHA-256: `925d2511ee35d37166aa15ecc98b9fe99a069628fcf7d2c68f67cf8ebd6530bb`

## 26. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `215179089a18ef59b3549d8e692ace9dd9d92c4fd894bdff66f345d8cd90914f`
- After SHA-256: `4dc8c304cf7eda9282712844feeab737cf425149dcd5c99d2c6df51df1bcd7d6`

