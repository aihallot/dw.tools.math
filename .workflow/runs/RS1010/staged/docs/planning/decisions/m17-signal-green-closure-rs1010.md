# RS1010 — Bounded signal GREEN closure

RS1009 result 1625e357ba4d8cbfd7f9bf2f6f6553d0202cdaed: 590 focused tests passed, no boundary violations. Physical attempt 001 was interrupted by disk exhaustion; DWF #142 documents the missing receipt and exceptional recovery. Operator reported archive ../rs1009-recovery-20261221173532 and RECOVERY OK. The subsequent report reuses ordinal 001 and reports firstPassSucceeded=true because original failure receipt was unavailable. This is NOT a historical first-pass success. Preserve local archive and stash; do not fabricate missing evidence.

Final report .aura/workflow/reports/RS1009/attempt-001.json: 36 scenarios, 504 raw batches, 72 summaries; all unique keys and min/median/max recomputed from raw ticks and bytes (10 MHz, 1000 calls per batch). Windows x64, .NET 11.0.1, SDK 11.0.101. Observed DFT/FFT median ratio (greater than one favors FFT):

| N | FFT faster scenarios | Ratio range | FFT bytes/call | DFT bytes/call |
|---|---:|---:|---:|---:|
| 1 | 1/6 | 0.56–1.00 | 88.000 | 80.000 |
| 2 | 0/6 | 0.44–0.83 | 104.000 | 96.000 |
| 4 | 1/6 | 0.61–1.56 | 136.000 | 128.000 |
| 8 | 5/6 | 0.54–3.34 | 200.000 | 192.000 |
| 16 | 6/6 | 2.76–9.15 | 328.000 | 320.000 |
| 32 | 6/6 | 16.49–30.51 | 584.000 | 576.000 |

Timing dispersion and apparent tiering/warmup effects preclude universal speedup or crossover claims. Allocations are current-thread bytes, not peak memory or working set. No expanded lengths or performance guarantee. Retain direct DFT, bounded radix-2 FFT, FIR, raw spectrum and raw autocorrelation contracts. Close GREEN only; independent VERIFY ready. No package or Discovery admission; all HOLDs preserved.
