"""One bounded, non-destructive post-boot verification. Never initiates reboot."""
import json
import subprocess
import sys
import time
from pathlib import Path
import os
import runner as r
from hub import PARENT, Blocked
import worker as w

TICKET = r.BASE/'boot.json'

def boot_id():
    system=Path(os.environ['SystemRoot'])/'System32/WindowsPowerShell/v1.0/powershell.exe'
    proc=subprocess.run([system,'-NoProfile','-NonInteractive','-Command',
        '(Get-CimInstance Win32_OperatingSystem).LastBootUpTime.ToUniversalTime().Ticks'],
        creationflags=subprocess.CREATE_NO_WINDOW,timeout=20,capture_output=True,check=True)
    return int(proc.stdout.strip())

def fingerprint(s):
    return w.digest(json.dumps(s,sort_keys=True).encode())

def eligible(ticket,boot,s):
    return (ticket['stage']=='waiting' and time.time()<ticket['expiry']
            and boot>ticket['boot'] and s['until']==0 and s['calls']==2
            and fingerprint(s)==ticket['fingerprint'])

def execute(mode):
    with r.locked():
        state=r.load()
        if r.PAUSE.exists() or r.STOP.exists():
            return 'stopped'
        if mode=='arm':
            if state['until']!=0 or state['calls']!=2 or state['sha']!=w.git('rev-parse','HEAD'):
                raise Blocked('batch_not_retired')
            jobs=[j for j in state['jobs'].values() if j['batch']==state['batch']]
            if len(jobs)!=2 or not all(j['phase']=='review' for j in jobs):
                raise Blocked('incomplete_reviews')
            if TICKET.exists() and json.loads(TICKET.read_text())['expiry']>time.time():
                raise Blocked('boot_ticket_exists')
            ticket=dict(stage='waiting',expiry=time.time()+86400,boot=boot_id(),fingerprint=fingerprint(state))
            r.write(TICKET,json.dumps(ticket))
            return 'armed'
        if mode!='check':
            raise Blocked('mode')
        ticket=json.loads(TICKET.read_text())
        if not eligible(ticket,boot_id(),state):
            return 'no_new_boot_or_not_eligible'
        # Keep the main batch retired. Only verify, never call a model or create a task.
        if w.git('rev-parse','HEAD')!=state['sha']:
            raise Blocked('head_changed')
        hub=r.authorize(state)
        r.remote_guard(hub)
        if r.PAUSE.exists() or r.STOP.exists():
            return 'stopped'
        try:
            jobs=[j for j in state['jobs'].values() if j['batch']==state['batch']]
            r.previous(state,hub,dict(batch=state['batch']))
            for j in jobs:
                data=(r.BASE/'jobs'/str(j['id'])/'STUDIO_HANDOFF.md').read_text(encoding='utf-8')
                if w.digest(data.encode())!=j['report_hash'] or data!=r.report(j):
                    raise Blocked('report_mismatch')
                issue=hub.issue(j['n'])
                issue['labels']=[{'name':'studio:ready'}]
                if not r.valid(issue) or str(issue['id']) not in state['jobs']:
                    raise Blocked('unexpected_issue')
            result='PASS · Windows boot changed, restored retired state, both reports verified, 2 calls retained, no replay.'
        except Exception:
            result='BLOCKED · post-boot verification failed. Check local boot ticket and reports.'
        if r.PAUSE.exists() or r.STOP.exists():
            return 'stopped'
        # At most one submission even if acknowledgement is lost.
        ticket.update(stage='posting',result=result,utc=r.now())
        r.write(TICKET,json.dumps(ticket))
        ticket['url']=hub.post(PARENT,'**STUDIO-BRIDGE-02 · REBOOT CHECK** · '+result+' '+r.now())
        ticket['stage']='reported'
        r.write(TICKET,json.dumps(ticket))
        return result

if __name__=='__main__':
    try:
        print(execute(sys.argv[1]))
    except Exception as e:
        print('BLOCKED',type(e).__name__)
        sys.exit(2)
    except r.Hold:
        print('paused')
