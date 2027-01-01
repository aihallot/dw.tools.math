# RS1085 candidate — bounded Audio Studio / Math reuse and readiness review

Status: **draft only**. Prepared as an isolated Git authoring branch after durable RS1084; **not selected, compiled, rehearsed, or admitted by DWF**. This document does not assert an owner receipt, a delivered capability, or qualification.

## Authority and provenance

- Source Math main: `3080bb32b723c724462a5496728a980266b1b240` (RS1084 durable report: `.aura/workflow/reports/RS1084/attempt-001.json`, outcome succeeded, attempt 1, executor 0.1.85, zero mutation-boundary violations). Canonical plan `0.1.748`, M18 in progress, M18-W01-C03-T2 done. T3/T4/T5, C02, C04/C05 remain not-ready.
- Consumer request: `OMNIA-AUDIO-MATH/r1`, released through c_coord on 2026-12-30; see `aihallot/dw.omnia.coordination/coordination/exchanges/audio-studio/math/request-r1.md`. The supplement `coordination/exchanges/audio-studio/studio-dependencies-r1.md` records Studio V1's bounded requirements and the STUDIO-LEVELS/r1 question. No Math owner reply, package adoption, new DSP contract, or public sharing of private audio is inferred.
- Separate education request: `OMNIA-DECISION-LEARNING-EXPLAINABILITY-MATH/r1`, released 2027-01-01. It requests a read-only audit of line-by-line theorem/derivation representations and M19 reuse. It is not replaced or accepted by this audio review and remains pending its own correlated answer.
- RS1083 larger-matrix capacity remains explicitly DEFER. RS1084 closed T2 only. No causal dependency from those completed operations establishes approval for audio kernels or broader matrices.

## Existing Math source evidence at this checkpoint

| Math-owned surface | Current boundary | Studio relevance / limitation |
| --- | --- | --- |
| `FiniteSignal64` | Managed direct DFT and zero-extended convolution; `MaxSamplesPerInput = 32`; bounded binary64, no certified error bound | Reference for tiny synthetic inputs, not a 160-frame pitch period or 1,024-frame audition block |
| `FiniteRadix2Fft64` | Radix-2 sizes 1/2/4/8/16/32, `MaxButterflies = 80`, no padding or fallback | No admitted FFT for 512/1,024/2,048 samples, no phase-vocoder/resynthesis guarantee |
| `FiniteFir64` | Causal zero-initial-state FIR, at most 32 samples and taps, `MaxProducts = 528`, no retained streaming state or tail | Tiny offline/reference filtering only; no continuous block-split equivalence guarantee |
| `FiniteRawAutocorrelation64` | At most 32 samples, raw nonnegative lags, no centering or normalization; `MaxProducts = 528` | Pitch tracking of a 150 Hz sinusoid at 24 kHz requires at least a 160-frame period; current contract insufficient |
| `FiniteRawSpectrum64` | Raw squared magnitudes, not PSD/loudness; direct DFT limited to 32; `MaxWork = 1056` | Not a BS.1770 meter, an EBU R 128 compliance claim, or inter-sample true-peak measurement |
| `M17-W02-C01` | RED/GREEN/VERIFY done with the bounded signals contract, documented-only semantics | Useful validated reference behavior, not an accepted Studio V1 distribution or consumer lock |

Source snapshot and exact file paths:
`src/projects/dw.tools.math.scientific/{FiniteSignal64,FiniteRadix2Fft64,FiniteFir64,FiniteRawAutocorrelation64,FiniteRawSpectrum64}.cs`.
The historical F23 scientific archive targets net10 and does not prove delivery of later M17 code to a net11 Studio consumer. Require exact package identity, target, feed/lock and acquisition evidence, or return missing.

## Consumer-first disposition to test

1. **First proof candidate: short-envelope gain and two-input crossfade on generic synthetic mono**, separated from any product-owned sound-design recipe. Before suggesting a new Math API, determine whether existing consumer code or a pinned qualified provider suffices. For a qualified candidate, document immutable input/output ownership; 24,000 frames/s; channel layout; frame interval with exclusive end; finite input/output and explicit clipping/refusal; interpolation convention; reset and cancellation; partial final block; block-split invariance; work, storage, allocation and latency. Synthetic transient, silence and adversarial splits must independently falsify incorrect behavior.
2. **Stateful delay and effects** are separate observations. Specify state lifetime, feedback bound, tail, latency, reset/cancel, aliasing and allocation. Keep artistic pedal ordering/presets in Studio. Defer nonlinear drive until anti-aliasing is independently qualified. No implicit IIR, resampling, phase accumulation or overlap-add admission.
3. **Voice pitch/neutral reconstruction** is a distinct, strictly harder proof. Compare time-domain periodicity, normalized autocorrelation and a windowed transform with explicit hypotheses. Evaluate the 512/1,024/2,048 sample proposals without changing historical 32-sample limits. Test known 150 Hz at 24 kHz (160-frame period), off-bin tone, impulse, silence (undefined pitch), edge/short block and irregular splits. Pitch estimation cannot be treated as evidence of pitch modification or duration-preserving identity reconstruction. Studio alone owns listening, voice custody, formant policy and blind trials.
4. **Level matching** requires independent qualification. At 24 kHz, a 400 ms block means exactly 9,600 frames (9,599 is incomplete). Distinguish silence, below-gate, incomplete blocks, invalid input and cancellation/reset. Integrated gated loudness and a conservative true-peak bound must be assessed against the cited ITU-R BS.1770-5 reference and EBU R 128 where relevant, for the *actual* output after gain and encoding. A sample-peak or gain-only substitute is not sufficient. Return a provider-based qualification route or an explicit DEFER, not a manufactured meter. Stereo and 48 kHz are independently scoped.
5. **Education / mathematical explanations**: preserve the independent released Math request on theorem claims, side conditions, line-by-line transformations, validation levels, counterexamples and renderer-neutral visualization. This review may identify reuse but must not accept M19, own curriculum/grading/learner mastery, or infer receipt.

## Exact proposed DWF successor (subject to normal preparation)

- Candidate ID: **RS1085**; working title: `docs: assess bounded Audio Studio DSP reuse and readiness`.
- Class: documentary, bounded, read-only audit of existing source and mandates; no product/API/test/plan mutation. A run may add a sanitized Math-owned decision/response artifact **only after normal DWF preparation**. Avoid writing any confidential source-audio, identity map, listening votes, or private repository material to Math.
- Existing native context: M18 / M18-W01 / M18-W01-C03 is active; T2 done; T3–T5 not-ready. No new task completion or lifecycle transition may be attributed to this documentary assessment.
- Required preflight: exact preceding RS1084 succeeded attempt 1 report, matching current main SHA and null pendingRun, DWF guidance/tool version current, baseline checks for all HOLD/DEFER and native/roadmap parity; verify no concurrent prepared run.
- Independent acceptance: (a) source identities and admitted limits, (b) evidence table of reusable vs unavailable capability, (c) smallest consumer-first synthetic experiment plus counterexamples and costs, (d) scope-specific response for OMNIA-AUDIO-MATH/r1 and STUDIO-LEVELS/r1, (e) explicit provider/packaging uncertainty, (f) no-change/DEFER alternatives, (g) coordination response destination via c_coord without assuming delivery.
- First post-audit decision: return documented response via c_coord; only separately consider a targeted RED admission if a named, measurable consumer need survives reuse and independently measured cost and compatibility gates. Do **not** automatically enter M18-W01-C03-T3 or M19.

## Safety and execution boundary

All M13–M17 outstanding HOLDs, M18 C02 integrated gate, M18 T3–T5 not-ready, RS1083 capacity DEFER, M19 planned/no admission, unverified NuGet/Studio graph and all cross-repository owner authorities remain unchanged. No package promotion, network outreach, recording upload, code implementation or GitHub run. This draft is **not** the `.workflow/runs/RS1085` preparation proof: the DWF executor must generate and validate a committed next-run request and immutable preparation receipt before the operator executes `dwf run next` locally.
