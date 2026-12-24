# RS517 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS516/attempt-001.json` | run=RS516 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=175223 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-integrated-contiguous-access-evidence-rs516.json` | bytes=1819 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-contiguous-numerical-access-integration-verification-rs517.md` | bytes=1452 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS516/attempt-001.json`
- Summary: run=RS516 attempt=1 lineage=exact
- After SHA-256: `cc2c0df5842065796f9dca5711bc9a96f04e1c2f1208af563920059977dc997d`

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
- Summary: bytes=175223
- Before SHA-256: `c86f77b8d7b7fa8e524d0371986a41f6213df67264a88665a66a8f9d6d36b83c`
- After SHA-256: `86617b46afa04f143d872d9a94fbd441d876edf0e5859fdb3b60d75675534656`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-integrated-contiguous-access-evidence-rs516.json`
- Summary: bytes=1819
- After SHA-256: `486c2dafabe8905f59502a6a762936fe2df59eac5d95b13b00ec045b00296362`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-contiguous-numerical-access-integration-verification-rs517.md`
- Summary: bytes=1452
- After SHA-256: `41e0c06be0f534172c5ac6340b72a7819c61b3f17e9d3488cb421e8c6888f35c`

