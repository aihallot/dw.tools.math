# RS595 Attempt 001 Payload Operations

- Operations: 12
- Changed: 3
- No change: 0
- Verified: 9
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS594/attempt-001.json` | run=RS594 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C01 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-R state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-G state=not-ready |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-V state=not-ready |
| 8 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 9 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 10 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12NuGetMetadataProvider.cs` | bytes=19696 |
| 11 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M13DeliveredMetadataOracle.cs` | bytes=22403 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-shared-metadata-provider-intake-rs595.md` | bytes=2453 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS594/attempt-001.json`
- Summary: run=RS594 attempt=1 lineage=exact
- After SHA-256: `83ab2d16789cb5d584ebab7c828f18be1e14f972cc7ea6b3e3bfebfecfd894dd`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C01 state=done
- After SHA-256: `b07849c18dce5ce313f8f951994c300b04a2755f0c2b66ce15d42b9753ad2f89`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02 state=in-progress
- After SHA-256: `b07849c18dce5ce313f8f951994c300b04a2755f0c2b66ce15d42b9753ad2f89`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1 state=in-progress
- After SHA-256: `b07849c18dce5ce313f8f951994c300b04a2755f0c2b66ce15d42b9753ad2f89`

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1-R state=done
- After SHA-256: `b07849c18dce5ce313f8f951994c300b04a2755f0c2b66ce15d42b9753ad2f89`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1-G state=not-ready
- After SHA-256: `b07849c18dce5ce313f8f951994c300b04a2755f0c2b66ce15d42b9753ad2f89`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1-V state=not-ready
- After SHA-256: `b07849c18dce5ce313f8f951994c300b04a2755f0c2b66ce15d42b9753ad2f89`

## 8. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version

## 9. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12NuGetMetadataProvider.cs`
- Summary: bytes=19696
- Before SHA-256: `99ebca5b4a34576d828c7db41b84a5372405c26628b2973ef358e7d36c4968b9`
- After SHA-256: `2058492766d3b260ce0aa2570deff4fcefc92494f3dc826a1f25908cf0fbc63a`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M13DeliveredMetadataOracle.cs`
- Summary: bytes=22403
- After SHA-256: `ab550bd1e89d2e10edd5d4e98f7fe3be099b37cd35fab241bc678cd592dec800`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-shared-metadata-provider-intake-rs595.md`
- Summary: bytes=2453
- After SHA-256: `fd2d068f281710dc239c07faf9b3b47bc7f58cdd4ca413cdc11e8ff155d5cab3`

