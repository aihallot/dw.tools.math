# RS537 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS536/attempt-001.json` | run=RS536 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-R state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=305941 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-sdk-feature-evidence-rs536.json` | bytes=1532 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-stable-sdk-retained-verification-rs537.md` | bytes=1014 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS536/attempt-001.json`
- Summary: run=RS536 attempt=1 lineage=exact
- After SHA-256: `41763ef468bfb0885445571408cdd8d928fc40a7947f9377c67126adfbde9a5e`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C03-T1-R state=in-progress
- After SHA-256: `e968abb057c20bd5138690c64d1d5c2d2cbddd45e6b3c94d766cfc755ca57e86`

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
- Summary: bytes=305941
- Before SHA-256: `62b6ed9dc0fafdbcf7c308da25449b72e33d8b88c5c5123003ef4ffc3dc5e973`
- After SHA-256: `86a6a7eea84ccea816f274525b775b27c25f3876d092a1b8eac73d53349d3cda`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-sdk-feature-evidence-rs536.json`
- Summary: bytes=1532
- After SHA-256: `7a64051f5add40db4136021e976ef716c8cf6181ba1154db2b4ba8edb02e0e13`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-stable-sdk-retained-verification-rs537.md`
- Summary: bytes=1014
- After SHA-256: `d1f06513d6194e9ec60f7d4be483e76e34c3c688946bde5c6b7aad542fdc05a6`

