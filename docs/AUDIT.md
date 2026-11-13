# Arithmetic and package review

The reviewed boundary is caller-supplied unsigned numerators and divisors entering
the public value APIs. The review uses sequential source, disconfirmation, and
consistency passes by one reviewer. It does not represent an independent audit.

| Boundary | Enforced condition | Validation |
| --- | --- | --- |
| Constructors | Nonzero divisor before reciprocal calculation | Explicit zero tests for every width; Rust constructor rejection |
| Default values | Initialized divisor before consumption | Every consuming public entry tested and traced through IL calls |
| Scalar products | Each factor in the 32-bit limb products is bounded | Full 64-bit products compared with BigInteger |
| Carry and borrow | Explicit room/borrow branches before scalar arithmetic | Boundary matrices, random wide arithmetic, Debug and Release/checked |
| Quotient remainder | Full product fits and does not exceed numerator | Independent native/BigInteger identities and upstream vectors |
| Shifts | Explicit variable-count validation before shifting | Counts 0/63/64/127 and invalid signed/extreme counts; IL and code generation |
| Native size | 32/64-bit selection and checked narrowing | Host-width execution; other process widths remain unvalidated |
| Unity import | Only runtime C# imports by default | Tracked-source inventory, asmdef flags, sample GUID checks |
| Dependency identity | Exact upstream/maintained trees, notices, hashes | Ancestry, tree comparisons, signed authored history, empty package graph |

The restoring remainder is less than the divisor before each step. Its shifted
value has at most one additional bit. When that bit is set, modular subtraction
represents a nonnegative mathematical subtraction whose result again fits the
remainder width. When it is clear, comparison establishes subtraction validity.
Loop bounds prevent an out-of-range quotient bit position.

AddCarry branches on remaining room. Its carry is zero or one; the sum of the
two carries into a product column is explicitly represented before propagation.
Each 32-bit-factor product is at most `(2^32 - 1)^2`, which fits in ulong.
Add64 and Add128 explicitly reject excess carry. Quotient-product subtraction
checks both the upper product and ordering before subtracting.

Owned production arithmetic uses no arrays, pointers, native calls, reflection, unsafe code,
unchecked block, or aliasing assertion. Its required guards do not depend on
compiler overflow instrumentation. The C# compiler, IL interpreter or AOT
converter, native compiler, framework primitives, and hardware remain trusted
execution components. The recorded IL and x86-64 JIT output describe actual
desktop builds; Unity, IL2CPP, Burst, WebGL, ARM, and 32-bit execution require
their own evidence. Numerical correctness tests do not establish constant-time
execution or arbitrary compiler correctness.

The IL scan covers owned methods in the StrengthReduce namespace. Compiler-
generated metadata attributes and framework implementations are separate from
those arithmetic paths; their internal implementation is not reviewed by that scan.
