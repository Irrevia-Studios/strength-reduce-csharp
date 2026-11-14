#!/usr/bin/env python3
"""Record the Unity source-import boundary and required runtime notices."""
import argparse
import json
from pathlib import Path
import subprocess
import xml.etree.ElementTree as ET

from validation import require, save_json, sha256

ROOT = Path(__file__).resolve().parent


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output', default=str(ROOT / 'builds/package'))
    args = parser.parse_args()
    result = subprocess.run(['git', 'ls-files', '-z'], cwd=ROOT, capture_output=True, check=False)
    require(result.returncode == 0, 'Tracked-source inventory is unavailable')
    paths = [Path(item.decode('utf-8')) for item in result.stdout.split(b'\0') if item]
    csharp = [path for path in paths if path.suffix == '.cs']
    imported = [path for path in csharp if not any(part.endswith('~') or part.startswith('.') for part in path.parts)]
    expected = sorted(path.relative_to(ROOT) for path in (ROOT / 'Runtime').glob('*.cs'))
    require(sorted(imported) == expected, 'A non-runtime C# file enters the default Unity import')
    project = ET.parse(ROOT / 'StrengthReduce.csproj')
    compile_items = project.findall('.//Compile')
    require(project.findtext('.//EnableDefaultCompileItems') == 'false' and len(compile_items) == 1
            and compile_items[0].get('Include') == 'Runtime/**/*.cs', 'Unexpected desktop runtime compile boundary')
    sample = json.loads((ROOT / 'package.json').read_text())['samples'][0]['path']
    require(any(part.endswith('~') for part in Path(sample).parts), 'Samples must require explicit Unity import')
    files = [ROOT / path for path in expected]
    files += [ROOT / 'package.json', ROOT / 'Runtime/StrengthReduce.asmdef',
              ROOT / 'Runtime/csc.rsp', ROOT / 'Runtime.meta']
    files += list((ROOT / 'Runtime').glob('*.meta'))
    files += [ROOT / name for name in ('LICENSE', 'LICENSE-MIT', 'LICENSE-APACHE', 'COPYRIGHT')]
    files += [path for path in (ROOT / sample).rglob('*') if path.is_file()]
    for path in files:
        require(path.is_file() and not path.is_symlink(), 'Package input is missing or indirect')
    record = dict(complete=True, default_runtime_csharp=[path.as_posix() for path in expected],
                  desktop_tests_imported=False, review_tools_imported=False,
                  sample_path=sample, player_execution_validated=False,
                  sha256={path.relative_to(ROOT).as_posix(): sha256(path) for path in sorted(set(files))})
    save_json(Path(args.output) / 'package-inventory.json', record)
    print('PASS Unity source inventory and notice boundary', flush=True)


if __name__ == '__main__':
    main()
