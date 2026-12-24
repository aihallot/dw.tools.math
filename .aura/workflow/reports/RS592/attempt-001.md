# RS592 Attempt 001 Payload Operations

- Operations: 14
- Changed: 5
- No change: 0
- Verified: 9
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS591/attempt-001.json` | run=RS591 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C01 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-R state=in-progress |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-G state=not-ready |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-V state=not-ready |
| 8 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 9 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 10 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12NuGetMetadataProvider.cs` | bytes=17214 |
| 11 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M13MetadataSignatureFixture.cs` | bytes=783 |
| 12 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M13MetadataForwardTarget.cs` | bytes=98 |
| 13 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M13MetadataSignatureConsumer.cs` | bytes=10120 |
| 14 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-api-introspection-red-signature-forwarder-rs592.md` | bytes=2652 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS591/attempt-001.json`
- Summary: run=RS591 attempt=1 lineage=exact
- After SHA-256: `ab8c13a351cafe5c06268dca0ee87d6d772f78c31693a937b2496f21bb766c50`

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
- Summary: bytes=17214
- Before SHA-256: `b08384b2329c624c10270b1e59146405824ca6342c0250751ab7c56bded23014`
- After SHA-256: `99ebca5b4a34576d828c7db41b84a5372405c26628b2973ef358e7d36c4968b9`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M13MetadataSignatureFixture.cs`
- Summary: bytes=783
- After SHA-256: `a6c8b1850c48e2196d91603c2d1b8b7d329ed3db46cd9aab654d4a869aefb08e`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M13MetadataForwardTarget.cs`
- Summary: bytes=98
- After SHA-256: `bdc44b424ccec5017da1ec65dcb550bb727e86197b7d9d06acf165afda48c13e`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M13MetadataSignatureConsumer.cs`
- Summary: bytes=10120
- After SHA-256: `25c2bba8f4df95897ed163be38ddbfde4d5b40d4565a533208d59fbb511be318`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-api-introspection-red-signature-forwarder-rs592.md`
- Summary: bytes=2652
- After SHA-256: `6f09212fec40cbb5413239b9d83e8db5345a140774fb0dbf9d00d82c63ac5b90`

