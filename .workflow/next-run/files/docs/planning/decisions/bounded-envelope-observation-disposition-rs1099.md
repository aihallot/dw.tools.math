# RS1099 — Bounded envelope observation disposition

Baseline 27b1b6ed058eb9114017975254be8f14a1eec675. RS1098 attempt 1 succeeded, zero boundary violations; durable report records reused structural preparation evidence for math-rs1098-envelope-observation. Detailed numerical output below is transcribed from operator-supplied CLI, not independently recovered from the durable JSON report. Fixture M18EnvelopeObservationTests.cs blob 346d3b119606ffd62d8aa6d85efc0bc251ba093d.

Two tests passed in Debug net11.0 runtime 11.0.1. All 4256 gain values matched independent small-integer division reference and full/split binary64 bits, with matching provenance and brackets. Maximum crossfade difference against independently rounded reference was 1.1102230246251565e-16 for each corpus; this is not exact rational error or a promoted tolerance.

## Observed costs

One warmup, three repetitions, Stopwatch frequency 10000000. Prebuilt inputs excluded; split includes aggregation. Current-thread allocations only.

| Frames | Mode | Bytes (three repetitions) | Ticks (three repetitions) |
| --- | --- | --- | --- |
| 160 | full | 97936,97936,97936 | 11475,11088,11020 |
| 160 | split | 99704,99704,99704 | 11228,11692,11300 |
| 4096 | full | 986848,986848,986848 | 271734,439571,333176 |
| 4096 | split | 1084912,1052120,1052120 | 378381,269681,282463 |

Max elapsed ms 1.1475,1.1692,43.9571,37.8381 respectively. No latency SLA, browser, release build or GC-wide allocation claim. No new numerical execution required to record these observations.

## Disposition

Retain PointResampling64.Linear as bounded numerical reference for the two observed synthetic corpora, no new API. Existing generic API rejects tested cap, duplicate/disorder, nonfinite and empty target controls; missing endpoints return missing provenance and finite out-of-range gain is accepted. Caller policy remains necessary. Cancellation/reset not covered. No streaming renderer, package acquisition, voice, loudness, stereo or real-time qualification. No universal tolerance. Return evidence and limitations through coordination after durable success; ask consumer to assess fit and acquisition before any new engine. Preserve all HOLDs, DEFER, T3–T5, C02 and M19. No production, test, dependency, provider, package or plan change.
