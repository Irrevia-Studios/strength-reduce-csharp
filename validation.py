"""Shared validation and source binding, including optimized Python execution."""
import hashlib
import json
from pathlib import Path


def require(condition, message):
    if not condition:
        raise SystemExit(str(message))


def sha256(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def source_hashes(root):
    root = Path(root)
    files = set(root.glob('*.py')) | set(root.glob('*.csproj'))
    for directory in ('Runtime', 'tests~', 'Samples~'):
        files.update(path for path in (root / directory).rglob('*')
                     if path.is_file() and path.suffix in ('.cs', '.rs', '.csproj', '.py', '.asmdef', '.rsp')
                     and not {'bin', 'obj', '__pycache__'}.intersection(path.relative_to(root).parts))
    for name in ('global.json', 'Directory.Build.props', 'NuGet.Config', '.editorconfig', 'package.json'):
        if (root / name).is_file():
            files.add(root / name)
    return {path.relative_to(root).as_posix(): sha256(path) for path in sorted(files)}


def save_json(path, data):
    path = Path(path)
    path.parent.mkdir(parents=True, exist_ok=True)
    temporary = path.with_suffix(path.suffix + '.tmp')
    temporary.write_text(json.dumps(data, indent=2) + '\n')
    temporary.replace(path)


def completed_build(directory, root):
    path = Path(directory) / 'build-results.json'
    try:
        record = json.loads(path.read_text())
    except (OSError, ValueError) as error:
        raise SystemExit('Complete build.py before verification: ' + str(error)) from error
    require(record.get('complete') is True, 'Build record is incomplete')
    require(record.get('source_sha256') == source_hashes(root), 'Build record belongs to different source')
    expected = {(profile, framework) for profile in ('debug', 'release', 'release-checked')
                for framework in ('netstandard2.1', 'net10.0')}
    builds = record.get('builds', [])
    require({(item['profile'], item['framework']) for item in builds} == expected and len(builds) == 6,
            'Build matrix is incomplete')
    for item in builds:
        binary = Path(root) / item['assembly']
        require(binary.is_file() and sha256(binary) == item['sha256'], 'Built assembly is missing or changed')
    return record
