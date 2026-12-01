# RS545 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS544/attempt-001.json` | run=RS544 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12DirectGeneratedJson.cs` | bytes=5825 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M12DirectGeneratedJsonCorpus.cs` | bytes=7634 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-direct-generated-json-experiment-rs545.md` | bytes=945 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS544/attempt-001.json`
- Summary: run=RS544 attempt=1 lineage=exact
- After SHA-256: `f158ad66a5d0ddcf55796662130afacfbebb51b445e5102ff48303f9133bbc29`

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
- Path: `docs/engineering/ProbeM12DirectGeneratedJson.cs`
- Summary: bytes=5825
- After SHA-256: `a971941d5c082216c75000bd726925cf5cd5d87c72ab24d38124cdc3f4ae8c89`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M12DirectGeneratedJsonCorpus.cs`
- Summary: bytes=7634
- After SHA-256: `e6319da39e0fd32e13795fd62a103852febf560d3e079bab622a5d6d9d8fb095`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-direct-generated-json-experiment-rs545.md`
- Summary: bytes=945
- After SHA-256: `befa7c4a91bee3b36c7e16b5fea8032db163404d6511061a843b4578659def96`

