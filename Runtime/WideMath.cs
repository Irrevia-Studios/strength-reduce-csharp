// SPDX-License-Identifier: MIT OR Apache-2.0
// C# rewrite of strength_reduce widened arithmetic; see docs/PORTING.md.
using System;
using System.Runtime.CompilerServices;

namespace StrengthReduce
{
    internal readonly struct UInt256
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal UInt256(UInt128 high, UInt128 low)
        {
            High = high;
            Low = low;
        }

        internal UInt128 High { get; }
        internal UInt128 Low { get; }
    }

    internal static class WideMath
    {
        private const ulong Mask32 = uint.MaxValue;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void RequireInitialized(ulong divisor)
        {
            if (divisor == 0)
            {
                ThrowUninitialized();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void RequireInitialized(UInt128 divisor)
        {
            if (divisor.IsZero)
            {
                ThrowUninitialized();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void RequireNonzero(ulong divisor)
        {
            if (divisor == 0)
            {
                ThrowZeroDivisor();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void RequireNonzero(UInt128 divisor)
        {
            if (divisor.IsZero)
            {
                ThrowZeroDivisor();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static byte Narrow8(ulong value)
        {
            if (value > byte.MaxValue) { ThrowNarrow8Overflow(); }
            return (byte)value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static ushort Narrow16(ulong value)
        {
            if (value > ushort.MaxValue) { ThrowNarrow16Overflow(); }
            return (ushort)value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static uint Narrow32(ulong value)
        {
            if (value > uint.MaxValue) { ThrowNarrow32Overflow(); }
            return (uint)value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool IsPowerOfTwo(ulong value) => value != 0 && (value & (value - 1)) == 0;
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool IsPowerOfTwo(UInt128 value)
            => !value.IsZero && (value & Subtract128(value, UInt128.One)).IsZero;

        internal static int TrailingZeros(ulong value)
        {
            RequireNonzero(value);
            int result = 0;
            while ((value & 1) == 0)
            {
                value >>= 1;
                result++;
            }

            return result;
        }

        internal static int TrailingZeros(UInt128 value)
        {
            RequireNonzero(value);
            return value.Low != 0 ? TrailingZeros(value.Low) : 64 + TrailingZeros(value.High);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static ulong ShiftRight64(ulong value, int count)
        {
            if (count < 0 || count >= 64) { ThrowShiftCountOutOfRange(count); }
            return value >> count;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ulong ShiftLeft64(ulong value, int count)
        {
            if (count < 0 || count >= 64) { ThrowShiftCountOutOfRange(count); }
            return value << count;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static UInt128 ShiftLeft128(UInt128 value, int count)
        {
            if (count < 0 || count >= 128) { ThrowShiftCountOutOfRange(count); }
            if (count == 0) { return value; }
            if (count >= 64) { return new UInt128(ShiftLeft64(value.Low, count - 64), 0); }
            return new UInt128((value.High << count) | (value.Low >> (64 - count)), value.Low << count);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static UInt128 ShiftRight128(UInt128 value, int count)
        {
            if (count < 0 || count >= 128) { ThrowShiftCountOutOfRange(count); }
            if (count == 0) { return value; }
            if (count >= 64) { return new UInt128(value.High >> (count - 64)); }
            return new UInt128(value.High >> count, (value.Low >> count) | (value.High << (64 - count)));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static ulong Add64(ulong left, ulong right)
        {
            if (right > ulong.MaxValue - left)
            {
                ThrowAdd64Overflow();
            }

            return left + right;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ThrowUninitialized()
        {
            throw new InvalidOperationException("The divisor value is uninitialized.");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ThrowNarrow32Overflow()
        {
            throw new OverflowException("Value exceeds 32 bits.");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ThrowShiftCountOutOfRange(int count)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ThrowAdd64Overflow()
        {
            throw new OverflowException("The unsigned 64-bit sum exceeds its range.");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ThrowZeroDivisor()
        {
            throw new DivideByZeroException("The divisor must be nonzero.");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ThrowNarrow8Overflow()
        {
            throw new OverflowException("Value exceeds 8 bits.");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ThrowNarrow16Overflow()
        {
            throw new OverflowException("Value exceeds 16 bits.");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ThrowAdd128Overflow()
        {
            throw new OverflowException("The unsigned 128-bit sum exceeds its range.");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ThrowNegativeDifference()
        {
            throw new OverflowException("The unsigned difference would be negative.");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ThrowQuotientProductOverflow()
        {
            throw new OverflowException("The quotient product exceeds the numerator.");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static (ulong Value, ulong Carry) AddCarry(ulong left, ulong right)
        {
            ulong room = ulong.MaxValue - left;
            (ulong Value, ulong Carry) result = default;
            if (right > room)
            {
                result.Value = right - room - 1;
                result.Carry = 1;
            }
            else
            {
                result.Value = left + right;
                result.Carry = 0;
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ulong SubtractWrapping64(ulong left, ulong right)
            => left >= right ? left - right : ulong.MaxValue - (right - left) + 1;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static (UInt128 Value, ulong Carry) AddCarry128(UInt128 left, UInt128 right)
        {
            (ulong low, ulong lowCarry) = AddCarry(left.Low, right.Low);
            (ulong high, ulong firstCarry) = AddCarry(left.High, right.High);
            (ulong highValue, ulong secondCarry) = AddCarry(high, lowCarry);
            (UInt128 Value, ulong Carry) result = default;
            result.Value = new UInt128(highValue, low);
            result.Carry = firstCarry | secondCarry;
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static UInt128 Add128(UInt128 left, UInt128 right)
        {
            (UInt128 result, ulong carry) = AddCarry128(left, right);
            if (carry != 0) { ThrowAdd128Overflow(); }
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static UInt128 SubtractWrapping128(UInt128 left, UInt128 right)
        {
            ulong borrow = left.Low < right.Low ? 1UL : 0UL;
            ulong low = SubtractWrapping64(left.Low, right.Low);
            ulong high = SubtractWrapping64(SubtractWrapping64(left.High, right.High), borrow);
            return new UInt128(high, low);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static UInt128 Subtract128(UInt128 left, UInt128 right)
        {
            if (left < right) { ThrowNegativeDifference(); }
            return SubtractWrapping128(left, right);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static UInt128 Multiply64(ulong left, ulong right)
        {
            ulong leftLow = left & Mask32;
            ulong leftHigh = left >> 32;
            ulong rightLow = right & Mask32;
            ulong rightHigh = right >> 32;
            // Each scalar product has two 32-bit factors and fits in 64 bits.
            ulong lowProduct = leftLow * rightLow;
            ulong middle = Add64(leftHigh * rightLow, lowProduct >> 32);
            ulong high = middle >> 32;
            middle = Add64(leftLow * rightHigh, middle & Mask32);
            high = Add64(Add64(high, leftHigh * rightHigh), middle >> 32);
            return new UInt128(high, (middle << 32) | (lowProduct & Mask32));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static UInt256 Multiply128(UInt128 left, UInt128 right)
        {
            UInt128 p00 = Multiply64(left.Low, right.Low);
            UInt128 p01 = Multiply64(left.Low, right.High);
            UInt128 p10 = Multiply64(left.High, right.Low);
            UInt128 p11 = Multiply64(left.High, right.High);
            (ulong middle1, ulong c1) = AddCarry(p00.High, p01.Low);
            (ulong limb1, ulong c2) = AddCarry(middle1, p10.Low);
            (ulong middle2, ulong c3) = AddCarry(p01.High, p10.High);
            (ulong middle3, ulong c4) = AddCarry(middle2, p11.Low);
            (ulong limb2, ulong c5) = AddCarry(middle3, c1 + c2);
            ulong limb3 = Add64(p11.High, c3 + c4 + c5);
            return new UInt256(new UInt128(limb3, limb2), new UInt128(limb1, p00.Low));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static UInt128 MultiplyUpper256(UInt128 multiplierHigh, UInt128 multiplierLow, UInt128 value)
        {
            UInt256 low = Multiply128(multiplierLow, value);
            UInt256 high = Multiply128(multiplierHigh, value);
            // The low product contributes only its carry into the top 128 bits.
            (UInt128 _, ulong carry) = AddCarry128(low.High, high.Low);
            return Add128(high.High, new UInt128(carry));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static ulong Average64(ulong left, ulong right)
        {
            // The half-sum is at most 2^64-2; the final carry is at most one.
            return Add64(Add64(left >> 1, right >> 1), (left & right) & 1);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static UInt128 Average128(UInt128 left, UInt128 right)
        {
            return Add128(Add128(ShiftRight128(left, 1), ShiftRight128(right, 1)),
                left & right & UInt128.One);
        }

        private static int FloorLog2(ulong value)
        {
            RequireNonzero(value);
            int shift = 0;
            while (value > 1)
            {
                value >>= 1;
                shift++;
            }

            return shift;
        }

        private static int FloorLog2(UInt128 value)
        {
            RequireNonzero(value);
            return value.High != 0 ? 64 + FloorLog2(value.High) : FloorLog2(value.Low);
        }

        internal static (ulong Multiplier, int Shift, bool Add) Reciprocal64(ulong divisor)
        {
            RequireNonzero(divisor);
            int shift = FloorLog2(divisor);
            UInt128 wideDivisor = new UInt128(divisor);
            (UInt128 proposed, UInt128 remainder) = DivRem128(ShiftLeft128(UInt128.One, 64 + shift), wideDivisor);
            ulong multiplier = Narrow64(proposed);
            bool add = Subtract128(wideDivisor, remainder).Low >= ShiftLeft64(1, shift);
            if (add)
            {
                // Doubling retains the low word; the correction accounts for its top bit.
                multiplier = ShiftLeft64(multiplier, 1);
                if (ShiftLeft128(remainder, 1) >= wideDivisor) { multiplier = Add64(multiplier, 1); }
            }

            (ulong Multiplier, int Shift, bool Add) result = default;
            result.Multiplier = Add64(multiplier, 1);
            result.Shift = shift;
            result.Add = add;
            return result;
        }

        internal static (UInt128 Multiplier, int Shift, bool Add) Reciprocal128(UInt128 divisor)
        {
            RequireNonzero(divisor);
            int shift = FloorLog2(divisor);
            (UInt128 proposed, UInt128 remainder) = DividePower256By128(128 + shift, divisor);
            bool add = Subtract128(divisor, remainder) >= ShiftLeft128(UInt128.One, shift);
            if (add)
            {
                proposed = ShiftLeft128(proposed, 1);
                bool carry = (remainder.High >> 63) != 0;
                if (carry || ShiftLeft128(remainder, 1) >= divisor) { proposed = Add128(proposed, UInt128.One); }
            }

            (UInt128 Multiplier, int Shift, bool Add) result = default;
            result.Multiplier = Add128(proposed, UInt128.One);
            result.Shift = shift;
            result.Add = add;
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ulong Narrow64(UInt128 value)
        {
            if (value.High != 0) { ThrowNarrow64Overflow(); }
            return value.Low;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ThrowNarrow64Overflow()
        {
            throw new OverflowException("Value exceeds 64 bits.");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ThrowQuotientOverflow()
        {
            throw new OverflowException("The quotient exceeds 128 bits.");
        }

        private static (UInt128 Quotient, UInt128 Remainder) DividePower256By128(int count, UInt128 divisor)
        {
            RequireNonzero(divisor);
            if (count < 0 || count >= 256) { ThrowShiftCountOutOfRange(count); }
            UInt128 quotient = UInt128.Zero;
            UInt128 remainder = UInt128.Zero;
            for (int bit = 255; bit >= 0; bit--)
            {
                bool carry = (remainder.High >> 63) != 0;
                remainder = ShiftLeft128(remainder, 1);
                if (bit == count) { remainder |= UInt128.One; }
                if (carry || remainder >= divisor)
                {
                    remainder = SubtractWrapping128(remainder, divisor);
                    if (bit >= 128) { ThrowQuotientOverflow(); }
                    quotient |= ShiftLeft128(UInt128.One, bit);
                }
            }

            (UInt128 Quotient, UInt128 Remainder) result = default;
            result.Quotient = quotient;
            result.Remainder = remainder;
            return result;
        }

        internal static UInt128 DivideMax128By64(ulong divisor)
        {
            RequireNonzero(divisor);
            ulong remainder = 0;
            ulong high = 0;
            ulong low = 0;
            for (int bit = 127; bit >= 0; bit--)
            {
                bool carry = (remainder >> 63) != 0;
                remainder = (remainder << 1) | 1;
                if (carry || remainder >= divisor)
                {
                    remainder = SubtractWrapping64(remainder, divisor);
                    if (bit >= 64) { high |= ShiftLeft64(1, bit - 64); }
                    else { low |= ShiftLeft64(1, bit); }
                }
            }

            return new UInt128(high, low);
        }

        internal static UInt256 DivideMax256By128(UInt128 divisor)
        {
            RequireNonzero(divisor);
            UInt128 remainder = UInt128.Zero;
            ulong limb0 = 0;
            ulong limb1 = 0;
            ulong limb2 = 0;
            ulong limb3 = 0;
            for (int bit = 255; bit >= 0; bit--)
            {
                bool carry = (remainder.High >> 63) != 0;
                remainder = ShiftLeft128(remainder, 1) | UInt128.One;
                if (carry || remainder >= divisor)
                {
                    // A carried top bit makes the mathematical subtraction nonnegative.
                    remainder = SubtractWrapping128(remainder, divisor);
                    if (bit >= 192) { limb3 |= ShiftLeft64(1, bit - 192); }
                    else if (bit >= 128) { limb2 |= ShiftLeft64(1, bit - 128); }
                    else if (bit >= 64) { limb1 |= ShiftLeft64(1, bit - 64); }
                    else { limb0 |= ShiftLeft64(1, bit); }
                }
            }

            return new UInt256(new UInt128(limb3, limb2), new UInt128(limb1, limb0));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static UInt256 Increment256(UInt256 value)
        {
            (UInt128 low, ulong carry) = AddCarry128(value.Low, UInt128.One);
            return new UInt256(Add128(value.High, new UInt128(carry)), low);
        }

        internal static (UInt128 Quotient, UInt128 Remainder) DivRem128(UInt128 numerator, UInt128 divisor)
        {
            RequireNonzero(divisor);
            UInt128 quotient = UInt128.Zero;
            UInt128 remainder = UInt128.Zero;
            for (int bit = 127; bit >= 0; bit--)
            {
                bool carry = (remainder.High >> 63) != 0;
                ulong input = bit >= 64 ? ShiftRight64(numerator.High, bit - 64) : ShiftRight64(numerator.Low, bit);
                remainder = ShiftLeft128(remainder, 1) | new UInt128(input & 1);
                if (carry || remainder >= divisor)
                {
                    remainder = SubtractWrapping128(remainder, divisor);
                    quotient |= bit >= 64 ? new UInt128(ShiftLeft64(1, bit - 64), 0) : new UInt128(ShiftLeft64(1, bit));
                }
            }

            (UInt128 Quotient, UInt128 Remainder) result = default;
            result.Quotient = quotient;
            result.Remainder = remainder;
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static ulong Remainder64(ulong numerator, ulong quotient, ulong divisor)
        {
            UInt128 product = Multiply64(quotient, divisor);
            if (product.High != 0 || product.Low > numerator)
            {
                ThrowQuotientProductOverflow();
            }

            return numerator - product.Low;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static UInt128 Remainder128(UInt128 numerator, UInt128 quotient, UInt128 divisor)
        {
            UInt256 product = Multiply128(quotient, divisor);
            if (!product.High.IsZero || product.Low > numerator)
            {
                ThrowQuotientProductOverflow();
            }

            return Subtract128(numerator, product.Low);
        }
    }
}
