#!/usr/bin/env python3
"""Reject incomplete, stale, missing, or substituted build evidence."""
import copy
import json
from pathlib import Path
import sys
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT))
from validation import completed_build, sha256, source_hashes
from process_policy import build_timeout


class EvidenceChecks(unittest.TestCase):
    def test_timeout_input(self):
        self.assertEqual(build_timeout({'STRENGTH_REDUCE_TIMEOUT': '1.5'}), 1.5)
        for value in ('0', '-1', 'nan', 'inf', '-inf', 'invalid'):
            with self.subTest(value=value), self.assertRaises(SystemExit):
                build_timeout({'STRENGTH_REDUCE_TIMEOUT': value})

    def test_completion_and_source_binding(self):
        with tempfile.TemporaryDirectory() as directory:
            out = Path(directory)
            binary = out / 'sample.dll'
            binary.write_bytes(b'fixture assembly identity')
            rows = [dict(profile=p, framework=f, assembly=str(binary), sha256=sha256(binary))
                    for p in ('debug', 'release', 'release-checked') for f in ('netstandard2.1', 'net10.0')]
            valid = dict(complete=True, source_sha256=source_hashes(ROOT), builds=rows)
            report = out / 'build-results.json'

            def write(value):
                report.write_text(json.dumps(value))

            write(valid)
            self.assertTrue(completed_build(out, ROOT)['complete'])
            for mutate in ('interrupted', 'stale', 'missing-profile', 'repeated-profile', 'wrong-digest'):
                record = copy.deepcopy(valid)
                if mutate == 'interrupted': record['complete'] = False
                elif mutate == 'stale': record['source_sha256'] = {}
                elif mutate == 'missing-profile': record['builds'].pop()
                elif mutate == 'repeated-profile': record['builds'].append(record['builds'][0])
                else: record['builds'][0]['sha256'] = '0' * 64
                write(record)
                with self.subTest(case=mutate), self.assertRaises(SystemExit):
                    completed_build(out, ROOT)
            write(valid)
            binary.unlink()
            with self.assertRaises(SystemExit): completed_build(out, ROOT)
            report.write_text('{')
            with self.assertRaises(SystemExit): completed_build(out, ROOT)
            report.unlink()
            with self.assertRaises(SystemExit): completed_build(out, ROOT)


if __name__ == '__main__':
    unittest.main()
