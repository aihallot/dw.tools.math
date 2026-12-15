# Bounded binomial sampling GREEN (RS931)

RS930 delivered 124 tests first pass under executor 0.1.83. Retain exact inverse and approximate evaluation unchanged.

Implement RS923/RS924 fixed-cost Bernoulli comparisons on the existing high-53-bit half-open stream. Each trial consumes one raw word and one comparison, including degenerate p; zero trials consume none. Validate transform and both positive budgets (maximum 65536) before drawing. Counter exhaustion retains consumed words and refuses without partial result. Replay binds checkpoint, parameters, transform and budgets. Under ideal uniform raw words the effective success probability is ceil(p*2^53)/2^53; this finite-grid approximation is not exact arbitrary-dyadic sampling, and its absolute per-trial bias is less than 2^-53. No hidden retry or cache. No new dependency or admission. GREEN remains active, all HOLDs preserved. Local qualification pending.
