# RS1094 Attempt 001 Payload Operations

- Operations: 8
- Changed: 1
- No change: 0
- Verified: 7
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS1093/attempt-001.json` | pointer=/outcome |
| 2 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M18-W01-C03-T2 state=done |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M18-W01-C03-T3 state=not-ready |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M18-W01-C03-T4 state=not-ready |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M18-W01-C03-T5 state=not-ready |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M18-W01-C02 state=not-ready |
| 8 | `files.replace-from-staged` | Changed | `docs/planning/decisions/bounded-envelope-160-reference-fit-rs1094.md` | bytes=2346 |

## 1. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS1093/attempt-001.json`
- Summary: pointer=/outcome

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M18-W01-C03-T2 state=done
- After SHA-256: `c6aaa20eb9b9ef61d79d9700142af519492065832a073525aae89b897e55a474`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M18-W01-C03-T3 state=not-ready
- After SHA-256: `c6aaa20eb9b9ef61d79d9700142af519492065832a073525aae89b897e55a474`

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M18-W01-C03-T4 state=not-ready
- After SHA-256: `c6aaa20eb9b9ef61d79d9700142af519492065832a073525aae89b897e55a474`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M18-W01-C03-T5 state=not-ready
- After SHA-256: `c6aaa20eb9b9ef61d79d9700142af519492065832a073525aae89b897e55a474`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M18-W01-C02 state=not-ready
- After SHA-256: `c6aaa20eb9b9ef61d79d9700142af519492065832a073525aae89b897e55a474`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/bounded-envelope-160-reference-fit-rs1094.md`
- Summary: bytes=2346
- After SHA-256: `59625e052458b0c2e376d7a4b33edf438ca7103297d51c00f8005cb5f6c40b28`

