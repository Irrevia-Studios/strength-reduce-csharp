#!/usr/bin/env python3
"""Build the offline, pinned six-configuration library matrix."""
import argparse
import os
from pathlib import Path
import subprocess
import time

from process_policy import build_timeout, decoded_output
from toolchain import build_command, check_sdk, environment, executable
from validation import require, save_json, sha256, source_hashes

ROOT = Path(__file__).resolve().parent
PROFILES = [('debug', 'Debug', True), ('release', 'Release', False), ('release-checked', 'Release', True)]
FRAMEWORKS = ('netstandard2.1', 'net10.0')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output', default=str(ROOT / 'builds/matrix'))
    parser.add_argument('--dotnet', default=os.environ.get('DOTNET', 'dotnet'))
    args = parser.parse_args()
    out = Path(args.output).resolve()
    out.mkdir(parents=True, exist_ok=True)
    dotnet = executable(args.dotnet)
    env = environment(out, dotnet)
    record = dict(complete=False, source_sha256=source_hashes(ROOT), builds=[], commands=[])
    report = out / 'build-results.json'
    save_json(report, record)
    record['sdk'] = check_sdk(ROOT, dotnet, env)
    for profile, configuration, checked in PROFILES:
        for framework in FRAMEWORKS:
            label = profile + '-' + framework
            artifacts = out / label / 'library'
            command = build_command(dotnet, ROOT / 'StrengthReduce.csproj', artifacts, configuration, checked)
            command += ['--configfile', str(ROOT / 'NuGet.Config'), '-p:TargetFrameworks=' + framework]
            started = time.monotonic()
            try:
                result = subprocess.run(command, cwd=ROOT, env=env, text=True, capture_output=True,
                                        timeout=build_timeout(env), check=False)
                stdout, stderr, code = result.stdout, result.stderr, result.returncode
            except subprocess.TimeoutExpired as error:
                stdout, stderr, code = decoded_output(error.stdout), decoded_output(error.stderr), None
            log = out / (label + '.log')
            log.write_text(stdout + stderr)
            record['commands'].append(dict(label=label, command=command, returncode=code,
                                           seconds=round(time.monotonic() - started, 3), log=log.name))
            save_json(report, record)
            require(code == 0, 'Build did not complete: ' + label + '; see ' + str(log))
            assemblies = list((artifacts / 'bin/StrengthReduce').glob('*/StrengthReduce.dll'))
            require(len(assemblies) == 1, 'Expected exactly one assembly for ' + label)
            assembly = assemblies[0]
            assets = list((artifacts / 'obj/StrengthReduce').glob('project.assets.json'))
            require(len(assets) == 1, 'Missing offline graph for ' + label)
            import json
            require(not json.loads(assets[0].read_text())['libraries'], 'External package entered the runtime graph')
            record['builds'].append(dict(profile=profile, configuration=configuration, checked=checked,
                                         framework=framework, assembly=os.path.relpath(assembly, ROOT),
                                         sha256=sha256(assembly), assets_sha256=sha256(assets[0])))
            save_json(report, record)
            print('PASS build ' + label, flush=True)
    require(record['source_sha256'] == source_hashes(ROOT), 'Source changed during the build')
    record['complete'] = True
    save_json(report, record)
    print('PASS complete library matrix', flush=True)


if __name__ == '__main__':
    main()
