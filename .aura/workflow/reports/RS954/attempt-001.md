# RS954 Attempt 001 Payload Operations

- Operations: 21
- Changed: 5
- No change: 0
- Verified: 16
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS953/attempt-001.json` | run=RS953 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS953/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS953/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-confidence-interval-contract-rs954.md` | bytes=1208 |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/evidence/m17-confidence-interval-oracles-rs954.json` | bytes=1268 |
| 7 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17ConfidenceIntervalRedTests.cs` | bytes=923 |
| 8 | `files.replace-from-staged` | Changed | `README.md` | bytes=54353 |
| 9 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01 state=done |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02 state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1 state=in-progress |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-R state=in-progress |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-G state=not-ready |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-V state=not-ready |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS953/attempt-001.json`
- Summary: run=RS953 attempt=1 lineage=exact
- After SHA-256: `3ab0b5763c408b642927aebc6285579fa5fccde39939b5a7fe2f5ef231bbc7f8`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS953/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS953/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-confidence-interval-contract-rs954.md`
- Summary: bytes=1208
- After SHA-256: `e63a43113ac58cbd82481658bb21a78f0828a6a8fa38e3dde042fcdccb053b2f`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/evidence/m17-confidence-interval-oracles-rs954.json`
- Summary: bytes=1268
- After SHA-256: `9f76daf2a135d1cda41385ec9a94a603baee3b82e0c95778aea04c08b7819ee4`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17ConfidenceIntervalRedTests.cs`
- Summary: bytes=923
- After SHA-256: `5b8816b4c6048ac874ecb0de79dbd9b5cded311f2807cc8678453d34f2308586`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=54353
- Before SHA-256: `bb2e59a3547d93eb90440b7367f51287fa7c7f3e83b8a0c958e7c76bd97d2ce7`
- After SHA-256: `cdc871e5bbf26e96dd9c926265a558c126d16e4c544cad31f9dd9f4599828a70`

## 9. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `331f088fc2daad844982806ca278fd7d99dc1b1143804b9e69f217064d5d5ebd`
- After SHA-256: `626265f6ab94b80f7c12aa42adaab97f6cb16ecbfa1a2a0f46ad062e8893bca1`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01 state=done
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02 state=in-progress
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1 state=in-progress
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-R state=in-progress
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-G state=not-ready
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-V state=not-ready
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

