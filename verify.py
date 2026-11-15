#!/usr/bin/env python3
"""Verify arithmetic, IL, source provenance, packaging, and complete evidence."""
import argparse
from datetime import datetime, timezone
import json
import os
from pathlib import Path
import platform
import re
import subprocess
import sys
import time

import dependency_policy
from process_policy import build_timeout, decoded_output
from toolchain import build_command, check_sdk, environment, executable
from validation import completed_build, require, save_json, sha256, source_hashes

ROOT = Path(__file__).resolve().parent


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--build-dir', default=str(ROOT / 'builds/matrix'))
    parser.add_argument('--output', default=str(ROOT / 'builds/verification'))
    parser.add_argument('--dotnet', default=os.environ.get('DOTNET', 'dotnet'))
    parser.add_argument('--rustc', default=os.environ.get('RUSTC', 'rustc'))
    parser.add_argument('--node', default=os.environ.get('NODE', 'node'))
    args = parser.parse_args()
    out = Path(args.output).resolve()
    out.mkdir(parents=True, exist_ok=True)
    dotnet, rustc, node = (executable(value) for value in (args.dotnet, args.rustc, args.node))
    env = environment(out, dotnet)
    record = dict(complete=False, timestamp_utc=datetime.now(timezone.utc).isoformat(),
                  source_sha256=source_hashes(ROOT), source_commit=dependency_policy.git(ROOT, 'rev-parse', 'HEAD'),
                  architecture=platform.machine(), os=platform.system(), checks=[], arithmetic=[],
                  review_mode='single reviewer; sequential source, disconfirmation, and consistency passes',
                  unvalidated=['Unity Editor/player execution', 'IL2CPP conversion and native player',
                               '32-bit process execution', 'ARM and WebGL execution', 'Burst compilation'])
    report = out / 'results.json'
    save_json(report, record)

    def run(command, label, extra=None):
        actual_env = dict(env)
        actual_env.update(extra or {})
        started = time.monotonic()
        try:
            result = subprocess.run([str(item) for item in command], cwd=ROOT, env=actual_env,
                                    text=True, capture_output=True, timeout=build_timeout(env), check=False)
            stdout, stderr, code = result.stdout, result.stderr, result.returncode
        except subprocess.TimeoutExpired as error:
            stdout, stderr, code = decoded_output(error.stdout), decoded_output(error.stderr), None
        log = out / (label + '.log')
        log.write_text(stdout + stderr)
        record['checks'].append(dict(label=label, command=[str(item) for item in command],
                                     returncode=code, log=log.name, log_sha256=sha256(log),
                                     seconds=round(time.monotonic() - started, 3), settings=extra or {}))
        save_json(report, record)
        require(code == 0, 'Check did not complete: ' + label + '; see ' + str(log))
        print('PASS ' + label, flush=True)
        return stdout

    record['sdk'] = check_sdk(ROOT, dotnet, env)
    build = completed_build(args.build_dir, ROOT)
    record['build_record_sha256'] = sha256(Path(args.build_dir) / 'build-results.json')
    record['policy'] = dependency_policy.check(ROOT)
    save_json(report, record)
    owned_csharp = [ROOT / name for name in record['source_sha256'] if name.endswith('.cs')]
    run([dotnet, 'format', 'whitespace', ROOT, '--folder', '--include', *owned_csharp,
         '--verify-no-changes', '--verbosity', 'quiet'], 'csharp-format')
    rustfmt = executable(str(Path(rustc).with_name('rustfmt')))
    run([rustfmt, '--edition', '2024', '--check', ROOT / 'tests~/rust_oracle.rs',
         ROOT / 'tests~/rust_codegen.rs'], 'rust-format')
    run([sys.executable, ROOT / 'tests~/evidence_check.py'], 'evidence-rejection')
    run([sys.executable, '-O', ROOT / 'tests~/evidence_check.py'], 'evidence-rejection-optimized')
    record['rustc'] = run([rustc, '--version'], 'rust-version').strip()
    require(record['rustc'].startswith('rustc 1.100.0 '), 'Rust 1.100.0 is required for this reference record')
    vector_paths = []
    for mode in ('yes', 'no'):
        directory = out / ('rust-overflow-' + mode)
        directory.mkdir(exist_ok=True)
        library = directory / 'libstrength_reduce.rlib'
        run([rustc, '--edition=2015', '--crate-name', 'strength_reduce', '--crate-type=rlib',
             '--forbid', 'unsafe_code', '-A', 'deprecated', '-A', 'dead_code', '-C', 'opt-level=3',
             '-C', 'overflow-checks=' + mode, ROOT / 'vendor/strength-reduce/src/lib.rs', '-o', library],
            'rust-reference-' + mode)
        binary = directory / 'oracle'
        run([rustc, '--edition=2024', '-D', 'warnings', '-C', 'opt-level=3', '-C', 'overflow-checks=' + mode,
             '--extern', 'strength_reduce=' + str(library), ROOT / 'tests~/rust_oracle.rs', '-o', binary],
            'rust-oracle-build-' + mode)
        vectors = directory / 'vectors.bin'
        output = run([binary, vectors], 'rust-oracle-run-' + mode)
        require(re.search(r'^PASS Rust upstream/native vectors=\d+$', output, re.MULTILINE), 'Missing Rust terminal check')
        vector_paths.append(vectors)
        run([rustc, '--edition=2024', '--crate-name', 'rust_codegen', '--crate-type=lib', '-D', 'warnings',
             '-C', 'opt-level=3', '-C', 'overflow-checks=' + mode, '--emit=asm,llvm-ir',
             '--out-dir', directory, '--extern', 'strength_reduce=' + str(library), ROOT / 'tests~/rust_codegen.rs'],
            'rust-codegen-' + mode)
    require(sha256(vector_paths[0]) == sha256(vector_paths[1]), 'Rust overflow configurations produced different vectors')
    record['rust_vectors_sha256'] = sha256(vector_paths[0])
    release_runner = None
    for item in build['builds']:
        label = item['profile'] + '-' + item['framework']
        artifacts = out / label / 'runner'
        assembly = ROOT / item['assembly']
        command = build_command(dotnet, ROOT / 'tests~/ArithmeticChecks.csproj', artifacts,
                                item['configuration'], item['checked'])
        command += ['--configfile', ROOT / 'NuGet.Config', '-p:RuntimeAssemblyPath=' + str(assembly)]
        run(command, 'runner-build-' + label)
        runners = list((artifacts / 'bin/ArithmeticChecks').glob('*/ArithmeticChecks.dll'))
        require(len(runners) == 1, 'Missing verification runner for ' + label)
        runner = runners[0]
        require(sha256(runner.parent / 'StrengthReduce.dll') == item['sha256'], 'Runner loaded a different library assembly')
        output = run([dotnet, runner, vector_paths[0]], 'arithmetic-' + label)
        terminal = re.search(r'^PASS cases=(\d+) assertions=(\d+) pointer_bits=(\d+)$', output, re.MULTILINE)
        require(terminal is not None, 'Arithmetic run lacks its terminal check')
        record['arithmetic'].append(dict(profile=item['profile'], framework=item['framework'],
                                         checked=item['checked'], assembly_sha256=item['sha256'],
                                         cases=int(terminal[1]), assertions=int(terminal[2]), pointer_bits=int(terminal[3])))
        il = out / (label + '.il.txt')
        run([dotnet, runner, '--il', il], 'il-' + label)
        if label == 'release-net10.0':
            release_runner = runner
        save_json(report, record)
    require(release_runner is not None, 'Release code-generation runner is missing')
    disassembly_path = out / 'csharp-optimized.s'
    disassembly_path.unlink(missing_ok=True)
    run([dotnet, release_runner, '--codegen', '18446744073709551615'], 'csharp-codegen',
        {'COMPlus_TieredCompilation': '0', 'COMPlus_ReadyToRun': '0',
         'COMPlus_JitDisasm': 'Program:Probe* StrengthReduce.StrengthReducedU64:Divide StrengthReduce.WideMath:ShiftRight128',
         'COMPlus_JitStdOutFile': str(disassembly_path)})
    require(disassembly_path.is_file() and not disassembly_path.is_symlink(),
            'Fresh JIT assembly output is unavailable')
    disassembly = disassembly_path.read_text()
    probes = ['Probe' + width for width in ('8', '16', '32', '64', '128', 'Size')]
    probes += ['ProbeRemainder' + width for width in ('8', '16', '32', '64', '128', 'Size')]
    probes.append('ProbeShift')
    require(all('Assembly listing for method Program:' + name + '(' in disassembly for name in probes),
            'JIT division, remainder, or shift assembly output is unavailable')
    record['node'] = run([node, '--version'], 'node-version').strip()
    skill = ROOT / 'vendor/security-audit-skill/skills/security-audit'
    run([node, '--test', skill / 'validate-findings.test.cjs', skill / 'validate-coverage-ledger.test.cjs'], 'review-tool-validators')
    run([sys.executable, ROOT / 'packaging.py', '--output', out / 'package'], 'package-boundary')
    run([sys.executable, '-O', ROOT / 'dependency_policy.py'], 'policy-optimized')
    require(record['source_sha256'] == source_hashes(ROOT), 'Source changed during verification')
    completed_build(args.build_dir, ROOT)
    record['complete'] = True
    record['artifact_sha256'] = {str(path.relative_to(out)): sha256(path)
                                 for path in sorted(out.rglob('*')) if path.is_file()
                                 and path != report and not {'bin', 'obj', 'cli-home'}.intersection(path.relative_to(out).parts)
                                 and path.suffix in ('.log', '.s', '.ll', '.txt', '.json', '.tgz')}
    save_json(report, record)
    print('PASS complete verification matrix', flush=True)


if __name__ == '__main__':
    main()
