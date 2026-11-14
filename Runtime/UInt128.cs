// SPDX-License-Identifier: MIT OR Apache-2.0
// Portable C# arithmetic representation; see COPYRIGHT and docs/PORTING.md.
using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace StrengthReduce
{
    /// <summary>Represents an unsigned 128-bit value using two immutable 64-bit limbs.</summary>
    public readonly struct UInt128 : IEquatable<UInt128>, IComparable<UInt128>
    {
        /// <summary>Creates an unsigned value from its high and low limbs.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UInt128(ulong high, ulong low)
        {
            High = high;
            Low = low;
        }

        /// <summary>Creates an unsigned value from its low limb.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UInt128(ulong low) : this(0, low) { }

        /// <summary>Gets the most significant 64 bits.</summary>
        public ulong High { get; }
        /// <summary>Gets the least significant 64 bits.</summary>
        public ulong Low { get; }
        /// <summary>Reports whether both limbs are zero.</summary>
        public bool IsZero { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => (High | Low) == 0; }
        /// <summary>Gets the unsigned value zero.</summary>
        public static UInt128 Zero { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => default; }
        /// <summary>Gets the unsigned value one.</summary>
        public static UInt128 One { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => new UInt128(1); }
        /// <summary>Gets the largest unsigned 128-bit value.</summary>
        public static UInt128 MaxValue { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => new UInt128(ulong.MaxValue, ulong.MaxValue); }

        /// <summary>Returns the truncated quotient and remainder; a zero divisor is rejected.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static (UInt128 Quotient, UInt128 Remainder) DivRem(UInt128 numerator, UInt128 divisor)
            => WideMath.DivRem128(numerator, divisor);

        /// <summary>Compares unsigned values by high limb and then low limb.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(UInt128 other)
        {
            int high = High.CompareTo(other.High);
            return high != 0 ? high : Low.CompareTo(other.Low);
        }

        /// <summary>Gets the most significant 64 bits.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(UInt128 other) => High == other.High && Low == other.Low;
        /// <summary>Reports value equality of both limbs.</summary>
        public override bool Equals(object? obj) => obj is UInt128 other && Equals(other);
        /// <summary>Returns a hash of both limbs.</summary>
        public override int GetHashCode() => High.GetHashCode() ^ Low.GetHashCode();

        /// <summary>Returns a fixed-width hexadecimal representation using invariant culture.</summary>
        public override string ToString()
            => "0x" + High.ToString("x16", CultureInfo.InvariantCulture)
                + Low.ToString("x16", CultureInfo.InvariantCulture);

        /// <summary>Applies the corresponding unsigned comparison or bitwise operation.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(UInt128 left, UInt128 right) => left.Equals(right);
        /// <summary>Applies the corresponding unsigned comparison or bitwise operation.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(UInt128 left, UInt128 right) => !left.Equals(right);
        /// <summary>Applies the corresponding unsigned comparison or bitwise operation.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(UInt128 left, UInt128 right) => left.CompareTo(right) < 0;
        /// <summary>Applies the corresponding unsigned comparison or bitwise operation.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(UInt128 left, UInt128 right) => left.CompareTo(right) > 0;
        /// <summary>Applies the corresponding unsigned comparison or bitwise operation.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(UInt128 left, UInt128 right) => left.CompareTo(right) <= 0;
        /// <summary>Applies the corresponding unsigned comparison or bitwise operation.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(UInt128 left, UInt128 right) => left.CompareTo(right) >= 0;
        /// <summary>Applies the corresponding unsigned comparison or bitwise operation.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 operator &(UInt128 left, UInt128 right)
            => new UInt128(left.High & right.High, left.Low & right.Low);
        /// <summary>Applies the corresponding unsigned comparison or bitwise operation.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 operator |(UInt128 left, UInt128 right)
            => new UInt128(left.High | right.High, left.Low | right.Low);
        /// <summary>Applies the corresponding unsigned comparison or bitwise operation.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 operator ^(UInt128 left, UInt128 right)
            => new UInt128(left.High ^ right.High, left.Low ^ right.Low);
        /// <summary>Applies the corresponding unsigned comparison or bitwise operation.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 operator ~(UInt128 value) => new UInt128(~value.High, ~value.Low);
        /// <summary>Shifts left by 0 through 127 bits and discards shifted-out bits.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 operator <<(UInt128 value, int count) => WideMath.ShiftLeft128(value, count);
        /// <summary>Shifts right by 0 through 127 bits; invalid counts are rejected.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 operator >>(UInt128 value, int count) => WideMath.ShiftRight128(value, count);
        /// <summary>Adds two values; overflow is rejected explicitly.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 operator +(UInt128 left, UInt128 right) => WideMath.Add128(left, right);
        /// <summary>Subtracts two values; a negative result is rejected explicitly.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 operator -(UInt128 left, UInt128 right) => WideMath.Subtract128(left, right);

        /// <summary>Multiplies two values; overflow is rejected explicitly.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 operator *(UInt128 left, UInt128 right)
        {
            UInt256 product = WideMath.Multiply128(left, right);
            if (!product.High.IsZero)
            {
                ThrowMultiplyOverflow();
            }

            return product.Low;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ThrowMultiplyOverflow()
        {
            throw new OverflowException("The unsigned 128-bit product exceeds its range.");
        }

        /// <summary>Returns the truncated quotient and remainder; a zero divisor is rejected.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 operator /(UInt128 left, UInt128 right) => DivRem(left, right).Quotient;
        /// <summary>Returns the truncated quotient and remainder; a zero divisor is rejected.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 operator %(UInt128 left, UInt128 right) => DivRem(left, right).Remainder;
        /// <summary>Provides the named BitwiseAnd operation with the corresponding operator checks.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 BitwiseAnd(UInt128 left, UInt128 right) => left & right;
        /// <summary>Provides the named BitwiseOr operation with the corresponding operator checks.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 BitwiseOr(UInt128 left, UInt128 right) => left | right;
        /// <summary>Provides the named Xor operation with the corresponding operator checks.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 Xor(UInt128 left, UInt128 right) => left ^ right;
        /// <summary>Provides the named OnesComplement operation with the corresponding operator checks.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 OnesComplement(UInt128 value) => ~value;
        /// <summary>Provides the named LeftShift operation with the corresponding operator checks.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 LeftShift(UInt128 value, int count) => value << count;
        /// <summary>Provides the named RightShift operation with the corresponding operator checks.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 RightShift(UInt128 value, int count) => value >> count;
        /// <summary>Provides the named Add operation with the corresponding operator checks.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 Add(UInt128 left, UInt128 right) => left + right;
        /// <summary>Provides the named Subtract operation with the corresponding operator checks.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 Subtract(UInt128 left, UInt128 right) => left - right;
        /// <summary>Provides the named Multiply operation with the corresponding operator checks.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 Multiply(UInt128 left, UInt128 right) => left * right;
        /// <summary>Provides the named Divide operation with the corresponding operator checks.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 Divide(UInt128 left, UInt128 right) => left / right;
        /// <summary>Provides the named Remainder operation with the corresponding operator checks.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 Remainder(UInt128 left, UInt128 right) => left % right;

    }
}
