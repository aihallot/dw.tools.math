# M12 — Independent numerical-budget verification (RS473)

[RS472 delivered result](https://github.com/aihallot/dw.tools.math/commit/5a63be793045b4f85b1236a6764bf7733a852adc) qualified eight rational cases, ten IR digests, three recorded replay keys and independently derived values first-pass under DWF 0.1.82.

RS473 reconciles the pinned RS461–RS463 focused receipts and ledgers. It independently checks 27 recorded streaming error inequalities and 51 recorded linear-algebra error inequalities against operation-specific powers of two. For 20 finite conversion cases it independently decodes binary64 bits into exact rationals, recomputes absolute error from the rational input, and checks nearest-even choice against adjacent representable values. It reconciles nine conversion refusals, four matrix controls, eight streaming refusals, eleven linear-algebra refusals and two threshold controls as recorded evidence. An exact boundary rejection and inclusive boundary control exercise the checker.

The streaming and linear-algebra error magnitudes and refusal outcomes are recorded observations, not newly executed production calculations. No global epsilon, production assembly invocation, rebuild, full suite or publication. Alias and Discovery verification remain pending.
