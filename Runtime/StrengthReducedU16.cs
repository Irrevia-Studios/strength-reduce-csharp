// SPDX-License-Identifier: MIT OR Apache-2.0
// C# rewrite of strength_reduce 0.2.4; see COPYRIGHT and docs/PORTING.md.
namespace StrengthReduce
{
    public readonly struct StrengthReducedU16
    {
        private readonly uint _multiplier;
        private readonly ushort _divisor;
        private readonly int _shift;

        public StrengthReducedU16(ushort divisor)
        {
            WideMath.RequireNonzero(divisor);
            _divisor = divisor;
            bool powerOfTwo = WideMath.IsPowerOfTwo(divisor);
            _shift = powerOfTwo ? WideMath.TrailingZeros(divisor) : 0;
            _multiplier = powerOfTwo ? (uint)0 : WideMath.Narrow32(WideMath.Add64(uint.MaxValue / (ulong)divisor, 1));
        }

        public bool IsValid => _divisor != 0;

        public ushort Get()
        {
            WideMath.RequireInitialized(_divisor);
            return _divisor;
        }

        public ushort Divide(ushort numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier == 0) { return WideMath.Narrow16(WideMath.ShiftRight64(numerator, _shift)); }
            // Products have 16-bit factors; the widened sum is checked explicitly.
            ulong high = (ulong)numerator * (_multiplier >> 16);
            ulong low = ((ulong)numerator * ((ulong)_multiplier & ushort.MaxValue)) >> 16;
            return WideMath.Narrow16(WideMath.Add64(high, low) >> 16);
        }

        public ushort Remainder(ushort numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier == 0) { return WideMath.Narrow16((ulong)numerator & ((ulong)_divisor - 1)); }
            ushort quotient = Divide(numerator);
            return WideMath.Narrow16(WideMath.Remainder64(numerator, quotient, _divisor));
        }

        public (ushort Quotient, ushort Remainder) DivRem(ushort numerator)
        {
            ushort quotient = Divide(numerator);
            return (quotient, WideMath.Narrow16(WideMath.Remainder64(numerator, quotient, _divisor)));
        }

        public static (ushort Quotient, ushort Remainder) DivRem(ushort numerator, StrengthReducedU16 divisor)
            => divisor.DivRem(numerator);
        public static ushort operator /(ushort numerator, StrengthReducedU16 divisor) => divisor.Divide(numerator);
        public static ushort operator %(ushort numerator, StrengthReducedU16 divisor) => divisor.Remainder(numerator);
    }
}
