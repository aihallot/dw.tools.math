# RS575 Attempt 002 Payload Operations

- Operations: 8
- Changed: 2
- No change: 0
- Verified: 6
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS574/attempt-002.json` | run=RS574 attempt=2 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-R state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-G state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-V state=not-ready |
| 5 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 6 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 7 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12QuantitiesCompatibility.cs` | bytes=117835 |
| 8 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-modernized-candidate-compatibility-rs575.md` | bytes=3022 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS574/attempt-002.json`
- Summary: run=RS574 attempt=2 lineage=exact
- After SHA-256: `59b646bb11fbecb6adbb16777dce0d175565472b32cce379fbf9f9e330374938`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1-R state=done
- After SHA-256: `bb4388abdffd54fe50aeafa3f1c094e5fad79e523357a776d13410470690b3f2`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1-G state=in-progress
- After SHA-256: `bb4388abdffd54fe50aeafa3f1c094e5fad79e523357a776d13410470690b3f2`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1-V state=not-ready
- After SHA-256: `bb4388abdffd54fe50aeafa3f1c094e5fad79e523357a776d13410470690b3f2`

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12QuantitiesCompatibility.cs`
- Summary: bytes=117835
- Before SHA-256: `8a53cd9f386331df627396304223a29b01ce5bcea5ac40cf975bed27018d60b9`
- After SHA-256: `f66a67ff8b21b99d2d7be78cc0ee4fb1c41e554ebe66fb7872af3ce1db78d023`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-modernized-candidate-compatibility-rs575.md`
- Summary: bytes=3022
- Before SHA-256: `edbdde92b12b986fcf70d356f651d42b627b0852227db10dce7c1c622119f373`
- After SHA-256: `97ec70c522465b97e18a39c3aa0928b77ee8035a5cf2bdeb8870b7a2d6eb1fb4`

