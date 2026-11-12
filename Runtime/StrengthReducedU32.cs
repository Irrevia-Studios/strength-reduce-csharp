// SPDX-License-Identifier: MIT OR Apache-2.0
// C# rewrite of strength_reduce 0.2.4; see COPYRIGHT and docs/PORTING.md.
namespace StrengthReduce
{
    public readonly struct StrengthReducedU32
    {
        private readonly ulong _multiplier;
        private readonly uint _divisor;
        private readonly int _shift;

        public StrengthReducedU32(uint divisor)
        {
            WideMath.RequireNonzero(divisor);
            _divisor = divisor;
            bool powerOfTwo = WideMath.IsPowerOfTwo(divisor);
            _shift = powerOfTwo ? WideMath.TrailingZeros(divisor) : 0;
            _multiplier = powerOfTwo ? (ulong)0 : WideMath.Add64(ulong.MaxValue / (ulong)divisor, 1);
        }

        public bool IsValid => _divisor != 0;

        public uint Get()
        {
            WideMath.RequireInitialized(_divisor);
            return _divisor;
        }

        public uint Divide(uint numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier == 0) { return WideMath.Narrow32(WideMath.ShiftRight64(numerator, _shift)); }
            // Products have 32-bit factors; the widened sum is checked explicitly.
            ulong high = (ulong)numerator * (_multiplier >> 32);
            ulong low = ((ulong)numerator * ((ulong)_multiplier & uint.MaxValue)) >> 32;
            return WideMath.Narrow32(WideMath.Add64(high, low) >> 32);
        }

        public uint Remainder(uint numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier == 0) { return WideMath.Narrow32((ulong)numerator & ((ulong)_divisor - 1)); }
            ulong residue = WideMath.Multiply64(_multiplier, numerator).Low;
            return WideMath.Narrow32(WideMath.Multiply64(residue, _divisor).High);
        }

        public (uint Quotient, uint Remainder) DivRem(uint numerator)
        {
            uint quotient = Divide(numerator);
            return (quotient, WideMath.Narrow32(WideMath.Remainder64(numerator, quotient, _divisor)));
        }

        public static (uint Quotient, uint Remainder) DivRem(uint numerator, StrengthReducedU32 divisor)
            => divisor.DivRem(numerator);
        public static uint operator /(uint numerator, StrengthReducedU32 divisor) => divisor.Divide(numerator);
        public static uint operator %(uint numerator, StrengthReducedU32 divisor) => divisor.Remainder(numerator);
    }
}
