// SPDX-License-Identifier: MIT OR Apache-2.0
// C# rewrite of strength_reduce 0.2.4; see COPYRIGHT and docs/PORTING.md.
using System.Runtime.CompilerServices;

namespace StrengthReduce
{
    /// <summary>Caches a nonzero unsigned divisor for repeated division and remainder.</summary>
    public readonly struct StrengthReducedU128 : System.IEquatable<StrengthReducedU128>
    {
        private readonly UInt128 _multiplier;
        private readonly bool _increment;
        private readonly UInt128 _divisor;
        private readonly int _shift;

        /// <summary>Creates a reciprocal divisor; zero is rejected explicitly.</summary>
        public StrengthReducedU128(UInt128 divisor)
        {
            WideMath.RequireNonzero(divisor);
            _divisor = divisor;
            bool powerOfTwo = WideMath.IsPowerOfTwo(divisor);
            if (powerOfTwo)
            {
                _shift = WideMath.TrailingZeros(divisor);
                _multiplier = UInt128.Zero;
                _increment = false;
            }
            else
            {
                (UInt128 multiplier, int shift, bool increment) = WideMath.Reciprocal128(divisor);
                _multiplier = multiplier;
                _shift = shift;
                _increment = increment;
            }
        }

        /// <summary>Reports whether the divisor has been initialized.</summary>
        public bool IsValid { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => !_divisor.IsZero; }

        /// <summary>Returns the original divisor; an uninitialized value is rejected.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UInt128 Get()
        {
            WideMath.RequireInitialized(_divisor);
            return _divisor;
        }

        /// <summary>Returns the truncated unsigned quotient after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UInt128 Divide(UInt128 numerator)
        {
            WideMath.RequireInitialized(_divisor);
            UInt128 quotient = numerator;
            if (!_multiplier.IsZero)
            {
                if (_increment && numerator == UInt128.MaxValue)
                {
                    quotient = _multiplier;
                }
                else
                {
                    if (_increment) { numerator = WideMath.Increment128(numerator); }
                    quotient = numerator.High <= uint.MaxValue
                        ? WideMath.MultiplyHigh96(numerator.Low, WideMath.Narrow32(numerator.High), _multiplier)
                        : WideMath.MultiplyHigh128(numerator, _multiplier);
                }
            }

            return WideMath.ShiftRight128(quotient, _shift);
        }

        /// <summary>Returns the unsigned remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UInt128 Remainder(UInt128 numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier.IsZero) { return numerator & WideMath.Subtract128(_divisor, UInt128.One); }
            return WideMath.Remainder128(numerator, Divide(numerator), _divisor);
        }

        /// <summary>Returns the quotient and remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public (UInt128 Quotient, UInt128 Remainder) DivRem(UInt128 numerator)
        {
            UInt128 quotient = Divide(numerator);
            (UInt128 Quotient, UInt128 Remainder) result = default;
            result.Quotient = quotient;
            result.Remainder = WideMath.Remainder128(numerator, quotient, _divisor);
            return result;
        }

        /// <summary>Returns the quotient and remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static (UInt128 Quotient, UInt128 Remainder) DivRem(UInt128 numerator, StrengthReducedU128 divisor)
            => divisor.DivRem(numerator);
        /// <summary>Returns the truncated unsigned quotient after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 operator /(UInt128 numerator, StrengthReducedU128 divisor) => divisor.Divide(numerator);
        /// <summary>Returns the unsigned remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 operator %(UInt128 numerator, StrengthReducedU128 divisor) => divisor.Remainder(numerator);
        /// <summary>Reports whether two values represent the same divisor, including default values.</summary>
        public bool Equals(StrengthReducedU128 other) => _divisor.Equals(other._divisor);
        /// <summary>Reports whether the object represents the same divisor value.</summary>
        public override bool Equals(object? obj) => obj is StrengthReducedU128 other && Equals(other);
        /// <summary>Returns a hash of the represented divisor value.</summary>
        public override int GetHashCode() => _divisor.GetHashCode();
        /// <summary>Compares represented divisor values, including default values.</summary>
        public static bool operator ==(StrengthReducedU128 left, StrengthReducedU128 right) => left.Equals(right);
        /// <summary>Compares represented divisor values for inequality.</summary>
        public static bool operator !=(StrengthReducedU128 left, StrengthReducedU128 right) => !left.Equals(right);

    }
}
