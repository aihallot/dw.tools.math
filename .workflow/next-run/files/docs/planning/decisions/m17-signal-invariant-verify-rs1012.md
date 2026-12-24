# M17 bounded signal invariant verification — RS1012

## Baseline and intent

RS1011 succeeded on its first attempt with 593 focused tests and no mutation-boundary violations (result commit 4b680976f6f61a959dcdd5582fa0cfc6dd7f2480). Its four independent analytic reference tests remain retained. RS1012 adds independent mathematical invariant checks, pending local execution.

## Verification matrix

- FFT: all six admitted lengths, forward Parseval energy identity and inverse round-trip for small integer complex fixtures whose transformed components are also in the inverse admission domain.
- Raw squared spectrum: energy identity for complex and real inputs, conjugate-bin magnitude symmetry for real inputs at every length 1–32 (including odd lengths).
- Causal FIR: linearity in input with exact small integer fixtures at all 1,024 ordered input/tap length pairs.
- Raw real autocorrelation: zero-lag energy, reversal, signed lag sum identity and absolute lag bound at every length 1–32, using exact integer fixtures.
- Replay: all four kernels preserve supplied input arrays and return identical values on repeated calls with the same small fixtures, across six admitted FFT lengths. This does not claim cross-platform bitwise reproducibility or immutable result arrays.

Floating comparisons use absolute fixture tolerances of 1e-8 for energy and symmetry and 1e-10 for round-trip components; neither tolerance denotes a certified error bound. Integer identities are exact for the deliberately small fixtures. Historical direct signal and other retained focused tests remain mandatory. No production source, numerical limits, public API, package or Discovery changes are admitted. All HOLDs remain in force. The exceptional RS1009 recovery history is retained unchanged.

VERIFY remains in progress pending the local verdict and subsequent API/Discovery disposition.
