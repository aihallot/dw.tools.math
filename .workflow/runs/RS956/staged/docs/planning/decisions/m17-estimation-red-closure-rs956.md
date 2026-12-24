# Bounded estimation RED closure (RS956)

RS950–RS955 delivered successful durable reports. Latest result: 5eec24996ff9a50d0a360b74a3a62d06d0cdb9a1.

Consolidate the observation and four refined contracts. First GREEN slice is unweighted median and raw MAD with explicit null policy, 4096-row bound and Type7 reuse. Subsequent slices: Bernoulli/Normal likelihood, known-variance normal mean interval, independent known-variance comparison and bounded Pearson tests. Preserve the existing numerical profiles, refusal behavior and API compatibility. Pearson df=1 uses Normal identity, df=2..64 uses Gamma. No fitted parameters, unknown variance, weighted robust statistics, or new distribution kernel. Candidate references and existing-kernel observations are not product API qualification. Independent VERIFY, API/Discovery disposition and distribution remain open. All HOLDs preserved.

## Evidence

- docs/planning/decisions/m17-estimation-red-readiness-rs950.md
- docs/planning/decisions/m17-estimation-red-observation-rs951.md
- docs/planning/evidence/m17-estimation-oracles-rs951.json
- tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs
- .aura/workflow/reports/RS950/attempt-001.json
- .workflow/runs/RS950/preparation-proof.json
- docs/planning/decisions/m17-robust-statistics-contract-rs952.md
- docs/planning/evidence/m17-robust-statistics-oracles-rs952.json
- tests/projects/dw.tools.math.statistics.tests/M17RobustStatisticsRedTests.cs
- .aura/workflow/reports/RS951/attempt-001.json
- .workflow/runs/RS951/preparation-proof.json
- docs/planning/decisions/m17-likelihood-contract-rs953.md
- docs/planning/evidence/m17-likelihood-oracles-rs953.json
- tests/projects/dw.tools.math.statistics.tests/M17LikelihoodRedTests.cs
- .aura/workflow/reports/RS952/attempt-001.json
- .workflow/runs/RS952/preparation-proof.json
- docs/planning/decisions/m17-confidence-interval-contract-rs954.md
- docs/planning/evidence/m17-confidence-interval-oracles-rs954.json
- tests/projects/dw.tools.math.statistics.tests/M17ConfidenceIntervalRedTests.cs
- .aura/workflow/reports/RS953/attempt-001.json
- .workflow/runs/RS953/preparation-proof.json
- docs/planning/decisions/m17-comparison-pearson-contract-rs955.md
- docs/planning/evidence/m17-comparison-pearson-oracles-rs955.json
- tests/projects/dw.tools.math.statistics.tests/M17ComparisonPearsonRedTests.cs
- .aura/workflow/reports/RS954/attempt-001.json
- .workflow/runs/RS954/preparation-proof.json
- .aura/workflow/reports/RS955/attempt-001.json
- .workflow/runs/RS955/preparation-proof.json
