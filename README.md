# Strength Reduce C#

A C# rewrite of the Rust [`strength_reduce`](https://github.com/ejmahler/strength_reduce)
crate, version 0.2.4, for repeated unsigned integer division and remainder in Unity games.

This project is independently maintained. It has no affiliation, sponsorship,
endorsement, or organizational relationship with the upstream strength_reduce
project or its maintainers. The upstream project supplies the original algorithms;
this repository contains a separate C# rewrite.

The source baseline is upstream commit
`10c15455b0ed5e92446973609fa16265d58c8fff`.
Implementation and platform validation are recorded with their corresponding
source checkpoints. Unity and IL2CPP support require execution on those backends
before a backend validation claim can be made.

```csharp
using StrengthReduce;

var divisor = new StrengthReducedU32(7);
uint quotient = 100U / divisor;   // 14
uint remainder = 100U % divisor;  // 2
(uint q, uint r) = divisor.DivRem(100U);
```

The runtime provides unsigned 8/16/32/64/128-bit and native-size divisor types.
It uses immutable values, explicit invalid-state and arithmetic checks, and
portable limbs for 128-bit operations. The arithmetic paths use no unsafe code,
native calls, or array indexing. The runtime has no external package dependency.
Cache a divisor outside
the repeated loop; measure the workload on the intended backend before making
a performance comparison.

The [Unity integration guide](docs/UNITY.md) includes installation steps and an
importable [component and prefab sample](Samples~/UnityDivision/README.md).
See the [API contract](docs/CONTRACT.md), [port mapping](docs/PORTING.md),
[build commands](docs/BUILD.md), [diagnostic policy](docs/DIAGNOSTICS.md), and
[verification records](docs/VERIFICATION.md).

## License and attribution

The rewrite uses the upstream license choice: [MIT](LICENSE-MIT) OR
[Apache-2.0](LICENSE-APACHE). Original notices remain intact.
Additional copyright notices are in [COPYRIGHT](COPYRIGHT).

Copyright (c) 2015 The RustFFT Developers.

Copyright © 2026 GlassROM.  
Copyright © 2026 Aryan Rakesh Duggal.  
Copyright © 2026 AAK Marketsphere Traders LLP.  
Copyright © 2026 Bavud Marketsphere Manufacturers Traders Private Limited.
