"""Only fixed checks. Issue text, secrets and repo contents never enter prompts."""
import json
import os
import pathlib
import shutil
import subprocess
import time
import hashlib
from hub import Blocked, GIT
from winjob import bounded

HERE = pathlib.Path(__file__).resolve().parent
BASE = pathlib.Path('D:/Ca_Nhan/StudioRunner/bridge02')
UNITY = pathlib.Path('D:/Unity/Vervion/6000.3.21f1/Editor/Unity.exe')
CLAUDE = pathlib.Path.home()/'.local/bin/claude.exe'
CODEX = pathlib.Path(os.environ['APPDATA'])/'npm/node_modules/@openai/codex/node_modules/@openai'/'codex-win32-x64/vendor'/'x86_64-pc-windows-msvc/bin/codex.exe'
EXPECTED = '6000.3.21f1 scene=1 magnitude=5'
LIMIT = 180

def digest(data):
    return hashlib.sha256(data).hexdigest()

def git(*args):
    result = subprocess.run([GIT, '-C', str(HERE), *args], timeout=12, capture_output=True)
    if result.returncode:
        raise Blocked('git_error')
    return result.stdout.decode().strip()

def branch(j):
    ref = 'codex/studio-' + str(j['id'])
    if git('branch', '--list', ref) == '':
        git('branch', ref, j['sha'])
    if git('rev-parse', 'refs/heads/' + ref) != j['sha']:
        raise Blocked('branch_mismatch')
    return ref

def resources():
    if shutil.disk_usage(BASE).free < 2*1024**3 or shutil.disk_usage(os.environ['SystemDrive']+'/').free < 768*1024**2:
        raise Blocked('disk_reserve')

def run(command, cwd, tick, name, prompt=''):
    if command[0] != {'codex':CODEX,'unity':UNITY,'claude':CLAUDE}.get(name):
        raise Blocked('command_denied')
    resources()
    env = {k:v for k,v in os.environ.items() if k.upper() in {
        'APPDATA','LOCALAPPDATA','USERPROFILE','HOMEDRIVE','HOMEPATH','SYSTEMROOT',
        'PATH','PATHEXT','COMSPEC','PROGRAMDATA','PROGRAMFILES','PROGRAMFILES(X86)',
        'COMMONPROGRAMFILES','PROGRAMW6432','ALLUSERSPROFILE','SYSTEMDRIVE','NUMBER_OF_PROCESSORS',
        'COMMONPROGRAMFILES(X86)','COMMONPROGRAMW6432','PROCESSOR_ARCHITECTURE','USERDOMAIN','USERNAME','WINDIR','COMPUTERNAME','OS'}}
    env.update(UPM_CACHE_ROOT=str(BASE/'tmp'/'upm'), TEMP=str(BASE/'tmp'), TMP=str(BASE/'tmp'), PYTHONUTF8='1',
               DISABLE_AUTOUPDATER='1', CLAUDE_CODE_DISABLE_NONESSENTIAL_TRAFFIC='1')
    start = time.monotonic()
    if not pathlib.Path(command[0]).is_file():
        raise Blocked(name+'_missing')
    with bounded(command,cwd,env) as proc:
        data = b'!' + prompt.encode()
        for _ in range(LIMIT+1):
            try:
                output, _ = proc.communicate(input=data, timeout=2)
                break
            except subprocess.TimeoutExpired:
                data = None
                if time.monotonic()-start > LIMIT:
                    raise Blocked(name+'_timeout')
                resources()
                tick()
        else:
            raise Blocked(name+'_timeout')
        if proc.returncode:
            raise Blocked(name+'_exit_'+str(proc.returncode))
        return output.decode('utf-8',errors='replace').strip()

def unity(folder, tick):
    project = folder/'probe'
    for sub in ('Assets/Editor','Packages','ProjectSettings'):
        (project/sub).mkdir(exist_ok=True, parents=True)
    shutil.copyfile(HERE/'StudioProbe.cs', project/'Assets/Editor/StudioProbe.cs')
    (project/'Packages/manifest.json').write_text('{"dependencies":{}}')
    (project/'ProjectSettings/ProjectVersion.txt').write_text('m_EditorVersion: 6000.3.21f1\n')
    proof = project/'probe.txt'
    if proof.exists():
        raise Blocked('unexpected_old_unity_proof')
    run([UNITY,'-batchmode','-nographics','-quit','-projectPath',project,
         '-executeMethod','StudioProbe.Check','-logFile','NUL'], folder, tick, 'unity')
    if not proof.exists() or proof.read_text() != EXPECTED:
        raise Blocked('unity_proof_invalid')
    return digest(proof.read_bytes())

def question(kind):
    if kind == 'scene-check':
        return ('An isolated Unity scene yielded one root and vector (3,4,0). '
                'Compute its Euclidean magnitude. Return BRIDGE_SCENE_<integer> only.', 'BRIDGE_SCENE_5')
    return ('A checkpoint has 1 successful scene probe and 1 successful CLI response. '
            'A restart sees this same issue ID and verified hashes. Count additional CLI calls '
            'necessary to publish the cached result without duplicate work. '
            'Return BRIDGE_REPLAY_<integer> only.', 'BRIDGE_REPLAY_0')

def codex(folder, tick, kind):
    prompt, expected = question(kind)
    raw = run([CODEX,'-a','never','exec','--ephemeral','--ignore-user-config',
               '--skip-git-repo-check','--sandbox','read-only','--disable','apps',
               '--disable','shell_tool','--disable','multi_agent','--disable','plugins',
               '-c','model_reasoning_effort="low"','--json','-'],folder,tick,'codex',
              'No tools. Only answer the following fixed smoke check. '+prompt)
    answer = None
    usage = None
    for line in raw.splitlines():
        event = json.loads(line)
        item = event.get('item',{})
        if item.get('type') in ('command_execution','mcp_tool_call','web_search'):
            raise Blocked('unexpected_tool')
        if event['type'] == 'item.completed' and item.get('type') == 'agent_message':
            answer = item['text'].strip()
        if event['type'] == 'turn.completed':
            usage = event['usage']
    if answer != expected or usage is None:
        raise Blocked('codex_unverified')
    return {'answer':expected,'input':int(usage['input_tokens']),'output':int(usage['output_tokens'])}

def review_packet(j):
    return ('Summary only. Review code independently from a clean checkout. '
            'Unity headless is not a gameplay screenshot. '+j['kind']+' '+j['result']['answer'])

def claude(folder,tick,j):
    # Only a separate source review counts. No automatic PASS from an answer check.
    return 'MANUAL_PENDING'

def gemini(folder,tick,j):
    return 'MANUAL_PENDING'
