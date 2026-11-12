// SPDX-License-Identifier: MIT OR Apache-2.0
// C# rewrite of strength_reduce 0.2.4; see COPYRIGHT and docs/PORTING.md.
namespace StrengthReduce
{
    public readonly struct StrengthReducedU128
    {
        private readonly UInt128 _multiplierHigh;
        private readonly UInt128 _multiplierLow;
        private readonly UInt128 _divisor;
        private readonly int _shift;

        public StrengthReducedU128(UInt128 divisor)
        {
            WideMath.RequireNonzero(divisor);
            _divisor = divisor;
            bool powerOfTwo = WideMath.IsPowerOfTwo(divisor);
            _shift = powerOfTwo ? WideMath.TrailingZeros(divisor) : 0;
            if (powerOfTwo)
            {
                _multiplierHigh = UInt128.Zero;
                _multiplierLow = UInt128.Zero;
            }
            else
            {
                UInt256 multiplier = WideMath.Increment256(WideMath.DivideMax256By128(divisor));
                _multiplierHigh = multiplier.High;
                _multiplierLow = multiplier.Low;
            }
        }

        public bool IsValid => !_divisor.IsZero;

        public UInt128 Get()
        {
            WideMath.RequireInitialized(_divisor);
            return _divisor;
        }

        public UInt128 Divide(UInt128 numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplierHigh.IsZero) { return WideMath.ShiftRight128(numerator, _shift); }
            return WideMath.MultiplyUpper256(_multiplierHigh, _multiplierLow, numerator);
        }

        public UInt128 Remainder(UInt128 numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplierHigh.IsZero) { return numerator & WideMath.Subtract128(_divisor, UInt128.One); }
            return WideMath.Remainder128(numerator, Divide(numerator), _divisor);
        }

        public (UInt128 Quotient, UInt128 Remainder) DivRem(UInt128 numerator)
        {
            UInt128 quotient = Divide(numerator);
            return (quotient, WideMath.Remainder128(numerator, quotient, _divisor));
        }

        public static (UInt128 Quotient, UInt128 Remainder) DivRem(UInt128 numerator, StrengthReducedU128 divisor)
            => divisor.DivRem(numerator);
        public static UInt128 operator /(UInt128 numerator, StrengthReducedU128 divisor) => divisor.Divide(numerator);
        public static UInt128 operator %(UInt128 numerator, StrengthReducedU128 divisor) => divisor.Remainder(numerator);
    }
}
