// SPDX-License-Identifier: MIT OR Apache-2.0
// C# rewrite of strength_reduce 0.2.4; see COPYRIGHT and docs/PORTING.md.
namespace StrengthReduce
{
    public readonly struct StrengthReducedU8
    {
        private readonly ushort _multiplier;
        private readonly byte _divisor;
        private readonly int _shift;

        public StrengthReducedU8(byte divisor)
        {
            WideMath.RequireNonzero(divisor);
            _divisor = divisor;
            bool powerOfTwo = WideMath.IsPowerOfTwo(divisor);
            _shift = powerOfTwo ? WideMath.TrailingZeros(divisor) : 0;
            _multiplier = powerOfTwo ? (ushort)0 : WideMath.Narrow16(WideMath.Add64(ushort.MaxValue / (ulong)divisor, 1));
        }

        public bool IsValid => _divisor != 0;

        public byte Get()
        {
            WideMath.RequireInitialized(_divisor);
            return _divisor;
        }

        public byte Divide(byte numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier == 0) { return WideMath.Narrow8(WideMath.ShiftRight64(numerator, _shift)); }
            // Products have 8-bit factors; the widened sum is checked explicitly.
            ulong high = (ulong)numerator * ((ulong)_multiplier >> 8);
            ulong low = ((ulong)numerator * ((ulong)_multiplier & byte.MaxValue)) >> 8;
            return WideMath.Narrow8(WideMath.Add64(high, low) >> 8);
        }

        public byte Remainder(byte numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier == 0) { return WideMath.Narrow8((ulong)numerator & ((ulong)_divisor - 1)); }
            ulong residue = ((ulong)_multiplier * numerator) & ushort.MaxValue;
            return WideMath.Narrow8((residue * _divisor) >> 16);
        }

        public (byte Quotient, byte Remainder) DivRem(byte numerator)
        {
            byte quotient = Divide(numerator);
            return (quotient, WideMath.Narrow8(WideMath.Remainder64(numerator, quotient, _divisor)));
        }

        public static (byte Quotient, byte Remainder) DivRem(byte numerator, StrengthReducedU8 divisor)
            => divisor.DivRem(numerator);
        public static byte operator /(byte numerator, StrengthReducedU8 divisor) => divisor.Divide(numerator);
        public static byte operator %(byte numerator, StrengthReducedU8 divisor) => divisor.Remainder(numerator);
    }
}
