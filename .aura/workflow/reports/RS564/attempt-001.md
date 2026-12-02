# RS564 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS563/attempt-001.json` | run=RS563 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-R state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12AotCodecsRandomConsumer.cs` | bytes=7846 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M12AotCodecsRandomConsumer.cs` | bytes=6861 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-aot-codecs-random-red-baseline-rs564.md` | bytes=969 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS563/attempt-001.json`
- Summary: run=RS563 attempt=1 lineage=exact
- After SHA-256: `993dfda40b60bbf66b42fd0452a33e3c8e6eb8980b99619190365bf2244f998d`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1-R state=in-progress
- After SHA-256: `17730626606a1d23099c380c3eeeaed3b36751665263e93008cdd997620b185e`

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
- Path: `docs/engineering/ProbeM12AotCodecsRandomConsumer.cs`
- Summary: bytes=7846
- After SHA-256: `e6faf14cbdf8cc92b1f2aa1975d0066adf3421550b87303ad5242f80eaf51200`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M12AotCodecsRandomConsumer.cs`
- Summary: bytes=6861
- After SHA-256: `76bd5bf358babdcf1f434c6316944bbe8ec0241634455002407600366a58bfae`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-aot-codecs-random-red-baseline-rs564.md`
- Summary: bytes=969
- After SHA-256: `3a8f13ce759386c3de46aad08232de5700b6ecca70f28278fa2840576e11b0c6`

