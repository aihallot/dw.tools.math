# RS547 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS546/attempt-001.json` | run=RS546 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12DirectGeneratedJsonMeasurement.cs` | bytes=6893 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M12DirectGeneratedJsonMeasurement.cs` | bytes=10101 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-direct-generated-json-measurement-rs547.md` | bytes=917 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS546/attempt-001.json`
- Summary: run=RS546 attempt=1 lineage=exact
- After SHA-256: `80f893cd7eb51a2990418adab578b8bbad84482006ed54b6501de322b4347e52`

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
- Path: `docs/engineering/ProbeM12DirectGeneratedJsonMeasurement.cs`
- Summary: bytes=6893
- After SHA-256: `e7d0f224893050e8476fa53231e19007a05655c06873b5b1a585697b2ca58a11`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M12DirectGeneratedJsonMeasurement.cs`
- Summary: bytes=10101
- After SHA-256: `56a75390947be32b3803116a45e4b4d2012b7e0a36bd69ced3c6fa26f7efa31e`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-direct-generated-json-measurement-rs547.md`
- Summary: bytes=917
- After SHA-256: `e40fb520a869d3e80c1bbabe5927a4e4a6407ca515e2e52be735e2a4c87e95d9`

