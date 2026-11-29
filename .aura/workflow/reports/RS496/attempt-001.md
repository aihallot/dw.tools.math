# RS496 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS495/attempt-001.json` | run=RS495 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-R state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=74856 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-quantile-evidence-rs495.json` | bytes=6135 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-quantile-baseline-verification-rs496.md` | bytes=2011 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS495/attempt-001.json`
- Summary: run=RS495 attempt=1 lineage=exact
- After SHA-256: `40593f1695ee70491c4bd3df7ebd298d6f3845bc2a603fbf72b6d6c2823915ad`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C02-T1-R state=in-progress
- After SHA-256: `4f41ccaeb8f84b2ea48c78eb05daf55ee9aa0b0a5b17f0b3c99144869d19cb0d`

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
- Summary: bytes=74856
- Before SHA-256: `dced2d68c2a13cfea07d1130edc19819116e115a31521b3ba1f3b08932190cd7`
- After SHA-256: `d0599c22ddf7229af367352cf2b352b935d3855a2e3fc2599ba6d98afea07d35`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-quantile-evidence-rs495.json`
- Summary: bytes=6135
- After SHA-256: `70093ea0c8926a73c722436298818653bd1d0e370f4afabb74d4ac92e09ac353`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-quantile-baseline-verification-rs496.md`
- Summary: bytes=2011
- After SHA-256: `06c37d76514405eebe0454d073f6341be3cf2a1147081951d90eecc25f3a39c9`

