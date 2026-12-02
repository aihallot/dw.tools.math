# RS591 Attempt 001 Payload Operations

- Operations: 13
- Changed: 4
- No change: 0
- Verified: 9
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS590/attempt-001.json` | run=RS590 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C01 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-R state=in-progress |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-G state=not-ready |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-V state=not-ready |
| 8 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 9 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 10 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12NuGetMetadataProvider.cs` | bytes=15101 |
| 11 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M13MetadataAccountingFixture.cs` | bytes=1380 |
| 12 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M13MetadataAccountingConsumer.cs` | bytes=9259 |
| 13 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-api-introspection-red-extended-fixture-rs591.md` | bytes=2584 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS590/attempt-001.json`
- Summary: run=RS590 attempt=1 lineage=exact
- After SHA-256: `12cb687627122069466119c82afcd480d769eb86e24bfe00bdfadde2936611e5`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C01 state=done
- After SHA-256: `8c1308a69d397d48fc95687d7af76430bdddb07966ed39cbdd6394606a010bec`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02 state=in-progress
- After SHA-256: `8c1308a69d397d48fc95687d7af76430bdddb07966ed39cbdd6394606a010bec`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1 state=in-progress
- After SHA-256: `8c1308a69d397d48fc95687d7af76430bdddb07966ed39cbdd6394606a010bec`

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1-R state=in-progress
- After SHA-256: `8c1308a69d397d48fc95687d7af76430bdddb07966ed39cbdd6394606a010bec`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1-G state=not-ready
- After SHA-256: `8c1308a69d397d48fc95687d7af76430bdddb07966ed39cbdd6394606a010bec`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1-V state=not-ready
- After SHA-256: `8c1308a69d397d48fc95687d7af76430bdddb07966ed39cbdd6394606a010bec`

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
- Summary: bytes=15101
- Before SHA-256: `acb349490deddac7ca7c5a1de3f059c09bcbe643f971496ce23f0423f1d353c2`
- After SHA-256: `b08384b2329c624c10270b1e59146405824ca6342c0250751ab7c56bded23014`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M13MetadataAccountingFixture.cs`
- Summary: bytes=1380
- After SHA-256: `3962bc503ef151b1a5fb796c07127f7ace380c147de443509ca5e5bd456fca86`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M13MetadataAccountingConsumer.cs`
- Summary: bytes=9259
- After SHA-256: `1449f760596b0eacacd78a61142228a7dba56acdb7c10d5b3840fdd8cd86505d`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-api-introspection-red-extended-fixture-rs591.md`
- Summary: bytes=2584
- After SHA-256: `048532d69782ba28e5524263b91eeab65ce77549b1b31e22edd33ea821369551`

