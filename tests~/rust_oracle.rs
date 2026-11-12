// SPDX-License-Identifier: MIT OR Apache-2.0
#![forbid(unsafe_code)]

extern crate strength_reduce;

use std::collections::BTreeSet;
use std::fs::File;
use std::io::{self, BufWriter, Write};
use strength_reduce::{
    StrengthReducedU8, StrengthReducedU16, StrengthReducedU32, StrengthReducedU64,
    StrengthReducedU128, StrengthReducedUsize,
};

struct Vector {
    width: u8,
    numerator: u128,
    divisor: u128,
    quotient: u128,
    remainder: u128,
}

fn edges(width: u32) -> BTreeSet<u128> {
    let maximum = if width == 128 {
        u128::MAX
    } else {
        (1_u128 << width) - 1
    };
    let mut result = BTreeSet::from([0, 1, 2, 3, 5, 7, maximum - 1, maximum]);
    for bit in 0..width {
        let power = 1_u128 << bit;
        result.insert(power - 1);
        result.insert(power);
        if power < maximum {
            result.insert(power + 1);
        }
    }
    result
}

fn next(state: &mut u128) -> u128 {
    *state ^= *state << 13;
    *state ^= *state >> 7;
    *state ^= *state << 17;
    *state
}

fn main() -> io::Result<()> {
    let output = std::env::args()
        .nth(1)
        .ok_or_else(|| io::Error::other("missing output path"))?;
    let mut vectors = Vec::new();
    let mut state = 0x6a09_e667_f3bc_c909_bb67_ae85_84ca_a73b_u128;
    macro_rules! width {
        ($primitive:ty, $reduced:ty, $tag:expr) => {{
            let bits = <$primitive>::BITS;
            let mask = <$primitive>::MAX as u128;
            let values = edges(bits);
            let mut add = |n: u128, d: u128| {
                let numerator = n as $primitive;
                let divisor = d as $primitive;
                let reduced = <$reduced>::new(divisor);
                let quotient = numerator / divisor;
                let remainder = numerator % divisor;
                assert_eq!(reduced.get(), divisor);
                assert_eq!(numerator / reduced, quotient);
                assert_eq!(numerator % reduced, remainder);
                assert_eq!(
                    <$reduced>::div_rem(numerator, reduced),
                    (quotient, remainder)
                );
                vectors.push(Vector {
                    width: $tag,
                    numerator: n,
                    divisor: d,
                    quotient: quotient as u128,
                    remainder: remainder as u128,
                });
            };
            for &divisor in &values {
                if divisor != 0 {
                    for &numerator in &values {
                        add(numerator, divisor);
                    }
                }
            }
            for _ in 0..2048 {
                let numerator = next(&mut state) & mask;
                let divisor = (next(&mut state) & mask).max(1);
                add(numerator, divisor);
            }
            assert!(std::panic::catch_unwind(|| <$reduced>::new(0)).is_err());
        }};
    }
    std::panic::set_hook(Box::new(|_| {}));
    width!(u8, StrengthReducedU8, 8);
    width!(u16, StrengthReducedU16, 16);
    width!(u32, StrengthReducedU32, 32);
    width!(u64, StrengthReducedU64, 64);
    width!(u128, StrengthReducedU128, 128);
    width!(usize, StrengthReducedUsize, 0);
    let mut writer = BufWriter::new(File::create(output)?);
    writer.write_all(b"SRCSV001")?;
    writer.write_all(&(vectors.len() as u64).to_le_bytes())?;
    for vector in &vectors {
        writer.write_all(&[vector.width])?;
        for value in [
            vector.numerator,
            vector.divisor,
            vector.quotient,
            vector.remainder,
        ] {
            writer.write_all(&(value as u64).to_le_bytes())?;
            writer.write_all(&((value >> 64) as u64).to_le_bytes())?;
        }
    }
    writer.flush()?;
    println!("PASS Rust upstream/native vectors={}", vectors.len());
    Ok(())
}
