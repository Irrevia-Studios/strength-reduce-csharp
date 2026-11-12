# Compiler diagnostics

Owned C# enables warning level 9999, all rules in the installed SDK's latest
analyzer level, nullable analysis, build-time code-style analysis, public XML
documentation, and warnings as errors. Unsafe code is disabled. Debug,
Release, and Release with checked arithmetic all use these settings.

The runtime rule exclusions are CA1512 and CA1513. They recommend framework throw
helper APIs absent from the Unity .NET Standard 2.1 profile. Explicit guarded
throws remain in place. They are excluded for portability rather than replaced
with runtime-dependent validation. No diagnostic is excluded merely because
it found a numerical or invalid-state defect.

Desktop verifier status labels are a fixed protocol, so CA1303 resource-table
localization is excluded only under tests~. The Unity API stub preserves the
external `enabled` property name with a property-scoped CA1709 allowance. These
test-only declarations are excluded from the runtime and Unity imports.

Vendored upstream Rust source retains its original bytes and is excluded from
owned formatting. Its existing deprecation/dead-code warnings have narrow
compiler allowances for the reference build; owned Rust fixtures deny warnings
and forbid unsafe code. The reference is outside the shipped C# assembly.
