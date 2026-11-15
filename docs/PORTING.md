# Rust source mapping and C# changes

The source baseline is strength_reduce 0.2.4 at
`10c15455b0ed5e92446973609fa16265d58c8fff`. The entire unmodified upstream tree
and history are retained under vendor/strength-reduce.

Upstream long_multiplication.rs credits the num-biguint long-multiplication
routines. That attribution remains in the preserved source. The C# implementation
uses fixed fields and widened partial products for the corresponding operation.

| Rust source or type | C# counterpart |
| --- | --- |
| StrengthReducedU8 | StrengthReducedU8 |
| strength_reduced_u16 macro | StrengthReducedU16 |
| strength_reduced_u32 macro | StrengthReducedU32 |
| strength_reduced_u64 macro | StrengthReducedU64 |
| StrengthReducedU128 | StrengthReducedU128 |
| StrengthReducedUsize | StrengthReducedUSize using UIntPtr |
| u128 and widened products | UInt128 and fixed-field limb arithmetic |
| long_division.rs setup helpers | Bounded restoring division for reciprocal setup |
| long_multiplication.rs | Fixed-field 128/256-bit products in WideMath |

For U8/U16/U32, the reciprocal is `floor((2^(2*w)-1)/d)+1` for non-power-of-two d.
U8 uses a bounded 24-bit product to extract the quotient directly. U64/U128
use a one-word reciprocal with a cached shift and increment flag, described
below. Quotients use the upper bits of the reciprocal product. Remainders retain the upstream
reciprocal residue path for 8/32 bits and the quotient-product path for the
other widths. Power-of-two division uses shifts and masks.

C# has public default struct construction and masked shift counts. The rewrite
adds explicit initialized-state and shift-range checks. Arithmetic uses explicit
carry, borrow, range, and narrowing checks independently of compiler overflow
instrumentation. Portable limb fields replace upstream arrays and slices, so
the production implementation has no array-indexing or buffer-lifetime boundary.
No unsafe, aliasing annotation, native call, reinterpretation, or intrinsic is
needed. Bounded restoring division changes setup strategy while retaining the
same reciprocal value; it is not a measured performance improvement.

Every cached divisor type requests inlining for initialized-state queries,
getters, division, remainder, combined operations, and the corresponding
operators. Small portable arithmetic and representation helpers also request
inlining. Bounded general-division and reciprocal-setup loops remain ordinary
methods. Validation predicates remain at the point of use, while exception
construction resides in separate non-inlined helpers. Initialization guards
throw the constructed exception at the guard itself so the failure path is
explicitly non-returning in generated code. Accepted inputs, exception
types, messages, and invalid-shift parameter names are unchanged. Divisor state
remains immutable; its private cached representation can change.

Carry results and quotient/remainder tuples use direct field assignment instead
of tuple-literal construction. Their types, element names, and values are unchanged.
This avoids generic tuple constructor calls in generated native arithmetic without
introducing pointers, layout reinterpretation, or aliasing assumptions.

Inlining remains a backend decision; these annotations do not guarantee a
particular instruction sequence or performance result. The native-size API retains
its public UIntPtr signatures and explicit supported-width checks. C# 9 native-sized
integer conversions lower to numeric IL conversions without a UIntPtr method call.
The maintained Unity 6 stable and LTS branches support the required language version; the .NET Standard 2.1 API
surface and unsafe-code prohibition remain unchanged.

Debug and production evidence are separate. Passing a .NET desktop oracle does
not establish Unity or IL2CPP execution. The backend matrix and actual available
evidence are in [VERIFICATION.md](VERIFICATION.md).

## One-word reciprocal schedule

For a non-power-of-two divisor `d` of width `w` (64 or 128), let
`k = floor(log2(d))`, `B = 2^w`, and `(p,r) = div_rem(2^(w+k),d)`.
The setup division is bounded restoring division with explicit carried bits.
The quotient fits one word because `2^k < d`. Its remainder satisfies `0 <= r < d`.

If `d-r < 2^k`, store `m = p+1` with no numerator increment. Otherwise store
`m = p` and enable numerator increment. The latter condition implies
`0 < r <= 2^k`, since `2^k < d < 2^(k+1)` and `d-r >= 2^k`.
All ordinary additions, narrowing, shifts, and invalid-state guards remain explicit.

The rounded-up path returns `high_word(n*m) >> k`. Its reciprocal error is
`m*d - 2^(w+k) < 2^k`; for every `n < B` its contribution is less than `1/d`,
so it cannot increase the truncated quotient.

The rounded-down path returns `high_word((n+1)*m) >> k`. Writing `n = q*d+t`,
its untruncated value is `(n+1)/d - r*(n+1)/(d*2^(w+k))`. The subtracted term
is positive and at most `1/d`. If `t < d-1`, it cannot remove the fractional
`(t+1)/d` enough to cross below `q`. If `t = d-1`, it moves the exact integer
`q+1` strictly into `[q,q+1)`. The resulting truncated quotient is always `q`.

The maximum numerator is handled before increment: when `n = B-1`, the result
is `m >> k = floor(B/d) = floor((B-1)/d)`, because a non-power-of-two divisor
does not divide `B`. Other increments validate the carried limb before adding;
no path forms an overflowing numerator. Powers of two retain their validated
shift-and-mask path. Remainders retain their validated quotient-product path.

This schedule changes the internal representation from the preserved Rust source,
while retaining the same unsigned division and remainder contract. It requires no
new runtime dependency, architecture-specific operation, or native library.

Native-size construction validates the actual process width before creating
its cached divisor. The process width is fixed for the lifetime of a valid
value. Consuming operations validate the cached divisor's initialized state;
the cold default-value error path rechecks the actual process width to retain
unsupported-platform rejection. No separate width cache or mutable static
state is required. U128 multiplication can return only its upper half when the
division kernel needs no lower-half result.

Native result conversion selects its narrowing path from the native integer's
all-ones mask after validating initialization. The mask uses ordinary
C# 9 integer operations and becomes a platform constant in native compilation.
The 32-bit path still explicitly checks its result before conversion. This does
not remove supported-width or default-state guards.
The conversion helper is independent of divisor state; every public caller
validates initialization before producing a value for conversion.
CA1508 is suppressed only on this private conversion because its branch is
deliberately constant for a given native width. The compiler emits native
integer conversion, bitwise complement, and unsigned widening instructions;
no UIntPtr size query is needed to choose the conversion path.

U128 multiplication selects a narrower product when the numerator's high limb
fits 32 bits. The explicit bound precedes narrowing. Two 32-by-64 products then
replace full 64-by-64 products; every scalar product still has two 32-bit factors,
and each combined middle sum is below `2^64`. The other numerators retain the
full-width kernel. The same carry schedule and final overflow guard apply to
both paths. This dispatch does not assume a particular divisor.
Power-of-two, maximum-input, and reciprocal branches share one final guarded
shift, avoiding duplicate shift-control flow in the native division method.
