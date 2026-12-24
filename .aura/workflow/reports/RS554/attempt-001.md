# RS554 Attempt 001 Payload Operations

- Operations: 6
- Changed: 2
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS553/attempt-001.json` | run=RS553 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12IntegratedGeneratedJsonMeasurement.cs` | bytes=7793 |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-integrated-generated-json-measurement-rs554.md` | bytes=988 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS553/attempt-001.json`
- Summary: run=RS553 attempt=1 lineage=exact
- After SHA-256: `d14a063be9725b31bd655a8c9b350ec3bb24af569922f86e8cdaa4404a85794d`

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
- Path: `docs/engineering/ProbeM12IntegratedGeneratedJsonMeasurement.cs`
- Summary: bytes=7793
- After SHA-256: `455520a45e653b3a57971a0ce2a0d9aaf3bacc6ea197b5e21c23a51314629fe2`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-integrated-generated-json-measurement-rs554.md`
- Summary: bytes=988
- After SHA-256: `960cd9c04b639519843680f0c24ff4c40b8a66b8952e0c673e329f83d4842984`

