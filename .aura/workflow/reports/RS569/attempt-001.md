# RS569 Attempt 001 Payload Operations

- Operations: 8
- Changed: 2
- No change: 0
- Verified: 6
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS568/attempt-001.json` | run=RS568 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-R state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-G state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-V state=not-ready |
| 5 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 6 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 7 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=428237 |
| 8 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-aot-trimming-support-disposition-rs569.md` | bytes=3526 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS568/attempt-001.json`
- Summary: run=RS568 attempt=1 lineage=exact
- After SHA-256: `ee0fcd069d0dfba8fc820efa58aad7df8f15e5fcf2c5ff778717493e8cb6cae6`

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
- Summary: bytes=428237
- Before SHA-256: `611815463730f7ee53ef8654aeec5a5346a9c4147424863e8c29cff0bca646bf`
- After SHA-256: `520adebe72670ebd72c390424eaee19e7e1d6ac8426297b8a29dd82781c629fc`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-aot-trimming-support-disposition-rs569.md`
- Summary: bytes=3526
- After SHA-256: `d985a502bf3fe284ac35011439d53f1f23b97fa5a7dac4858cb11faa450b5c52`

