# Arithmetic layout

The six public StrengthReduced value types cache one nonzero divisor. Construction
selects a power-of-two shift or computes a reciprocal. Division consumes immutable
state; no state is shared or mutated during a calculation.

| Width | Reciprocal storage | Quotient path | Remainder path |
| --- | --- | --- | --- |
| 8 | 16 bits | Widened partial products | Low 16-bit residue multiplied by divisor |
| 16 | 32 bits | Widened partial products | Checked quotient product subtracted from numerator |
| 32 | 64 bits | Widened partial products | Low 64-bit residue multiplied by divisor |
| 64 | 128 bits | Upper half of widened partial products | Checked quotient product subtracted from numerator |
| 128 | 256 bits | Upper 128 bits of a 384-bit product | Checked quotient product subtracted from numerator |
| Native size | 128 bits | 64-bit path with native input/output bounds | 64-bit path with native output bounds |

For non-powers of two, the reciprocal is `ceil(2^(2*w)/d)`. Constructor-time
restoring division has a fixed 128- or 256-step bound. The hot path uses
multiplication, addition, comparison, shifts, and masks. Native-size values use
the 64-bit engine on both 32-bit and 64-bit processes; this differs from Rust's
32-bit specialization and can affect cost without changing results.

UInt128 has two readonly limbs. WideMath combines 32-bit scalar factors into
64-bit products, then propagates carry through fixed 128/256-bit values. The
256-by-128 upper-product path combines two complete 128-by-128 products.
General UInt128 division uses bounded restoring division and serves the public
portable value API independently of cached divisors.
