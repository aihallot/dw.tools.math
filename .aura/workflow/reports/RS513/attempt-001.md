# RS513 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS512/attempt-001.json` | run=RS512 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=148716 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-moments-merge-evidence-rs512.json` | bytes=5422 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-streaming-moments-merge-verification-rs513.md` | bytes=1860 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS512/attempt-001.json`
- Summary: run=RS512 attempt=1 lineage=exact
- After SHA-256: `6f00d7a5f3d13ff61c79d722fdfa64337d5f8ff7baf5c59d4f598cbcde498ef7`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C02-T1-G state=in-progress
- After SHA-256: `14ae52fefc8e5b088ba6b023dadac0c5525cc27784eb50736ef00e47c324691c`

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/VerifyM12RetainedBenchmark.cs`
- Summary: bytes=148716
- Before SHA-256: `26d5478fa681f6b51951fe77e19900b65a71e1c56a220631f6bcd53af013f514`
- After SHA-256: `00e74d8fe0fe75813d1c22ece6575a5aa741222af2bee000f9bebbebe34f1ce3`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-moments-merge-evidence-rs512.json`
- Summary: bytes=5422
- After SHA-256: `66d836fc758a8971fd835d120320783821cc3d360a05fbeb0f7ff2312b154a0d`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-streaming-moments-merge-verification-rs513.md`
- Summary: bytes=1860
- After SHA-256: `1847502d23381e0000f7070e5d2d415ca7690c3d277f2f413b2e85e504f33b54`

