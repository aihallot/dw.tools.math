# RS505 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS504/attempt-002.json` | run=RS504 attempt=2 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=98485 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-grouped-quantile-evidence-rs504.json` | bytes=5405 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-grouped-quantile-verification-rs505.md` | bytes=2412 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS504/attempt-002.json`
- Summary: run=RS504 attempt=2 lineage=exact
- After SHA-256: `a7a0090e3224ffba1baf90756dda5f9dbc6637c4bd7a945620074213c7f210e1`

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
- Summary: bytes=98485
- Before SHA-256: `c05f38b395f7c2009e9ee8fccee1081d1b7ce969ab136e2fcb53d2343eab95aa`
- After SHA-256: `4ba1d09379da6837ccc69ec77f9204b28c2a7b0de56c982dec85919bde6c9e12`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-grouped-quantile-evidence-rs504.json`
- Summary: bytes=5405
- After SHA-256: `89ae06364d0b511665f477e97b8367e6703807629f6ce76cc50fd4d6a7f4fc62`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-grouped-quantile-verification-rs505.md`
- Summary: bytes=2412
- After SHA-256: `20cb48e2dc6e3e90f0050b0ab77db5b64a87d8f7267f5f8828e3d2a90ddca696`

