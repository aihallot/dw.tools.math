# Bounded normal inverse GREEN (RS936)

RS935 delivered 147 tests first pass under executor 0.1.83. Retain all HOLDs.

Reuse direct Gaussian tails with standardized bisection on [0,8], symmetry, explicit total kernel evaluation budget up to 262144 and existing per-tail budget. Require bracket width <=1e-10 and relative tail residual <=2e-8, then recheck the projected coordinate and residual. These are empirical acceptance criteria, not certified quadrature or root error bounds. Infinite endpoints and out-of-profile targets refuse; median is analytic. Independent reference quantiles and projection/work refusals staged. Sampling remains open. No new dependency or admission. Local qualification pending.
