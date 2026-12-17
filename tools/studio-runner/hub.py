"""Fixed-host issue transport. Never log HTTP bodies, headers or credential helper output."""
import json
import os
import re
from pathlib import Path
import subprocess
import urllib.error
import urllib.request

REPO = 'dug998/TanTu2D'
OWNER = 93699708
PARENT = 5
PARENT_ID = 7065767788
GIT = Path(os.environ['ProgramFiles'])/'Git/cmd/git.exe'
ROOT = '/repos/' + REPO

class Blocked(Exception):
    pass

class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, *args):
        return None

def credential(allow_gcm=False):
    if os.environ.get('STUDIO_GITHUB_TOKEN'):
        return os.environ['STUDIO_GITHUB_TOKEN']
    if not allow_gcm:
        raise Blocked('scoped_auth_missing')
    proc = subprocess.run([GIT, '-c', 'credential.interactive=false', 'credential', 'fill'],
        input=b'protocol=https\nhost=github.com\nusername=dug998\npath=dug998/TanTu2D.git\n\n',
        capture_output=True, timeout=18,
        env=dict(os.environ, GIT_TERMINAL_PROMPT='0', GCM_INTERACTIVE='never'))
    for line in proc.stdout.splitlines():
        if proc.returncode == 0 and line.startswith(b'password='):
            return line[9:].decode()
    raise Blocked('github_auth_missing')

def permitted(verb, route, data):
    if verb=='GET':
        return data is None and (route in ['/user', ROOT, ROOT+'/labels', ROOT+'/labels?per_page=100',
            ROOT+'/issues?labels=studio%3Aready&state=open&sort=created&direction=asc&per_page=100']
            or bool(re.fullmatch(ROOT+r'/issues/(?:comments/)?[1-9]\d*(?:/comments\?per_page=100)?', route)))
    if verb=='DELETE':
        return bool(re.fullmatch(ROOT+r'/issues/\d+/labels/studio%3A(?:ready|running)',route))
    if verb!='POST' or not isinstance(data,dict):
        return False
    if route==ROOT+'/labels':
        return (set(data)=={'name','color'} and data['name'] in {
            'studio:'+x for x in ['ready','running','review','blocked','done']}
            and bool(re.fullmatch('[0-9a-f]{6}', data['color'])))
    if re.fullmatch(ROOT+r'/issues/\d+/labels',route):
        return data in [{'labels':['studio:'+x]} for x in ('running','blocked','review')]
    if re.fullmatch(ROOT+r'/issues/\d+/comments',route) and set(data)=={'body'}:
        body=data['body']
        return (len(body)<=3000 and body.startswith(('**STUDIO RUNNER','**STUDIO-BRIDGE-02','**BLOCKED**'))
                and not re.search(r'(?i)bearer\s+|github_pat_|gh[pousr]_|sk-[a-z0-9]{12}|-----BEGIN|[A-Z]:[\\/]|@',body))
    return False

class Hub:
    def __init__(self,allow_gcm=False):
        self.opener = urllib.request.build_opener(NoRedirect)
        self.token = credential(allow_gcm)
        if self.api('/user')['id'] != OWNER:
            raise Blocked('wrong_account')

    def api(self, route, data=None, method=None):
        verb = method or ('GET' if data is None else 'POST')
        if not permitted(verb,route,data):
            raise Blocked('github_route_denied')
        request = urllib.request.Request('https://api.github.com' + route,
            data=json.dumps(data).encode() if data is not None else None, method=method,
            headers={'User-Agent':'TanTu-Studio-Runner', 'Accept':'application/vnd.github+json',
                     'Authorization':'Bearer ' + self.token, 'Content-Type':'application/json'})
        try:
            with self.opener.open(request, timeout=15) as response:
                raw = response.read(4_194_305)
                if len(raw)>4_194_304:
                    raise Blocked('response_size')
                return json.loads(raw) if raw else None
        except urllib.error.HTTPError as e:
            raise Blocked('github_http_' + str(e.code)) from None
        except OSError:
            raise Blocked('github_network') from None

    def issue(self, n):
        return self.api(f'{ROOT}/issues/{int(n)}')

    def ready(self):
        return self.api(ROOT + '/issues?labels=studio%3Aready&state=open&sort=created&direction=asc&per_page=100')

    def post(self, n, body):
        return self.api(f'{ROOT}/issues/{int(n)}/comments', {'body':body})['html_url']

    def status(self, n, state):
        # Only change our own workflow labels. Add first so a crash cannot lose a task.
        url = f'{ROOT}/issues/{int(n)}/labels'
        target = 'studio:' + state
        labels = self.api(url, {'labels':[target]})
        for label in labels:
            name = label['name']
            if name in ('studio:ready','studio:running') and name != target:
                self.api(url + '/' + name.replace(':','%3A'), method='DELETE')

if __name__ == '__main__':
    try:
        h = Hub()
        repo = h.api(ROOT)
        print(repo['full_name'], repo['permissions'], h.issue(PARENT)['id']==PARENT_ID)
        print('labels', [x['name'] for x in h.api(ROOT + '/labels') if x['name'].startswith('studio:')])
        print('queue', [x['number'] for x in h.ready()])
    except Blocked as e:
        print('BLOCKED', e)
        raise SystemExit(1)
