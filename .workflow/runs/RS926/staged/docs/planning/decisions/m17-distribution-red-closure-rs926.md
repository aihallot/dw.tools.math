# M17 bounded distribution RED closure and first GREEN readiness (RS926)

## Durable basis

RS925 delivered 102 passing tests (77 statistics, 14 scientific, 11 analysis), first pass, executor 0.1.82, no warning or boundary violation. Result: 1eb0903cafa5fed5498ffe6fba3976da88fdb97f. The five executable exponential RED tests comprise actual type absence, independent decimal median/CDF, small CDF, direct tail, and endpoint/replay reference identities. Absence and analytic oracle execution do not qualify a product or sampler.

The inventories RS919, RS920 and RS921 contain 18 + 16 + 8 = 42 distinct proposed reference identities. Reviewed disposition:

| Family | Reference identities | Candidate ownership and open GREEN/VERIFY work |
| --- | --- | --- |
| Exponential | E01-E03, ED01-ED02, EN01 (6) | First slice; decimal analytic identities checked, rate refusal still a proposed product test. |
| Binomial | B01-B03, BD01-BD04, BN01 (8) | Exact small enumeration; bounded recurrence/normalization, degeneracy, discrete crossing, fixed-cost replay. |
| Poisson | P01-P03, PD01-PD02, PN01 (6) | Analytic small rates, zero-rate degeneracy, direct infinite-tail summation and discrete crossing; never truncate distribution at evaluation limit. |
| Normal | N01-N03, ND01-ND03, NN01-NN02 (8) | Independent Gaussian references, sigma refusal, standardized profile and direct complementary tail; bounded approximation still to qualify. |
| Gamma | G01-G03, GD01-GD02, GN01 (6) | Integer-shape identities and exponential reduction; shape refusal, incomplete kernels and log normalization still to qualify. |
| Beta | A01-A03, AD01-AD03, AN01-AN02 (8) | Polynomial and symmetry identities, shape refusal, complementary incomplete kernel still to qualify. |

All 42 original rows remain immutable; the other 36 are proposed references, not executed product tests. The selected candidate algorithms and separate numerical and sampling budgets from RS921-RS924 remain prerequisites. Statistics owns distribution transforms, with no new dependency, provider or copied special-function coefficients. No universal precision, convergence or cross-runtime bitwise guarantee.

## First GREEN acceptance boundary

Add only the bounded exponential product slice, preserving the existing Bernoulli, uniform, and SplitMix64 contracts. Follow existing names for density, CDF and quantile; expose survival as a direct operation. Rate must be finite and strictly positive; arguments must be finite. Negative support yields exact density/CDF zero and survival one. Evaluate nonnegative scaled coordinate up to 700; refuse unsupported or nonfinite intermediate values, and distinguish positive underflow from true support zero. Quantile zero returns zero, one refuses, and invalid input or nonrepresentable positive result refuses rather than silently clamping. Prefer stable binary64 expm1/log1p equivalents verified on the target runtime. Use direct survival and cancellation-sensitive small CDF tests, not merely a CDF-plus-survival identity. Retain the RS921 and RS924 empirical tolerance profiles.

GREEN must replace the exponential absence assertion with direct product assertions while keeping the independent decimal references; qualify density, CDF, survival, quantile and finite-domain/refusal boundaries explicitly. A sampler may be developed as a subsequent bounded GREEN run: separate immutable transform identity and explicit positive budget, one high-53-bit half-open raw word, U=0 returns zero, upper grid endpoint maps to 53 ln(2), counter advances once, invalid preflight leaves checkpoint unchanged, exhausted or unrepresentable result refuses without redraw or rollback. Independently qualify replay and refusal before claiming sampler support.

RED closure is a bounded readiness transition, not completion of M17-W01-C01 or its GREEN/VERIFY acceptance. All five remaining distributions, retained reference coverage, versioned replay, Discovery disposition, and independent verification stay open. All HOLDs and historical package contracts stay unchanged. No product mutation or admission in RS926.
