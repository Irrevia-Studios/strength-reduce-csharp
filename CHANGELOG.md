# Changes

## Unreleased

U32 division and its shared validation helpers request inlining. Exception
construction uses separate non-inlined helpers while preserving all validation
predicates and exception contracts.

## 0.1.0

Independent C# rewrite of strength_reduce 0.2.4 with unsigned 8/16/32/64/128-bit
and native-size divisor types, portable wide arithmetic, explicit invalid-state
checks, an offline build matrix, differential oracles, and a Unity package sample.
