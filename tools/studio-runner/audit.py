"""Scan only the proposed PR tree. Outputs file and rule, never the matching text."""
from pathlib import Path
import re
import subprocess
import sys
from hub import GIT

ROOT=Path(__file__).resolve().parents[2]
RULES={
    'provider-token':r'(?i)\b(?:github_pat_|gh[pousr]_|sk-|AIza|AKIA|xox[baprs]-)[\w-]{12,}',
    'private-key':r'-----BEGIN (?:OPENSSH |RSA |EC )?PRIVATE KEY-----',
    'literal-secret':r'''(?i)\b(?:password|client_secret|api[_-]?key|access_token|token)\s*[:=]\s*['"][^\s'"]{8,}['"]''',
    'embedded-login':r'(?i)https?://[^/\s:]+:[^/\s]+@',
    'host-path':r'(?i)[a-z]:[\\/]users[\\/][^/\\\s]+',
    'personal-address':r'[\w.-]+@[\w.-]+\.[a-z]{2,}',
    'long-opaque':r'(?<![\w/-])[A-Za-z0-9+/=_-]{48,}(?![\w/-])',
}

def findings(text):
    for rule,pattern in RULES.items():
        for found in re.finditer(pattern,text):
            if rule=='long-opaque' and re.fullmatch('[0-9a-f]{64}',found.group()):
                continue
            yield rule

def git(*args):
    return subprocess.check_output([GIT,'-C',ROOT,*args])

def main():
    paths=git('diff','--name-only','-z','origin/main','--cached').decode().strip('\0').split('\0')
    if not paths or not paths[0]:
        raise ValueError('empty change')
    failed=False
    for path in paths:
        if not re.fullmatch(r'(?:docs|tools)/studio-runner/[\w.-]+|docs/(?:CHANGELOG|NHAT_KY|TIEN_DO)\.md',path):
            raise ValueError('out-of-scope file')
        if path.count('/')==2:
            raw=git('show',':'+path).decode()
        else:
            raw='\n'.join(x for x in git('diff','--cached','origin/main','--',path).decode().splitlines() if x.startswith('+'))
        if len(raw)>100000 or '\0' in raw or Path(ROOT/path).is_symlink():
            raise ValueError('binary or oversized')
        for rule in set(findings(raw)):
            print(path,rule)
            failed=True
    print('staged audit',len(paths),'files','FAIL' if failed else 'PASS')
    return int(failed)

if __name__=='__main__':
    sys.exit(main())
