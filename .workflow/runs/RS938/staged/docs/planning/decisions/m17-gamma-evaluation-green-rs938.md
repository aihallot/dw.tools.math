# Bounded Gamma evaluation GREEN (RS938)

RS937 delivered 155 tests first pass under executor 0.1.83. Retain all HOLDs.

Implement shape/rate Gamma on the RS921 finite profile shape [1,32], positive finite rate and scaled positive coordinate at most 128. Use a distribution-local log normalization via recurrence to at least 16 and Stirling correction through the inverse ninth power, not copied coefficients from the existing scientific Gamma provider. Lower regularized tail: positive series with decreasing-ratio remainder criterion; upper regularized tail: modified Lentz continued fraction with three successive relative-update checks. Select branches at z=shape+1; the complementary result is formed only from the directly evaluated branch. Explicit work budget counts normalization shifts, normalization evaluation and recurrence iterations per operation. Positive nonrepresentable/subnormal direct results refuse; mathematical support zeros are distinct. No normalization by truncation, no provider dependency, no certified error bound.

Stage the G01, G02, GD01, GD02 and GN01 witnesses, independent half-integer erf/erfc references, maximum-shape finite Erlang sums, direct small tails, support and budget refusals. G03 inverse, sampling, beta, independent verification and admission remain open. Local qualification pending.
