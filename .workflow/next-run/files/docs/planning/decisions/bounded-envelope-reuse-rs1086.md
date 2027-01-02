# RS1086 — Bounded envelope and crossfade reuse inventory

Baseline: 1d64470d297a386fe132f90b5dc1ba1ed8a7ae25. RS1085 completed documentary review without lifecycle movement.

## Reuse disposition

PointResampling64.Linear (src/projects/dw.tools.math.temporal.statistics/PointResampling64.cs, blob 233f9e58fe58e469485785decfe206916d1b3fe6) implements strictly ordered temporal point interpolation, bounded to 4096 source and target points each, with exact rational weighting, binary64 conversion and missing provenance outside the permitted bracket. It copies source and target arrays and allocates results. It has no cancellation parameter or audio block state. Reuse its mathematical convention and independent references; do not assume it is a suitable per-frame streaming engine. Existing FIR is zero-state and bounded to 32 samples, not a substitute. Filename inventory found no named envelope or crossfade implementation in production source; this is not an exhaustive semantic or provider search.

## Candidate synthetic contract, not admitted

Use dimensionless linear gain g at integer frame indices, with explicitly supplied endpoints. For a segment from frame a to b (b>a), t=(n-a)/(b-a), g=(1-t)g0+t*g1. Apply y=g*x; crossfade y=(1-t)*x0+t*x1. No equal-power claim, implicit clipping, extrapolation or resampling. Restrict first candidate to finite mono normalized samples and gains in [0,1] (samples in [-1,1]), explicit exclusive end and 24 kHz. Endpoint b belongs to the next segment or explicit terminal sample; never silently duplicate it.

Independent exact dyadic witnesses: gains 0, 1/4, 1/2, 3/4, 1 on frames 0..4; input 1/2 yields 0,1/8,1/4,3/8,1/2. Crossfade +1 to -1 yields 1,1/2,0,-1/2,-1. Constant equal inputs remain constant; silence remains silence. Compare whole interval [0,5) with splits [0,2),[2,4),[4,5). Reject unordered or duplicate knots, nonfinite values, invalid interval and out-of-range gain. Cancellation must not publish partial results; reset must reproduce original output. No numerical tolerance or maximum workload is yet qualified.

Candidate cost: O(N+K) ordered traversal for N frames and K knots, O(N) output and O(1) cursor state excluding inputs. Measure actual allocations and latency, including short final blocks; compare exact temporal reuse against a bounded frame-index composition before proposing new APIs. Browser latency and listening remain consumer evidence. No package-only net11 delivery is established.

## Disposition

Documentary proposal only. No RED, source, tests, package, provider, plan transition or HOLD/DEFER change. Preserve T3–T5, C02 and M19 gates. Before implementation, require owner-confirmed workload, exact existing consumer/provider inventory, measured candidate costs and explicit admission. Voice and loudness remain independent.
