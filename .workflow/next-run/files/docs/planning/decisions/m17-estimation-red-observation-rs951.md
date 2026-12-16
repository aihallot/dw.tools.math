# Estimation and robust statistics RED observation (RS951)

RS950 delivered C02 readiness on its first attempt with 201 passing retained tests at 42c2225e783e1d6dae1b5b06a8fd7baf283797a6. Activate C02, its task and RED only; GREEN and VERIFY remain not-ready.

## Source observation

- QuantileStatistics64 already supports finite Type-7 and nearest-rank quantiles; use p=0.5 with explicit convention. The even median must not silently use nearest-rank. Its default budget is 4096 and nonfinite values refuse. Its explicit larger budget is not automatically inherited by C02.
- DescriptiveStatistics64 has compensated finite aggregates, 4096 default observations and nullable sample variance for a singleton. FrequencyWeightedStatistics64 distinguishes null (Reject or explicit Skip) from NaN and infinity; weights are frequencies only. CorrelationStatistics64 pairs aligned finite samples and exposes typed status; StreamingMoments64 is a separate streaming contract. Do not duplicate these kernels.
- BernoulliDistribution64 exposes mass including zero outside integer support, not a sample log-likelihood contract; a valid zero likelihood is distinct from an invalid observation. NormalDistribution64 provides a bounded inverse CDF and GammaDistribution64 bounded tails; these are reuse candidates, not independently qualified inference.
- The already qualified compiled statistics roster has 29 public types (retained RS948 disposition). The local observation suite will log and verify that roster, and exercise existing quantile, missingness, descriptive and Bernoulli behavior. There is no new product API.

## Independent references and open RED work

The companion evidence records twelve analytic references, their inputs and derivations. Type-7 is the proposed raw median/MAD convention; normalized MAD is deliberately not implied. Null may be skipped only with explicit policy; NaN/Infinity are invalid. A zero MAD is distinct from undefined standardized inference. Confirm exact input and output contracts, parameter and support handling, stable log-domain evaluation, small samples, known versus estimated variance, tail choice, degrees of freedom, expected-count checks and finite/budget refusal in subsequent RED slices. The normal interval and comparison assume independent normal observations with known sigmas; the Pearson examples assume fixed or independence-model expected counts as stated. No general asymptotic validity or business decision interpretation is claimed.

The references are proposed acceptance fixtures, not completed tests of new products. Local qualification remains pending. Preserve the 201-test control set, all HOLDs, dependency locks and Discovery disposition. No production code, external packages, API admission or publication.
