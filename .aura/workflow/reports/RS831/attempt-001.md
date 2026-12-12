# RS831 Attempt 001 Payload Operations

- Operations: 185
- Changed: 7
- No change: 0
- Verified: 178
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS830/attempt-001.json` | run=RS830 attempt=1 lineage=exact |
| 2 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS827/attempt-002.json` | run=RS827 attempt=2 lineage=exact |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS822/attempt-001.json` | pointer=/outcome |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS822/attempt-001.json` | pointer=/attempt |
| 5 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS822/attempt-001.json` | pointer=/correctionMode |
| 6 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS822/attempt-001.json` | pointer=/boundaryViolations |
| 7 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS822/attempt-001.json` | pointer=/executor/toolVersion |
| 8 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS822/attempt-001.json` | pointer=/priorInvocationFailures/count |
| 9 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS822/attempt-001.json` | pointer=/priorInvocationFailures/firstPassSucceeded |
| 10 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS822/attempt-001.json` | pointer=/priorInvocationFailures/allocatedAttemptFailureCount |
| 11 | `require.json-value-equals` | Verified | `.workflow/runs/RS822/preparation-proof.json` | pointer=/payloadCompiled |
| 12 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS822/attempt-001.json` | pointer=/validations/0/Id |
| 13 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS822/attempt-001.json` | pointer=/validations/0/ExitCode |
| 14 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS822/attempt-001.json` | pointer=/validations/1/Id |
| 15 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS822/attempt-001.json` | pointer=/validations/1/ExitCode |
| 16 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS823/attempt-001.json` | pointer=/outcome |
| 17 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS823/attempt-001.json` | pointer=/attempt |
| 18 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS823/attempt-001.json` | pointer=/correctionMode |
| 19 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS823/attempt-001.json` | pointer=/boundaryViolations |
| 20 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS823/attempt-001.json` | pointer=/executor/toolVersion |
| 21 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS823/attempt-001.json` | pointer=/priorInvocationFailures/count |
| 22 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS823/attempt-001.json` | pointer=/priorInvocationFailures/firstPassSucceeded |
| 23 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS823/attempt-001.json` | pointer=/priorInvocationFailures/allocatedAttemptFailureCount |
| 24 | `require.json-value-equals` | Verified | `.workflow/runs/RS823/preparation-proof.json` | pointer=/payloadCompiled |
| 25 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS823/attempt-001.json` | pointer=/validations/0/Id |
| 26 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS823/attempt-001.json` | pointer=/validations/0/ExitCode |
| 27 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS824/attempt-001.json` | pointer=/outcome |
| 28 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS824/attempt-001.json` | pointer=/attempt |
| 29 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS824/attempt-001.json` | pointer=/correctionMode |
| 30 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS824/attempt-001.json` | pointer=/boundaryViolations |
| 31 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS824/attempt-001.json` | pointer=/executor/toolVersion |
| 32 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS824/attempt-001.json` | pointer=/priorInvocationFailures/count |
| 33 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS824/attempt-001.json` | pointer=/priorInvocationFailures/firstPassSucceeded |
| 34 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS824/attempt-001.json` | pointer=/priorInvocationFailures/allocatedAttemptFailureCount |
| 35 | `require.json-value-equals` | Verified | `.workflow/runs/RS824/preparation-proof.json` | pointer=/payloadCompiled |
| 36 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS824/attempt-001.json` | pointer=/validations/0/Id |
| 37 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS824/attempt-001.json` | pointer=/validations/0/ExitCode |
| 38 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS824/attempt-001.json` | pointer=/validations/1/Id |
| 39 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS824/attempt-001.json` | pointer=/validations/1/ExitCode |
| 40 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS824/attempt-001.json` | pointer=/validations/2/Id |
| 41 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS824/attempt-001.json` | pointer=/validations/2/ExitCode |
| 42 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS824/attempt-001.json` | pointer=/validations/3/Id |
| 43 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS824/attempt-001.json` | pointer=/validations/3/ExitCode |
| 44 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS825/attempt-001.json` | pointer=/outcome |
| 45 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS825/attempt-001.json` | pointer=/attempt |
| 46 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS825/attempt-001.json` | pointer=/correctionMode |
| 47 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS825/attempt-001.json` | pointer=/boundaryViolations |
| 48 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS825/attempt-001.json` | pointer=/executor/toolVersion |
| 49 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS825/attempt-001.json` | pointer=/priorInvocationFailures/count |
| 50 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS825/attempt-001.json` | pointer=/priorInvocationFailures/firstPassSucceeded |
| 51 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS825/attempt-001.json` | pointer=/priorInvocationFailures/allocatedAttemptFailureCount |
| 52 | `require.json-value-equals` | Verified | `.workflow/runs/RS825/preparation-proof.json` | pointer=/payloadCompiled |
| 53 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS825/attempt-001.json` | pointer=/validations/0/Id |
| 54 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS825/attempt-001.json` | pointer=/validations/0/ExitCode |
| 55 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS825/attempt-001.json` | pointer=/validations/1/Id |
| 56 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS825/attempt-001.json` | pointer=/validations/1/ExitCode |
| 57 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS825/attempt-001.json` | pointer=/validations/2/Id |
| 58 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS825/attempt-001.json` | pointer=/validations/2/ExitCode |
| 59 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS826/attempt-001.json` | pointer=/outcome |
| 60 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS826/attempt-001.json` | pointer=/attempt |
| 61 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS826/attempt-001.json` | pointer=/correctionMode |
| 62 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS826/attempt-001.json` | pointer=/boundaryViolations |
| 63 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS826/attempt-001.json` | pointer=/executor/toolVersion |
| 64 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS826/attempt-001.json` | pointer=/priorInvocationFailures/count |
| 65 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS826/attempt-001.json` | pointer=/priorInvocationFailures/firstPassSucceeded |
| 66 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS826/attempt-001.json` | pointer=/priorInvocationFailures/allocatedAttemptFailureCount |
| 67 | `require.json-value-equals` | Verified | `.workflow/runs/RS826/preparation-proof.json` | pointer=/payloadCompiled |
| 68 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS826/attempt-001.json` | pointer=/validations/0/Id |
| 69 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS826/attempt-001.json` | pointer=/validations/0/ExitCode |
| 70 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS826/attempt-001.json` | pointer=/validations/1/Id |
| 71 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS826/attempt-001.json` | pointer=/validations/1/ExitCode |
| 72 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS827/attempt-002.json` | pointer=/outcome |
| 73 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS827/attempt-002.json` | pointer=/attempt |
| 74 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS827/attempt-002.json` | pointer=/correctionMode |
| 75 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS827/attempt-002.json` | pointer=/boundaryViolations |
| 76 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS827/attempt-002.json` | pointer=/executor/toolVersion |
| 77 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS827/attempt-002.json` | pointer=/priorInvocationFailures/count |
| 78 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS827/attempt-002.json` | pointer=/priorInvocationFailures/firstPassSucceeded |
| 79 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS827/attempt-002.json` | pointer=/priorInvocationFailures/allocatedAttemptFailureCount |
| 80 | `require.json-value-equals` | Verified | `.workflow/runs/RS827/preparation-proof.json` | pointer=/payloadCompiled |
| 81 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS827/attempt-002.json` | pointer=/validations/0/Id |
| 82 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS827/attempt-002.json` | pointer=/validations/0/ExitCode |
| 83 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS827/attempt-002.json` | pointer=/validations/1/Id |
| 84 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS827/attempt-002.json` | pointer=/validations/1/ExitCode |
| 85 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS828/attempt-001.json` | pointer=/outcome |
| 86 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS828/attempt-001.json` | pointer=/attempt |
| 87 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS828/attempt-001.json` | pointer=/correctionMode |
| 88 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS828/attempt-001.json` | pointer=/boundaryViolations |
| 89 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS828/attempt-001.json` | pointer=/executor/toolVersion |
| 90 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS828/attempt-001.json` | pointer=/priorInvocationFailures/count |
| 91 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS828/attempt-001.json` | pointer=/priorInvocationFailures/firstPassSucceeded |
| 92 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS828/attempt-001.json` | pointer=/priorInvocationFailures/allocatedAttemptFailureCount |
| 93 | `require.json-value-equals` | Verified | `.workflow/runs/RS828/preparation-proof.json` | pointer=/payloadCompiled |
| 94 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS828/attempt-001.json` | pointer=/validations/0/Id |
| 95 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS828/attempt-001.json` | pointer=/validations/0/ExitCode |
| 96 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS828/attempt-001.json` | pointer=/validations/1/Id |
| 97 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS828/attempt-001.json` | pointer=/validations/1/ExitCode |
| 98 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS829/attempt-001.json` | pointer=/outcome |
| 99 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS829/attempt-001.json` | pointer=/attempt |
| 100 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS829/attempt-001.json` | pointer=/correctionMode |
| 101 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS829/attempt-001.json` | pointer=/boundaryViolations |
| 102 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS829/attempt-001.json` | pointer=/executor/toolVersion |
| 103 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS829/attempt-001.json` | pointer=/priorInvocationFailures/count |
| 104 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS829/attempt-001.json` | pointer=/priorInvocationFailures/firstPassSucceeded |
| 105 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS829/attempt-001.json` | pointer=/priorInvocationFailures/allocatedAttemptFailureCount |
| 106 | `require.json-value-equals` | Verified | `.workflow/runs/RS829/preparation-proof.json` | pointer=/payloadCompiled |
| 107 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS829/attempt-001.json` | pointer=/validations/0/Id |
| 108 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS829/attempt-001.json` | pointer=/validations/0/ExitCode |
| 109 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS829/attempt-001.json` | pointer=/validations/1/Id |
| 110 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS829/attempt-001.json` | pointer=/validations/1/ExitCode |
| 111 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS830/attempt-001.json` | pointer=/outcome |
| 112 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS830/attempt-001.json` | pointer=/attempt |
| 113 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS830/attempt-001.json` | pointer=/correctionMode |
| 114 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS830/attempt-001.json` | pointer=/boundaryViolations |
| 115 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS830/attempt-001.json` | pointer=/executor/toolVersion |
| 116 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS830/attempt-001.json` | pointer=/priorInvocationFailures/count |
| 117 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS830/attempt-001.json` | pointer=/priorInvocationFailures/firstPassSucceeded |
| 118 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS830/attempt-001.json` | pointer=/priorInvocationFailures/allocatedAttemptFailureCount |
| 119 | `require.json-value-equals` | Verified | `.workflow/runs/RS830/preparation-proof.json` | pointer=/payloadCompiled |
| 120 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS830/attempt-001.json` | pointer=/validations/0/Id |
| 121 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS830/attempt-001.json` | pointer=/validations/0/ExitCode |
| 122 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS830/attempt-001.json` | pointer=/validations/1/Id |
| 123 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS830/attempt-001.json` | pointer=/validations/1/ExitCode |
| 124 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 125 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 126 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=done |
| 127 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1 state=done |
| 128 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-R state=done |
| 129 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-G state=done |
| 130 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-V state=done |
| 131 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 132 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-R state=done |
| 133 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 134 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 135 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 136 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 137 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 138 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 139 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 140 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 141 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 142 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=not-ready |
| 143 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04 state=not-ready |
| 144 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 145 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 146 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 147 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=in-progress |
| 148 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03 state=in-progress |
| 149 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1 state=in-progress |
| 150 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 151 | `files.replace-from-staged` | Changed | `docs/planning/evidence/m14-representation-green-coverage-rs831.json` | bytes=41614 |
| 152 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/m14-temporal-representation-api-disposition-rs831.json` | bytes=14496 |
| 153 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-representation-green-closure-and-verification-readiness-rs831.md` | bytes=2726 |
| 154 | `files.replace-from-staged` | Changed | `README.md` | bytes=27715 |
| 155 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 156 | `project-plan.converge-node-to-done` | Changed | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-G in-progress->implemented->validated->done |
| 157 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-V not-ready->ready |
| 158 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-G state=done |
| 159 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-V state=ready |
| 160 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 161 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 162 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=done |
| 163 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1 state=done |
| 164 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-R state=done |
| 165 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-G state=done |
| 166 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-V state=done |
| 167 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 168 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-R state=done |
| 169 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 170 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 171 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 172 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 173 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 174 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 175 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 176 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 177 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 178 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=not-ready |
| 179 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04 state=not-ready |
| 180 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 181 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 182 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 183 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=in-progress |
| 184 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03 state=in-progress |
| 185 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1 state=in-progress |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS830/attempt-001.json`
- Summary: run=RS830 attempt=1 lineage=exact
- After SHA-256: `dd44e1e1a60f2a349c7c6575cdf259ce8ea8eca25606bf3431660cfa922643ea`

## 2. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS827/attempt-002.json`
- Summary: run=RS827 attempt=2 lineage=exact
- After SHA-256: `6b6a9270cb4d5fae7a259fd00a25aa2db51c107c0145110be6fcdd36ce1b94b8`

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS822/attempt-001.json`
- Summary: pointer=/outcome

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS822/attempt-001.json`
- Summary: pointer=/attempt

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS822/attempt-001.json`
- Summary: pointer=/correctionMode

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS822/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 7. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS822/attempt-001.json`
- Summary: pointer=/executor/toolVersion

## 8. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS822/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/count

## 9. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS822/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/firstPassSucceeded

## 10. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS822/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/allocatedAttemptFailureCount

## 11. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS822/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 12. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS822/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 13. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS822/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 14. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS822/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 15. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS822/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 16. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS823/attempt-001.json`
- Summary: pointer=/outcome

## 17. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS823/attempt-001.json`
- Summary: pointer=/attempt

## 18. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS823/attempt-001.json`
- Summary: pointer=/correctionMode

## 19. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS823/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 20. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS823/attempt-001.json`
- Summary: pointer=/executor/toolVersion

## 21. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS823/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/count

## 22. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS823/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/firstPassSucceeded

## 23. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS823/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/allocatedAttemptFailureCount

## 24. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS823/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 25. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS823/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 26. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS823/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 27. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS824/attempt-001.json`
- Summary: pointer=/outcome

## 28. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS824/attempt-001.json`
- Summary: pointer=/attempt

## 29. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS824/attempt-001.json`
- Summary: pointer=/correctionMode

## 30. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS824/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 31. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS824/attempt-001.json`
- Summary: pointer=/executor/toolVersion

## 32. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS824/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/count

## 33. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS824/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/firstPassSucceeded

## 34. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS824/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/allocatedAttemptFailureCount

## 35. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS824/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 36. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS824/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 37. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS824/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 38. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS824/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 39. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS824/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 40. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS824/attempt-001.json`
- Summary: pointer=/validations/2/Id

## 41. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS824/attempt-001.json`
- Summary: pointer=/validations/2/ExitCode

## 42. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS824/attempt-001.json`
- Summary: pointer=/validations/3/Id

## 43. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS824/attempt-001.json`
- Summary: pointer=/validations/3/ExitCode

## 44. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS825/attempt-001.json`
- Summary: pointer=/outcome

## 45. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS825/attempt-001.json`
- Summary: pointer=/attempt

## 46. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS825/attempt-001.json`
- Summary: pointer=/correctionMode

## 47. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS825/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 48. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS825/attempt-001.json`
- Summary: pointer=/executor/toolVersion

## 49. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS825/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/count

## 50. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS825/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/firstPassSucceeded

## 51. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS825/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/allocatedAttemptFailureCount

## 52. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS825/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 53. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS825/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 54. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS825/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 55. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS825/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 56. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS825/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 57. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS825/attempt-001.json`
- Summary: pointer=/validations/2/Id

## 58. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS825/attempt-001.json`
- Summary: pointer=/validations/2/ExitCode

## 59. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS826/attempt-001.json`
- Summary: pointer=/outcome

## 60. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS826/attempt-001.json`
- Summary: pointer=/attempt

## 61. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS826/attempt-001.json`
- Summary: pointer=/correctionMode

## 62. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS826/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 63. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS826/attempt-001.json`
- Summary: pointer=/executor/toolVersion

## 64. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS826/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/count

## 65. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS826/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/firstPassSucceeded

## 66. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS826/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/allocatedAttemptFailureCount

## 67. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS826/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 68. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS826/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 69. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS826/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 70. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS826/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 71. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS826/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 72. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS827/attempt-002.json`
- Summary: pointer=/outcome

## 73. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS827/attempt-002.json`
- Summary: pointer=/attempt

## 74. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS827/attempt-002.json`
- Summary: pointer=/correctionMode

## 75. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS827/attempt-002.json`
- Summary: pointer=/boundaryViolations

## 76. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS827/attempt-002.json`
- Summary: pointer=/executor/toolVersion

## 77. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS827/attempt-002.json`
- Summary: pointer=/priorInvocationFailures/count

## 78. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS827/attempt-002.json`
- Summary: pointer=/priorInvocationFailures/firstPassSucceeded

## 79. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS827/attempt-002.json`
- Summary: pointer=/priorInvocationFailures/allocatedAttemptFailureCount

## 80. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS827/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 81. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS827/attempt-002.json`
- Summary: pointer=/validations/0/Id

## 82. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS827/attempt-002.json`
- Summary: pointer=/validations/0/ExitCode

## 83. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS827/attempt-002.json`
- Summary: pointer=/validations/1/Id

## 84. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS827/attempt-002.json`
- Summary: pointer=/validations/1/ExitCode

## 85. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS828/attempt-001.json`
- Summary: pointer=/outcome

## 86. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS828/attempt-001.json`
- Summary: pointer=/attempt

## 87. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS828/attempt-001.json`
- Summary: pointer=/correctionMode

## 88. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS828/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 89. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS828/attempt-001.json`
- Summary: pointer=/executor/toolVersion

## 90. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS828/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/count

## 91. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS828/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/firstPassSucceeded

## 92. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS828/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/allocatedAttemptFailureCount

## 93. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS828/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 94. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS828/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 95. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS828/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 96. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS828/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 97. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS828/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 98. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS829/attempt-001.json`
- Summary: pointer=/outcome

## 99. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS829/attempt-001.json`
- Summary: pointer=/attempt

## 100. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS829/attempt-001.json`
- Summary: pointer=/correctionMode

## 101. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS829/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 102. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS829/attempt-001.json`
- Summary: pointer=/executor/toolVersion

## 103. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS829/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/count

## 104. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS829/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/firstPassSucceeded

## 105. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS829/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/allocatedAttemptFailureCount

## 106. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS829/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 107. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS829/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 108. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS829/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 109. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS829/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 110. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS829/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 111. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS830/attempt-001.json`
- Summary: pointer=/outcome

## 112. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS830/attempt-001.json`
- Summary: pointer=/attempt

## 113. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS830/attempt-001.json`
- Summary: pointer=/correctionMode

## 114. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS830/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 115. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS830/attempt-001.json`
- Summary: pointer=/executor/toolVersion

## 116. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS830/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/count

## 117. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS830/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/firstPassSucceeded

## 118. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS830/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/allocatedAttemptFailureCount

## 119. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS830/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 120. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS830/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 121. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS830/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 122. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS830/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 123. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS830/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 124. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 125. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 126. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=done
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 127. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1 state=done
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 128. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-R state=done
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 129. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-G state=done
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 130. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-V state=done
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 131. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 132. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-R state=done
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 133. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 134. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 135. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 136. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 137. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 138. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 139. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 140. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 141. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 142. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=not-ready
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 143. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 state=not-ready
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 144. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 145. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 146. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 147. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=in-progress
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 148. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03 state=in-progress
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 149. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1 state=in-progress
- After SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`

## 150. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 151. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/evidence/m14-representation-green-coverage-rs831.json`
- Summary: bytes=41614
- After SHA-256: `a1fa611453d63e2a398a5205dd0dbcbd8e61a32919a09dd3e7695ee728505139`

## 152. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/m14-temporal-representation-api-disposition-rs831.json`
- Summary: bytes=14496
- After SHA-256: `2a60c67c4407f64f1d65ef94926245fd37d56e04d69c1e87cf5d0ef2eaab67c1`

## 153. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-representation-green-closure-and-verification-readiness-rs831.md`
- Summary: bytes=2726
- After SHA-256: `04dac35bd81611dec83241f0dfd4dbd4cfdccfa288c9d6239e3d747e0c90f062`

## 154. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=27715
- Before SHA-256: `d883ce4a301f774cd108b04658d575ebd825813db9998aacaee15347f2d023a4`
- After SHA-256: `099b3a9c2fe354bf333ba06f85a3b80f8ba0eed434798c82a0a3da0831418803`

## 155. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `a8fd2d5f939502ae55fbb3e1f58871083831f1d1e705384a391afab5688f627d`
- After SHA-256: `f3ff88d1f193a5f17e61d94c22d74c43f050d033be3dcd562af71fb433b6289e`

## 156. `project-plan.converge-node-to-done`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-G in-progress->implemented->validated->done
- Before SHA-256: `541e4f3741845c705e3673075f69ab4c970a7942b16883aa4dcf1802d544ba38`
- After SHA-256: `22fc3779d011c81067f47b97953e7f1e9e40ab1bd4dc1f9b8eab9e1acf0f2c57`

## 157. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-V not-ready->ready
- Before SHA-256: `22fc3779d011c81067f47b97953e7f1e9e40ab1bd4dc1f9b8eab9e1acf0f2c57`
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 158. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-G state=done
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 159. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-V state=ready
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 160. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 161. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 162. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=done
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 163. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1 state=done
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 164. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-R state=done
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 165. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-G state=done
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 166. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-V state=done
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 167. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 168. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-R state=done
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 169. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 170. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 171. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 172. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 173. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 174. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 175. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 176. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 177. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 178. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=not-ready
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 179. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 state=not-ready
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 180. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 181. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 182. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 183. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=in-progress
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 184. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03 state=in-progress
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

## 185. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1 state=in-progress
- After SHA-256: `3570124fd1b7d64894c29e324de8f68f92dda8a7ec4f3b9dfb060359484fc4c8`

