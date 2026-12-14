# M14 W02 C03 — Independent versioned calendar-window VERIFY (RS914)

RS913 delivered financial reference verification at `71146e355ecf09566bb7c388a51a8c7ad57953da`, attempt 001, first-pass success, executor 0.1.82: 30 identities (27 direct and three selection boundaries), 475 comparison pairs, 56 temporal/API and 96 legacy tests. VERIFY remains in progress.

Stage the 26 distinct frozen calendar-window identities W01–W08 and CW01–CW18. Test exact UTC endpoints, durations, source identity and original local labels with independent explicit-offset DateTimeOffset arithmetic (no host zone or provider-generated expectations). Verify both fold candidates and all gap refusals, nanosecond exactness and nonrepresentable fractions, budget/count/order/identity/policy refusals, immutable snapshots, shared boundaries and real Brussels half-open endpoint membership.

Independently scan 366 daily windows covering the leap year 2024 under the pinned Brussels rules, with literal midnight offset change boundaries on April 1 and October 28. Check each positive interval, membership, adjacency and exact yearly elapsed duration. The scan is bounded to the stated year and ruleset; it does not certify arbitrary zone versions or calendar generation. Local tests are pending; preserve existing zone and window tests and all production source, lock files and historical evidence.

Next: independently verify 28 irregular-series identities, then final compatibility and API/Discovery disposition. No provider, registry or distribution admission. C04 and other HOLDs unchanged. Roadmap 0.1.581.
