# RS507 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS506/attempt-001.json` | run=RS506 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=108731 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-exact-quantile-selection-evidence-rs506.json` | bytes=5528 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-exact-quantile-selection-verification-rs507.md` | bytes=1181 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS506/attempt-001.json`
- Summary: run=RS506 attempt=1 lineage=exact
- After SHA-256: `ada63689caf7b6cf0653d86ae60671878c9c695b1c37bdb6061d6e8df4f70c17`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C02-T1-G state=in-progress
- After SHA-256: `14ae52fefc8e5b088ba6b023dadac0c5525cc27784eb50736ef00e47c324691c`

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
- Summary: bytes=108731
- Before SHA-256: `4ba1d09379da6837ccc69ec77f9204b28c2a7b0de56c982dec85919bde6c9e12`
- After SHA-256: `48ab719500881651584a3d8d0707503b982457341269b3e65998ab2f976b46ff`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-exact-quantile-selection-evidence-rs506.json`
- Summary: bytes=5528
- After SHA-256: `4a1e9f789f167a9bf8b44e7550b53bd0ff645b08fac356fcc2d5b28fce0578a0`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-exact-quantile-selection-verification-rs507.md`
- Summary: bytes=1181
- After SHA-256: `bd2867707420db203c0fd995150fcec9e061113e5e7822071af25d15836ef6f7`

