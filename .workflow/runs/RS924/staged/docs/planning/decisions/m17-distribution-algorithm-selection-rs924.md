# M17 distribution algorithm selection RED (RS924)

RS923 delivered 97 retained tests first pass. The 42 numerical references and proposed replay witnesses remain unchanged; none is a new product result.

## Candidate implementation sequence and ownership

Statistics owns distribution-specific transformations. Keep the existing dependency graph; do not extend the qualified scientific or analysis public contracts implicitly. A generally reusable special-function kernel requires a separate ownership and qualification decision before extraction. No coefficient duplication from the existing Gamma provider.

1. Exponential: use stable binary64 expm1/log1p equivalents where available on the target runtime, verified before use. Evaluate survival directly as exp(-rate*x), CDF as -expm1(-rate*x). Quantile uses -log1p(-p)/rate. Density uses rate*survival with explicit finite-result checks. Sampling follows RS923.
2. Binomial: bounded log-mass or mode-centered recurrence with normalization and compensated accumulation, independently check both tails. Handle n=0 and p=0/1 analytically. Quantile is the first integer crossing the inclusive CDF threshold; refuse unresolved numerical comparisons rather than claim exact crossing. Sampling uses the fixed-cost Bernoulli sequence from RS923.
3. Poisson: mode-centered recurrence or log-mass; independently sum upper tail with an explicit remainder bound, not a truncated normalization at index 512. Lambda zero is analytic. Candidate sampler uses inverse CDF with one high-53-bit draw; if the search or numerical comparison cannot be qualified, refuse without redraw. Do not truncate the law at the evaluation limit.
4. Normal: direct complementary Gaussian integral for the small tail; qualify an independently sourced bounded approximation before use. Candidate sampler uses two independent raw words and Box-Muller with an explicitly open first uniform, no cached spare. An open uniform candidate is (high52+0.5)*2^-52, exactly representable and strictly between zero and one. No hidden rejection. Quantile requires a monotone bracket and both coordinate and probability criteria.
5. Gamma and beta: candidate regularized incomplete gamma/beta kernels with bounded series or continued fractions, explicit convergence and direct complementary branches. Log normalization needs independent qualification across the full selected shape range. Existing Gamma [0.5,20] cannot establish that qualification. Candidate samplers use one high-53-bit draw and qualified inverse CDF; zero endpoint and finite bracket behavior must be explicit. No claim of full sampler coverage before the inverse is qualified.

## Numerical acceptance boundaries

Retain RS921 probability tolerances. Proposed density checks use relative error <= 2e-8 for positive reference density >= 1e-15 and absolute error <= 2e-12 below that threshold; these are empirical acceptance criteria, not proven error bounds. For inverse checks use independent reference coordinates and a scaled coordinate error <= 2e-8 * max(1,abs(reference coordinate)), plus probability residual within the existing tolerance. For discrete inverse, independently verify both neighboring CDF inequalities, including exact threshold fixtures. A rounded zero tail is not evidence of mathematical zero. Underflow or unsupported convergence must be distinguished from support zero. Cap numerical steps and raw words separately per RS923; no silent approximation on exhaustion.

Before RED closure, review the candidate profile against the complete independent reference inventory, resolve implementation ownership and explicit refusal coverage, and establish executable RED tests for the first slice. No product mutation, new dependency, admission, or HOLD movement in RS924.
