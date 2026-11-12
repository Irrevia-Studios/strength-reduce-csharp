"""Pinned tool selection and local-only SDK execution settings."""
import json
import os
from pathlib import Path
import shutil
import subprocess

from validation import require


def executable(value):
    resolved = shutil.which(value)
    require(resolved is not None, 'Required executable is unavailable: ' + value)
    return str(Path(resolved).absolute())


def environment(output, dotnet):
    env = dict(os.environ)
    env.update(DOTNET_ROOT=str(Path(dotnet).resolve().parent), DOTNET_CLI_TELEMETRY_OPTOUT='1',
               DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1', DOTNET_NOLOGO='1',
               DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true', DOTNET_GENERATE_ASPNET_CERTIFICATE='false',
               DOTNET_ADD_GLOBAL_TOOLS_TO_PATH='false', DOTNET_CLI_USE_MSBUILD_SERVER='0',
               MSBUILDDISABLENODEREUSE='1', CARGO_NET_OFFLINE='true',
               DOTNET_CLI_HOME=str(Path(output) / 'cli-home'),
               NUGET_PACKAGES=str(Path(output) / 'nuget-packages'),
               NUGET_HTTP_CACHE_PATH=str(Path(output) / 'nuget-http-cache'))
    return env


def check_sdk(root, dotnet, env):
    selected = json.loads((Path(root) / 'global.json').read_text())['sdk']['version']
    result = subprocess.run([dotnet, '--version'], cwd=root, env=env, text=True,
                            capture_output=True, timeout=30, check=False)
    require(result.returncode == 0 and result.stdout.strip() == selected, 'The pinned .NET SDK is required')
    return selected


def build_command(dotnet, project, artifacts, configuration, checked):
    return [dotnet, 'build', str(project), '--nologo', '--disable-build-servers', '-m:1',
            '-nodeReuse:false', '--no-incremental', '--configuration', configuration,
            '--artifacts-path', str(artifacts), '-p:UseSharedCompilation=false',
            '-p:CheckForOverflowUnderflow=' + str(checked).lower()]
