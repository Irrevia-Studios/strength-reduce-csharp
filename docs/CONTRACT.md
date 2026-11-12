# Unsigned division contract

Each StrengthReduced type stores an immutable nonzero divisor and its reciprocal
or power-of-two shift. `Get()` returns the original divisor. `Divide`,
`Remainder`, `/`, `%`, and `DivRem` implement unsigned truncated division.
Combined operations return a `(Quotient, Remainder)` tuple.

For valid numerator n and divisor d, results satisfy `n = q*d + r` and `r < d`.
All fixed-width unsigned numerators are accepted. Zero divisors throw
DivideByZeroException explicitly. A zero-initialized default divisor throws
InvalidOperationException before arithmetic on every consuming entry point.
`IsValid` is the non-throwing initialization query.
Equality and hashing compare the represented divisor, including default values;
they do not consume the divisor for arithmetic.

UInt128 contains two immutable 64-bit limbs and needs no platform UInt128 API.
Its constructor takes `(high, low)`; the single-limb constructor takes `low`.
Addition, subtraction, and multiplication reject overflow explicitly. Shifts
accept 0 through 127 and discard shifted-out bits, matching fixed-width unsigned
shifts; invalid counts throw ArgumentOutOfRangeException. General division and
remainder reject zero explicitly.

StrengthReducedUSize accepts UIntPtr and follows the actual 32/64-bit process
width. Results are checked before constructing native-width values. Other
pointer widths throw PlatformNotSupportedException. No pointer dereference or
native memory operation is performed.

Division paths allocate no buffers and mutate no shared state. Immutable copies
can be used concurrently. Reflection, unsafe mutation, native memory corruption,
and a miscompiling backend remain outside safe-language guarantees. The code is
not a constant-time cryptographic primitive.
