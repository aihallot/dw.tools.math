# RS1088 — Bounded voice observation proposal

Baseline 39c6489727d98cc6037638d64112048dc8190cb2. Documentary only; no new numerical operation admitted.

For synthetic mono at 24000 frames/s and 150 Hz, period 160 frames. A 1024-frame observation contains 6.4 periods. Compare 512 and 2048 as separate candidate sizes, not new supported limits. Retain the existing 32-sample transform and correlation bounds.

## Independent observation candidates

Direct reference: generate x[n]=sin(2*pi*n/160); compare known period with lagged differences. Normalized correlation candidate at lag k: sum x[n]*x[n+k] divided by sqrt(sum x[n]^2 * sum x[n+k]^2), over n=0..N-k-1. Zero denominator gives undefined, not zero pitch. Compare lag 160 with neighbors and harmonics; restrict a candidate search to lags 80..320, corresponding to 75..300 Hz, and report ambiguity rather than choosing an octave silently. This is a proposed synthetic domain, not a general voice range. Direct work upper bound for 1024 frames is 241*1024 pairs; actual work and allocations must be observed.

Windowed transform candidate: periodic Hann window, N=1024, bin spacing 23.4375 Hz, 150 Hz at bin 6.4. Compare leakage and off-bin estimates against the known reference; no claim that zero padding improves physical resolution. Existing FFT cannot execute this workload. Provider or extension must be separately admitted. No windowed reconstruction is inferred from magnitude alone.

Controls: silence undefined, impulse not a periodic voice, off-bin sinusoid, nonfinite refusal, irregular block splits, cancellation and reset. For reconstruction use a separate neutral analysis/synthesis identity experiment with declared window/hop, padding, overlap normalization, alignment and tolerance. Duration-preserving pitch edit is a third experiment; no algorithm or tolerance admitted. Browser latency and listening remain consumer evidence.

## Disposition

Envelope and crossfade remain the first reusable numerical candidate pending workload and acquisition evidence. Voice observation is a parallel documentary proposal only. No RED, source, tests, package, dependency, provider, lifecycle or HOLD/DEFER change. Preserve all existing caps, T3–T5, C02 and M19 gates. Require independent reference and measured costs before admission.
