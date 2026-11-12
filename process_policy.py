"""Shared command deadlines and decoding of captured timeout output."""
import math


def decoded_output(value):
    return value.decode('utf-8', errors='replace') if isinstance(value, bytes) else value or ''


def build_timeout(env):
    try:
        value = float(env.get('STRENGTH_REDUCE_TIMEOUT', '600'))
    except ValueError as error:
        raise SystemExit('STRENGTH_REDUCE_TIMEOUT must be a positive finite number of seconds') from error
    if not math.isfinite(value) or value <= 0:
        raise SystemExit('STRENGTH_REDUCE_TIMEOUT must be a positive finite number of seconds')
    return value
