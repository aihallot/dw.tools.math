# RS552 Attempt 001 Payload Operations

- Operations: 6
- Changed: 2
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS551/attempt-001.json` | run=RS551 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12IntegratedGeneratedJson.cs` | bytes=8555 |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-integrated-generated-json-rs552.md` | bytes=970 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS551/attempt-001.json`
- Summary: run=RS551 attempt=1 lineage=exact
- After SHA-256: `dacd06efd59f10d4e7dd258e1901b355acf1b60c28b38c7e6018e2bf64de3194`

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
- Path: `docs/engineering/ProbeM12IntegratedGeneratedJson.cs`
- Summary: bytes=8555
- After SHA-256: `8d5a9327109d0e7f471a0c71f3b35d164dfb282dfbb0c65c3869e479e7e1efbc`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-integrated-generated-json-rs552.md`
- Summary: bytes=970
- After SHA-256: `34c97160ae842f99dac59d8ccefcc4e435e415696b779de9701a14833c75e768`

