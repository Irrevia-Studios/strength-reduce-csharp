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

The reciprocal is `floor((2^(2*w)-1)/d)+1` for non-power-of-two d. Quotients use
the upper bits of the reciprocal product. Remainders retain the upstream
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
construction resides in separate non-inlined helpers. Accepted inputs, exception
types, messages, invalid-shift parameter names, and immutable layouts are unchanged.

Carry results and quotient/remainder tuples use direct field assignment instead
of tuple-literal construction. Their types, element names, and values are unchanged.
This avoids generic tuple constructor calls in generated native arithmetic without
introducing pointers, layout reinterpretation, or aliasing assumptions.

Inlining remains a backend decision; these annotations do not guarantee a
particular instruction sequence or performance result. The native-size API retains
its portable UIntPtr conversions and explicit supported-width checks.

Debug and production evidence are separate. Passing a .NET desktop oracle does
not establish Unity or IL2CPP execution. The backend matrix and actual available
evidence are in [VERIFICATION.md](VERIFICATION.md).
