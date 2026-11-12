// SPDX-License-Identifier: MIT OR Apache-2.0
#![forbid(unsafe_code)]

extern crate strength_reduce;

use strength_reduce::StrengthReducedU64;

#[inline(never)]
pub fn divide64(numerator: u64, divisor: u64) -> u64 {
    numerator / StrengthReducedU64::new(divisor)
}

#[inline(never)]
pub fn shift128(value: u128, count: u32) -> u128 {
    value >> count
}
