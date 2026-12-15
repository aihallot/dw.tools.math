# M17 exponential executable RED fixtures (RS925)

RS924 delivered 97 retained tests first pass. Inventory: 18 original, 16 domain and 8 numerical references (42 total). Exponential references E01-E03, ED01-ED02 and EN01 are the first slice. Other 36 references remain proposed and unchanged.

The new compiled tests independently evaluate the analytic fixture identities using decimal alternating series for small positive scaled coordinates, decimal logarithm via the atanh series for ln(2), and repeated decimal multiplication for exp(-40). They observe the missing public exponential type explicitly. A passing absence observation is RED evidence, not product qualification; replace it with direct product assertions in GREEN. The existing 97 controls are retained.

Proposed first public type ExponentialDistribution64 follows the existing statistics distribution naming. Rate is finite and strictly positive; finite x below zero gives density/CDF zero and survival one. Nonnegative scaled coordinate above 700 or nonfinite intermediate refuses. Quantile accepts zero, refuses one and invalid probabilities, and refuses nonfinite results. Sampling consumes one existing high-53-bit word, with explicit budget and versioned identity; no hidden redraw. Separate sampling qualification remains necessary. No new dependency or public product mutation. All HOLDs preserved.
