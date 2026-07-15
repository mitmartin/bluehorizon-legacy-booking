---
name: characterize-legacy
description: Use before modernizing the legacy booking service to capture its current behavior as characterization (golden-master) tests. Pins existing behavior so a .NET Framework to .NET 9 migration can be verified as behavior-preserving.
---

# Characterize Legacy

Use this skill when the user is about to modernize, refactor, or upgrade the legacy .NET Framework 4.8 booking service and wants a safety net first — for example, "characterize this before we upgrade," or "pin the current behavior so the migration doesn't change it."

## Why
Modernization is only trustworthy if behavior is preserved. Characterization tests document what the code **actually does today** (not what it should do) so you can run them against both the legacy and the modernized build and prove equivalence.

## When to use
- Immediately before running the modernization pipeline or an in-place upgrade.
- When adding tests to legacy code that has little or no existing coverage.

## Steps
1. Identify the seams: pick the public entry points that carry business behavior (booking creation, pricing/fare calc, availability checks, cancellation rules, status transitions). Prioritize logic with branches and money math.
2. For each, capture representative inputs and record the **current** outputs exactly as-is (including quirks, rounding, and error messages) as golden values. Do not "fix" behavior here.
3. Write tests that assert those recorded outputs. Keep them framework-agnostic where possible (xUnit/NUnit) so they compile against both the legacy and the .NET 9 target.
4. Cover edge cases the migration is most likely to break: date/time and time-zone handling, culture/`CultureInfo` formatting, decimal vs. double money math, null/empty inputs, and config-driven behavior.
5. Isolate external dependencies (DB, filesystem, clock) behind test doubles so the tests are deterministic.
6. Run the suite against the legacy build and confirm green. Record the command and results.

## After modernization
Re-run the identical suite against the .NET 9 build. Any diff is a behavior change to investigate — that is the signal, not noise. Note intentional behavior changes explicitly.

## Output
A characterization test project/suite that passes on the legacy build, plus a short list of the behaviors pinned and the highest-risk areas for the upgrade. Report the run command and pass count.
