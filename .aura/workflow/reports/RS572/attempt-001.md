# RS572 Attempt 001 Payload Operations

- Operations: 8
- Changed: 2
- No change: 0
- Verified: 6
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS571/attempt-001.json` | run=RS571 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-R state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-G state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-V state=not-ready |
| 5 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 6 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 7 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=433493 |
| 8 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-modernized-performance-comparison-rs572.md` | bytes=2954 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS571/attempt-001.json`
- Summary: run=RS571 attempt=1 lineage=exact
- After SHA-256: `fe4e2514da61c7080f46e48f39b5a8db94a204e38e5c51dbb76b0ad0e562f746`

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
- Summary: bytes=433493
- Before SHA-256: `520adebe72670ebd72c390424eaee19e7e1d6ac8426297b8a29dd82781c629fc`
- After SHA-256: `8811ff37fe0a6cfcb6934c72fd94f6faf09f974d4af02d3ad8687660b23412a5`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-modernized-performance-comparison-rs572.md`
- Summary: bytes=2954
- After SHA-256: `6449749182b392658beaf5a1bba0398d58ce95e2b7bc2008de43fc04c6893489`

