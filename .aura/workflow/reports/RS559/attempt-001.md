# RS559 Attempt 001 Payload Operations

- Operations: 6
- Changed: 2
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS558/attempt-001.json` | run=RS558 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-V state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12QuantitiesCompatibility.cs` | bytes=106715 |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-ir-codecs-random-api-discovery-verification-rs559.md` | bytes=1445 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS558/attempt-001.json`
- Summary: run=RS558 attempt=1 lineage=exact
- After SHA-256: `7f8b9956d42c1c672091434f1f021f08a69229d3c3d45981d6a7bcadb8bc641d`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C03-T1-V state=in-progress
- After SHA-256: `028e39eebfee26bcb9005fa84676089062c463520034ddf982748d94dd35b1cf`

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
- Path: `docs/engineering/ProbeM12QuantitiesCompatibility.cs`
- Summary: bytes=106715
- Before SHA-256: `8bbb44027b2bcd3ed3faac0f5692daa9cc0b2708344dbcc7673ca7115a26e8df`
- After SHA-256: `f8ed72bc567b40918762b9dcca02cc7f9ff9c3ea30069bfd31084cdc1a38dd53`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-ir-codecs-random-api-discovery-verification-rs559.md`
- Summary: bytes=1445
- After SHA-256: `b1ee8d2feeb5296d9c1d6168aac70e378f010a466665859bbdcd708ef44c08a1`

