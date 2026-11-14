# Changes

## Unreleased

Native-size instances cache their validated process width, and U128 division
uses a dedicated high-product kernel. Wide reciprocal tests include quotient
transitions immediately above and below multiples near the input limit.

U64/U128 use one-word reciprocal multiplication with an overflow-safe averaging
correction. U8 extracts its quotient from one bounded widened product. Native-size
conversions use C# 9 numeric operations with unchanged public UIntPtr signatures.
The maintained baseline is the latest stable Unity release and latest LTS branch;
the UPM floor is Unity 6.3.

All cached divisor widths request inlining for their consuming operations and
shared arithmetic helpers. Exception construction uses separate non-inlined
helpers while preserving all validation predicates and exception contracts.
Carry and quotient/remainder tuples use direct field assignment with unchanged
public types and values. Code-generation checks cover division and remainder
for every width.

## 0.1.0

Independent C# rewrite of strength_reduce 0.2.4 with unsigned 8/16/32/64/128-bit
and native-size divisor types, portable wide arithmetic, explicit invalid-state
checks, an offline build matrix, differential oracles, and a Unity package sample.
