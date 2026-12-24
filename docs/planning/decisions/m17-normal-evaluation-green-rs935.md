# Bounded normal evaluation GREEN (RS935)

RS934 delivered 143 tests first pass under executor 0.1.83. Retain all HOLDs.

Use the analytic Gaussian density and direct positive-tail composite Simpson quadrature on [abs(z),16], with 4096 panels and compensated accumulation. The analytic omitted-tail bound is phi(16)/16; quadrature error is empirically checked, not certified. This distribution-specific integration avoids new special-function coefficients and dependencies. Existing analysis kernel is capped at 256 panels and is not a qualified direct-tail kernel. Explicit budget counts 4097 kernel evaluations; zero standardized coordinate is analytic. Standardized coordinates outside [-8,8] refuse. Independent frozen N01,N02,ND01,ND02,NN01,NN02 references and location-scale controls are staged. Quantile and sampling remain open. Local qualification pending.
