# M14 W02 C01 — Bounded anchored civil recurrence GREEN (RS874)

RS873 delivered at `f966c22d91a1f485464e4a99662209853e037f2f`, attempt 001, first-pass success, executor 0.1.82. Twenty tests passed; the calendar label and inverse ISO slice is delivered.

Stage the four recurrence types and five focused typed tests implementing the RS869 contract. Reuse CalendarPeriod with explicit clamp for monthly/yearly slot markers, and the retained CivilDate coordinate for daily/weekly slots. Offset is incremented relative to the anchor in a bounded long coordinate rather than multiplying an unbounded recurrence index. Charge pre-window, invalid and excluded slots exactly as specified. Validate and snapshot raw exclusion input before expansion; return a read-only snapshot only on complete success. Replace the four recurrence absence assertions with positive compiled controls; retain the three business-day gaps and historical RED evidence.

Local tests establish the actual result. No independent VERIFY, business-day implementation, new dependency, provider, registry or distribution admission. GREEN remains active. Roadmap 0.1.541.
