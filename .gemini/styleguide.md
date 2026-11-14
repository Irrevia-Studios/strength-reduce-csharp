# Reviewing Strength Reduce C#

Use AGENTS.md for canonical requirements and docs/BUILD.md for offline validation.
Tie findings to reachable source and concrete arithmetic or initialization
invariants. Check every public default-value path, divisor precondition, carry,
borrow, narrowing conversion, and shift boundary. Trace quotient, remainder,
combined operations, and native-size dispatch together. Require explicit guards
independent of managed-runtime instrumentation. Preserve upstream notices,
complete source history, maintained patches, and byte-exact provenance.
Distinguish desktop evidence from Unity and IL2CPP execution.
Review compatibility against the latest stable Unity release and latest LTS
branch in docs/UNITY.md; older branches and previews are outside the target matrix.
