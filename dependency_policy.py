"""Validate local source graphs, imported history, notices, and package boundaries."""
import json
from pathlib import Path
import re
import subprocess
import xml.etree.ElementTree as ET

from validation import require, sha256


def git(root, *args):
    result = subprocess.run(['git', *args], cwd=root, text=True, capture_output=True,
                            timeout=30, check=False)
    require(result.returncode == 0, 'Git validation did not complete: ' + ' '.join(args))
    return result.stdout.strip()


def check(root):
    root = Path(root)
    count = 0
    for project in [root / 'StrengthReduce.csproj', *root.glob('tests~/**/*.csproj')]:
        if {'bin', 'obj'}.intersection(project.relative_to(root).parts):
            continue
        tree = ET.parse(project)
        require(not tree.findall('.//PackageReference'), 'External package reference in ' + project.name)
        require(not tree.findall('.//Import'), 'Additional MSBuild import in ' + project.name)
        count += 1
    require(count == 3, 'Unexpected owned project graph')
    sources = ET.parse(root / 'NuGet.Config').findall('./packageSources/*')
    require(len(sources) == 1 and sources[0].tag == 'clear', 'Package feeds must remain empty')
    props = ET.parse(root / 'Directory.Build.props')
    for name, value in [('AllowUnsafeBlocks', 'false'), ('TreatWarningsAsErrors', 'true'),
                        ('EnableNETAnalyzers', 'true'), ('AnalysisLevel', 'latest-all'),
                        ('WarningLevel', '9999'), ('GenerateDocumentationFile', 'true'),
                        ('Nullable', 'enable'), ('Deterministic', 'true')]:
        require(props.findtext('.//' + name) == value, 'Missing compiler policy: ' + name)
    excludes = props.findtext('.//DefaultItemExcludes', '')
    require('**/bin/**' in excludes and '**/obj/**' in excludes, 'Nested build artifacts must be excluded from source/reference candidates')
    runtime = list((root / 'Runtime').glob('*.cs'))
    require(len(runtime) == 8, 'Unexpected runtime source inventory')
    forbidden = r'\b(unsafe|unchecked|stackalloc|DllImport|MemoryMarshal|Marshal|BigInteger|Il2CppSetOption)\b'
    for source in runtime:
        require(re.search(forbidden, source.read_text()) is None, 'Unexpected runtime operation in ' + source.name)
        require(source.with_suffix('.cs.meta').is_file(), 'Missing Unity source metadata')
    assembly = json.loads((root / 'Runtime/StrengthReduce.asmdef').read_text())
    require(assembly['allowUnsafeCode'] is False and assembly['noEngineReferences'] is True
            and not assembly['references'], 'Unexpected Unity assembly boundary')
    for directory in ('Runtime', 'Samples~/UnityDivision'):
        response = root / directory / 'csc.rsp'
        require(response.read_text().splitlines() == ['-nullable:enable', '-warn:9999', '-warnaserror+']
                and response.with_suffix('.rsp.meta').is_file(),
                'Missing scoped Unity compiler policy: ' + directory)
    package = json.loads((root / 'package.json').read_text())
    require(not package.get('dependencies') and package['license'] == 'MIT OR Apache-2.0', 'Unexpected Unity dependency/license')
    require((root / package['samples'][0]['path'] / 'DivisionExample.prefab').is_file(), 'Unity sample is missing')
    require('guid: 21d0a5744b7e4d879309bdc8d1f84e4b' in
            (root / 'Samples~/UnityDivision/DivisionExample.prefab').read_text(), 'Sample script GUID differs')
    provenance = json.loads((root / 'vendor/PROVENANCE.json').read_text())
    for repository in provenance['repositories']:
        prefix = repository['path']
        tree = git(root, 'rev-parse', 'HEAD:' + prefix)
        require(tree == repository['tree'], 'Imported tree differs: ' + prefix)
        git(root, 'diff', '--exit-code', 'HEAD', '--', prefix)
        git(root, 'merge-base', '--is-ancestor', repository['commit'], 'HEAD')
        if not repository.get('detail'):
            require(git(root, 'rev-parse', repository['commit'] + '^{tree}') == tree,
                    'Upstream reference has a local source delta')
    record = json.loads((root / 'vendor/SECURITY_AUDIT_SKILL.json').read_text())
    for name, digest in record['sha256'].items():
        require(sha256(root / record['path'] / name) == digest, 'Maintained review tooling differs: ' + name)
    changed = git(root, 'diff', '--name-only', record['upstream_tree'], record['tree']).splitlines()
    require(sorted(changed) == sorted(record['local_changes'][0]['files']), 'Undeclared review-tool source changes')
    for name in ('LICENSE-MIT', 'LICENSE-APACHE'):
        require((root / name).read_bytes() == (root / 'vendor/strength-reduce' / name).read_bytes(),
                'Original upstream license text differs')
    for notice in ('Copyright © 2026 GlassROM.', 'Copyright © 2026 Aryan Rakesh Duggal.',
                   'Copyright © 2026 AAK Marketsphere Traders LLP.',
                   'Copyright © 2026 Bavud Marketsphere Manufacturers Traders Private Limited.'):
        require(notice in (root / 'COPYRIGHT').read_text(), 'Missing copyright notice')
    guid_values = []
    for metadata in [root / 'Runtime.meta', *root.glob('Runtime/*.meta'), *root.glob('Samples~/**/*.meta')]:
        match = re.search(r'^guid: ([0-9a-f]{32})$', metadata.read_text(), re.MULTILINE)
        require(match is not None, 'Invalid Unity metadata GUID')
        guid_values.append(match[1])
    require(len(guid_values) == len(set(guid_values)), 'Duplicate Unity metadata GUID')
    documents = [root / name for name in ('README.md', 'AGENTS.md', 'security.md', 'third_party.md', 'trademarks.md')]
    documents += list((root / 'docs').glob('*.md'))
    missing = []
    for document in documents:
        for target in re.findall(r'\]\(([^)]+)\)', document.read_text()):
            path = target.split('#', 1)[0]
            if path and '://' not in path and not (document.parent / path).exists():
                missing.append(document.name + ': ' + target)
    require(not missing, 'Missing documentation targets: ' + str(missing))
    authored = git(root, 'log', '--first-parent', '--format=%H').splitlines()
    for commit in authored:
        git(root, 'verify-commit', commit)
        require('Signed-off-by: ' in git(root, 'show', '-s', '--format=%B', commit), 'Missing authored sign-off')
    return dict(projects=count, runtime_files=len(runtime), subtree_count=len(provenance['repositories']),
                maintained_review_files=len(record['sha256']), authored_signatures=len(authored),
                unity_guids=len(guid_values), documentation_links='passed', package_graph='no external packages')


if __name__ == '__main__':
    print(json.dumps(check(Path(__file__).resolve().parent), indent=2))
