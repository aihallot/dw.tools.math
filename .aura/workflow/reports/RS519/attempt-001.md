# RS519 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS518/attempt-001.json` | run=RS518 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=190990 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-output-allocation-evidence-rs518.json` | bytes=6203 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-numerical-output-allocation-experiment-verification-rs519.md` | bytes=1582 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS518/attempt-001.json`
- Summary: run=RS518 attempt=1 lineage=exact
- After SHA-256: `ec08abc17b8a0e6b8c8e2e8df491c2dfcf55c65e6a63676ec0f78710e003ce82`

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
- Summary: bytes=190990
- Before SHA-256: `86617b46afa04f143d872d9a94fbd441d876edf0e5859fdb3b60d75675534656`
- After SHA-256: `3d838865605bd429a0ee45263458cd92fd9c6d9c413fc15de151b63665dbbc9c`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-output-allocation-evidence-rs518.json`
- Summary: bytes=6203
- After SHA-256: `5508a213801ecbbc8569002ed391aea6fbfcc9b08015978afb9fded34b83582b`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-numerical-output-allocation-experiment-verification-rs519.md`
- Summary: bytes=1582
- After SHA-256: `085cacb2df7d57a5abf911766c632b1036f5f1b4eaf9e4424577513fa1344d03`

