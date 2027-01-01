# RS1085 — Bounded signal processing reuse review

Baseline: 3080bb32b723c724462a5496728a980266b1b240. RS1084 closed T2 only. No lifecycle transition or capacity change.

## Source evidence

FiniteSignal64 (blob e42a4ac0baf3be2e5a01c033dc13a55595c2f55b) provides direct DFT and linear convolution with 32 samples per input. FiniteRadix2Fft64 (2ef8559e5da7a50509a09d8a37d9c59b23b7ba84) admits radix-2 lengths through 32 and 80 butterflies. FiniteFir64 (ea8b20b939f151ba40aaec84ed87477d7fea1fb8) is zero-initial-state, not streaming. FiniteRawAutocorrelation64 (e7e018a5d3e72f3015917ef8014a114393bf50b0) is raw, not normalized. FiniteRawSpectrum64 (528a85819136ab49ac8faaf94ebe92ddb04f07f2) is raw squared magnitude, not loudness. M17-W02-C01 is complete within its retained bounded contract. No package-only net11 consumer delivery is established by this review.

## Proposed qualification order

First investigate reuse for envelope gain and two-input crossfade using synthetic mono at 24 kHz. Require explicit interpolation, frame interval, finite input/output, cancellation, reset, short final block, block-split equivalence, allocation and work limits. Prefer existing qualified implementation or composition over a new API.

Voice analysis is separate: 150 Hz at 24 kHz has a 160-frame period, beyond the retained 32-sample domain. Compare direct periodicity, normalized autocorrelation and windowed transforms at candidate lengths 512, 1024 and 2048; these are not admitted limits. Use silence with undefined pitch, impulse, off-bin tone and irregular splits. Pitch estimation does not prove neutral reconstruction or duration-preserving editing.

Stateful delay, FIR/IIR, phase accumulation, resampling and overlap-add require separate evidence. Defer nonlinear drive until anti-aliasing is qualified. Artistic recipes, listening and browser latency belong to the consumer.

Integrated gated loudness and true peak require independent provider or implementation qualification against ITU-R BS.1770-5. At 24 kHz, 400 ms is 9600 frames; 9599 is incomplete. Distinguish silence, below-gate, invalid input and incomplete blocks; include inter-sample peaks, final partial block peak coverage and cancellation/reset. No sample-peak substitution. Stereo and 48 kHz are separate scopes.

## Disposition

Documentary review only. No new API, package, dependency, provider, implementation, plan transition or capacity increase. Retain all HOLDs, RS1083 larger-capacity DEFER, C02 gate, T3–T5 not-ready and M19 planned. Require a separate reuse inventory and independent synthetic qualification proposal before any RED admission. No private audio or consumer identity is included. Cross-owner correlation and delivery are separate private coordination actions.
