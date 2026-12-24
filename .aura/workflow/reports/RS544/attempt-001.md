# RS544 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS543/attempt-003.json` | run=RS543 attempt=3 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=328463 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-source-generated-json-evidence-rs543.json` | bytes=777 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-source-generated-json-retained-verification-rs544.md` | bytes=933 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS543/attempt-003.json`
- Summary: run=RS543 attempt=3 lineage=exact
- After SHA-256: `b0ae3a447778b399232b4a43488f8aab78f0563e094687e16dcc0768200efcae`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C03-T1-G state=in-progress
- After SHA-256: `0b6c73e93350b149d6fb294eb3b09dea357a630c801abfe095a4ad8c71eeeb6f`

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
- Summary: bytes=328463
- Before SHA-256: `e575cd70208ccc527ac02569df1449156b4fc525a3d4a5fd1fd79da96436106f`
- After SHA-256: `46d2714ac34f1f7b68d35e6ed31c91d9f52bf90300ff43b4a0979a83569497cf`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-source-generated-json-evidence-rs543.json`
- Summary: bytes=777
- After SHA-256: `4aac4ded1aa3f6cec0e0a2a795497b8fc43a2a53288132379943df4b2bdc4b28`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-source-generated-json-retained-verification-rs544.md`
- Summary: bytes=933
- After SHA-256: `daa651476a640233604e86dd0d0aa56584695155847f6ffda283e48190e655ae`

