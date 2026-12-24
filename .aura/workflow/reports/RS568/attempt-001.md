# RS568 Attempt 001 Payload Operations

- Operations: 9
- Changed: 3
- No change: 0
- Verified: 6
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS567/attempt-001.json` | run=RS567 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-R state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-G state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-V state=not-ready |
| 5 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 6 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 7 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=422131 |
| 8 | `files.replace-from-staged` | Changed | `docs/engineering/m12-aot-analyzer-evidence-rs567.json` | bytes=1017 |
| 9 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-aot-analyzer-retained-verification-rs568.md` | bytes=1277 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS567/attempt-001.json`
- Summary: run=RS567 attempt=1 lineage=exact
- After SHA-256: `f2818888e4b7af0e2d710331397b9801806f56b2bf7bcb671d81e50ef99110c9`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1-R state=done
- After SHA-256: `bb4388abdffd54fe50aeafa3f1c094e5fad79e523357a776d13410470690b3f2`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1-G state=in-progress
- After SHA-256: `bb4388abdffd54fe50aeafa3f1c094e5fad79e523357a776d13410470690b3f2`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1-V state=not-ready
- After SHA-256: `bb4388abdffd54fe50aeafa3f1c094e5fad79e523357a776d13410470690b3f2`

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/VerifyM12RetainedBenchmark.cs`
- Summary: bytes=422131
- Before SHA-256: `600f0f0a241df5a487dec1af0c3cf587f3ab95c7fbf24b94768fbab471648c15`
- After SHA-256: `611815463730f7ee53ef8654aeec5a5346a9c4147424863e8c29cff0bca646bf`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-aot-analyzer-evidence-rs567.json`
- Summary: bytes=1017
- After SHA-256: `76e57ed7dad30cd43c724984776154e9ef936865f5034d289d97e7711b174cba`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-aot-analyzer-retained-verification-rs568.md`
- Summary: bytes=1277
- After SHA-256: `76559e1a09fd85d81385f3b94724eb23bc7791a8ef6fbd3f4827bea90ca7b5be`

