// SPDX-License-Identifier: MIT OR Apache-2.0
// C# rewrite of strength_reduce 0.2.4; see COPYRIGHT and docs/PORTING.md.
namespace StrengthReduce
{
    public readonly struct StrengthReducedU64
    {
        private readonly UInt128 _multiplier;
        private readonly ulong _divisor;
        private readonly int _shift;

        public StrengthReducedU64(ulong divisor)
        {
            WideMath.RequireNonzero(divisor);
            _divisor = divisor;
            bool powerOfTwo = WideMath.IsPowerOfTwo(divisor);
            _shift = powerOfTwo ? WideMath.TrailingZeros(divisor) : 0;
            _multiplier = powerOfTwo ? UInt128.Zero : WideMath.Add128(WideMath.DivideMax128By64(divisor), UInt128.One);
        }

        public bool IsValid => _divisor != 0;

        public ulong Get()
        {
            WideMath.RequireInitialized(_divisor);
            return _divisor;
        }

        public ulong Divide(ulong numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier.IsZero) { return WideMath.ShiftRight64(numerator, _shift); }
            UInt128 high = WideMath.Multiply64(numerator, _multiplier.High);
            ulong low = WideMath.Multiply64(numerator, _multiplier.Low).High;
            return WideMath.Add128(high, new UInt128(low)).High;
        }

        public ulong Remainder(ulong numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier.IsZero) { return numerator & (_divisor - 1); }
            return WideMath.Remainder64(numerator, Divide(numerator), _divisor);
        }

        public (ulong Quotient, ulong Remainder) DivRem(ulong numerator)
        {
            ulong quotient = Divide(numerator);
            return (quotient, WideMath.Remainder64(numerator, quotient, _divisor));
        }

        public static (ulong Quotient, ulong Remainder) DivRem(ulong numerator, StrengthReducedU64 divisor)
            => divisor.DivRem(numerator);
        public static ulong operator /(ulong numerator, StrengthReducedU64 divisor) => divisor.Divide(numerator);
        public static ulong operator %(ulong numerator, StrengthReducedU64 divisor) => divisor.Remainder(numerator);
    }
}
