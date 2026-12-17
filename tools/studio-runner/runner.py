"""Finite Studio Bridge batch. Windows, Python 3.12, stdlib only."""
import argparse
import json
import logging
import logging.handlers
import msvcrt
import os
import sys
import time
from datetime import datetime, timezone
from hub import Blocked, Hub, OWNER, ROOT, PARENT, PARENT_ID
import worker as w

BASE = w.BASE
STATE = BASE/'checkpoint.json'
PAUSE = BASE/'PAUSE'
STOP = BASE/'STOP'
MAX_JOBS = 2
POLL = 60
LEASE = 240
MAX_TOKENS = 48000
LOG = logging.getLogger('studio')

def now():
    return datetime.now(timezone.utc).isoformat(timespec='seconds')

def event(action, **data):
    LOG.info(json.dumps(dict(utc=now(), pid=os.getpid(), event=action, **data)))
    print(action, data, flush=True)

def write(path, data):
    tmp = path.with_suffix(path.suffix+f'.{os.getpid()}.new')
    with tmp.open('w',encoding='utf-8',newline='\n') as f:
        f.write(data)
        f.flush()
        os.fsync(f.fileno())
    os.replace(tmp,path)

def save(s):
    write(STATE,json.dumps(s,indent=2))

def load():
    return json.loads(STATE.read_text()) if STATE.exists() else {'jobs':{},'until':0,'calls':0,'tokens':0}

def locked():
    f = (BASE/'runner.lock').open('a+b')
    f.seek(0)
    try:
        msvcrt.locking(f.fileno(),msvcrt.LK_NBLCK,1)
    except OSError:
        f.close()
        raise Blocked('already_running')
    return f

def authorize(s):
    return Hub(allow_gcm=s.get('smoke_gcm') is True)

def remote_guard(h):
    parent=h.issue(PARENT)
    if (parent.get('id')!=PARENT_ID or parent['state']!='open' or
        any(v['name'] in ('studio:blocked','studio:paused') for v in parent['labels'])):
        raise Hold()


def body(issue):
    return (issue.get('body') or '').replace('\r\n','\n').strip()

def kind_of(issue):
    return body(issue)

def valid(issue):
    if issue.get('pull_request') or issue['user']['id'] != OWNER or issue['state'] != 'open':
        return False
    kind = kind_of(issue)
    if kind not in ('scene-check','handoff-check'):
        return False
    labels = {v['name'] for v in issue['labels'] if v['name'].startswith('studio:')}
    return labels == {'studio:ready'} and issue['title'] == '[STUDIO-BRIDGE-02] '+kind

def start(s, issue):
    key = str(issue['id'])
    if not valid(issue) or key in s['jobs'] or sum(x["batch"]==s["batch"] for x in s["jobs"].values()) >= MAX_JOBS:
        return False
    current=[x['kind'] for x in s['jobs'].values() if x["batch"]==s["batch"]]
    if kind_of(issue)!=('handoff-check' if current else 'scene-check'):
        return False
    if issue['number']<=PARENT or issue['id']<=s.get('floor',0):
        return False
    j = dict(id=issue['id'], n=issue['number'], kind=kind_of(issue),
             phase='claim', sha=w.git('rev-parse','HEAD'), notes={}, beats=0, batch=s['batch'])
    s['jobs'][key] = j
    save(s)
    event('accepted', issue=j['n'], id=j['id'], sha=j['sha'])
    return True

def step(s,j,phase):
    j.update(phase=phase, lease=time.time()+LEASE)
    save(s)
    event('checkpoint', issue=j['n'], stage=phase)

def note(s,h,j,key,message):
    if key in j['notes']:
        return
    marker = f"<!-- bridge-v2:{j['id']}:{key} -->"
    if j.get('sending') == key:
        comments = h.api(f"{ROOT}/issues/{j['n']}/comments?per_page=100")
        for c in comments:
            if c['user']['id'] == OWNER and c['body'].replace('\r\n','\n').strip()==message+'\n\n'+marker:
                j['notes'][key]=c['html_url']
                j.pop('sending')
                save(s)
                return
        if len(comments)>=100:
            raise Blocked('ambiguous_comment')
    j['sending']=key
    save(s)
    url=h.post(j['n'],message+'\n\n'+marker)
    j['notes'][key]=url
    j.pop('sending')
    save(s)
    event('posted',issue=j['n'],key=key,url=url)

class Hold(BaseException):
    pass

def guard(s):
    if STOP.exists() or PAUSE.exists() or time.time() >= s['until']:
        raise Hold()

def heartbeat(s,h,j,force=False):
    t=time.time()
    if force or t-j.get('last',0)>=60:
        j['lease']=t+LEASE
        number=j['beats']+1
        note(s,h,j,'beat'+str(number),f"**STUDIO RUNNER · HEARTBEAT {number}** · {now()} · "
             f"#{j['n']} · {j['phase']} · lease {LEASE}s · batch {j['batch']}")
        j.update(beats=number,last=t)
        save(s)
        event('heartbeat',issue=j['n'],stage=j['phase'],lease=j['lease'])

def previous(s,h,j):
    for x in s['jobs'].values():
        if x['kind']=='scene-check' and x['phase']=='review' and x['batch']==j['batch']:
            path=BASE/'jobs'/str(x['id'])
            checks=j['checks']={'Recompute Unity SHA-256':'BLOCKED',
                'Expected SHA-256':'BLOCKED','Report vs checkpoint':'BLOCKED',
                'One Codex execution for prior issue':'BLOCKED'}
            proof=w.digest((path/'probe/probe.txt').read_bytes())
            checks['Recompute Unity SHA-256']='PASS'
            if proof!=x['proof'] or proof!=w.digest(w.EXPECTED.encode()):
                checks['Expected SHA-256']='FAIL'
                raise Blocked('proof_mismatch')
            checks['Expected SHA-256']='PASS'
            number=int(x['notes']['report'].split('issuecomment-')[1])
            comment=h.api(f'{ROOT}/issues/comments/{number}')
            disk=(path/'STUDIO_HANDOFF.md').read_bytes().replace(b'\r\n',b'\n')
            remote=comment['body'].replace('\r\n','\n').strip()
            marker=f"<!-- bridge-v2:{x['id']}:report -->"
            if (comment['user']['id']!=OWNER or comment['html_url']!=x['notes']['report']
                or w.digest(disk)!=x['report_hash'] or disk.decode()!=report(x)
                or remote!=report(x)+'\n\n'+marker or x['result']['answer']!=w.question(x['kind'])[1]):
                checks['Report vs checkpoint']='FAIL'
                raise Blocked('handoff_mismatch')
            checks['Report vs checkpoint']='PASS'
            if (x.get('codex_count')!=1 or x.get('returned') is not True or
                x['result']['answer']!=w.question(x['kind'])[1]):
                checks['One Codex execution for prior issue']='FAIL'
                raise Blocked('execution_count_mismatch')
            checks['One Codex execution for prior issue']='PASS'
            j['previous']=x['n']
            return proof
    raise Blocked('prior_handoff_unverified')

def report(j):
    result=j.get('result',{})
    title='BLOCKED' if 'error' in j else 'REVIEW'
    lines=[f"**STUDIO-BRIDGE-02 · {title}** · #{j['n']} · {j['kind']}",
        f"- Baseline commit `{j['sha']}` · branch `codex/studio-{j['id']}` (local only)",
        f"- Checkpoint `jobs/{j['id']}/STUDIO_HANDOFF.md` · batch {j['batch']}",
        f"- Unity {w.EXPECTED if 'proof' in j else 'NOT VERIFIED'} · "+(
        f"revalidated evidence from #{j['previous']}" if 'previous' in j else 'isolated editor probe'),
        f"- Proof SHA-256 `{j.get('proof','n/a')}`",
        f"- Codex CLI `{result.get('answer','NOT VERIFIED')}` · input {result.get('input','?')} · output {result.get('output','?')}",
        f"- Claude {j.get('claude','NOT RUN')} · Gemini {j.get('gemini','NOT RUN')}",
        "- Gameplay image N/A (headless smoke only, no game changes).",
        "- Error "+j.get('error','none'),
        "- Next step "+('inspect failure before any new dispatch' if 'error' in j else 'Studio review. Founder approval pending.')]
    lines.extend(f'- {key} · {result}' for key,result in j.get('checks',{}).items())
    return '\n'.join(lines)

def finish(s,h,j,folder):
    state='blocked' if 'error' in j else 'review'
    msg=report(j)
    write(folder/'STUDIO_HANDOFF.md',msg)
    j['report_hash']=w.digest(msg.encode())
    save(s)
    note(s,h,j,'report',msg)
    h.status(j['n'],state)
    step(s,j,state)

def process(s,h,j,yield_once=False):
    folder=BASE/'jobs'/str(j['id'])
    folder.mkdir(exist_ok=True)
    if j['phase'] in ('review','blocked'):
        return
    current=h.issue(j['n'])
    if current.get('pull_request') or current['id']!=j['id'] or current['user']['id']!=OWNER or current['state']!='open':
        raise Hold()
    labels={x['name'] for x in current['labels']}
    if j['phase']=='publish':
        if 'studio:done' in labels:
            raise Hold()
        finish(s,h,j,folder)
        return
    if not labels.intersection({'studio:ready','studio:running'}) or labels.intersection({'studio:blocked','studio:done','studio:review'}):
        raise Hold()
    if body(current)!=j['kind'] or current['title']!='[STUDIO-BRIDGE-02] '+j['kind']:
        raise Hold()
    def tick():
        # PAUSE drains the active call. STOP aborts it and prevents another claim.
        if STOP.exists() or time.time()>=s['until']:
            raise Blocked('stop_or_deadline')
        try:
            heartbeat(s,h,j)
        except Blocked as exc:
            if str(exc)!='github_network':
                raise
            j['last']=time.time()
            save(s)
            event('heartbeat_deferred',issue=j['n'])
    try:
        if j['phase']=='claim':
            w.branch(j)
            h.status(j['n'],'running')
            step(s,j,'probe')
        else:
            event('resume',issue=j['n'],stage=j['phase'],expired=time.time()>j.get('lease',0))
        heartbeat(s,h,j,True)
        if j['phase']=='verify_inflight':
            step(s,j,'probe')  # Read-only hash verification is repeatable.
        if j['phase'].endswith('_inflight'):
            raise Blocked('interrupted_'+j['phase'])
        if j['phase']=='probe':
            guard(s)
            step(s,j,'unity_inflight' if j['kind']=='scene-check' else 'verify_inflight')
            j['proof']=w.unity(folder,tick) if j['kind']=='scene-check' else previous(s,h,j)
            step(s,j,'codex')
        if j['phase']=='codex':
            guard(s)
            remote_guard(h)
            guard(s)
            if s['calls']>=MAX_JOBS or s['tokens']>=MAX_TOKENS:
                raise Blocked('budget_exhausted')
            if j.get('codex_count',0)!=0:
                raise Blocked('repeat_denied')
            s['calls']+=1
            j['codex_count']=1
            step(s,j,'codex_inflight')
            j['result']=w.codex(folder,tick,j['kind'])
            j['returned']=True
            s['tokens']+=j['result']['input']+j['result']['output']
            step(s,j,'reviewers')
            if yield_once=='crash' and j['kind']=='scene-check':
                event('fault_after_checkpoint',issue=j['n'])
                os._exit(75)  # explicit lab mode only, never triggered by issue payloads
            if yield_once is True:
                event('yield_after_codex',issue=j['n'])
                raise Hold()
        if j['phase']=='reviewers':
            guard(s)
            if j['result']['answer']!=w.question(j['kind'])[1] or j.get('proof')!=w.digest(w.EXPECTED.encode()):
                raise Blocked('checkpoint_mismatch')
            step(s,j,'review_packet')
        if j['phase']=='review_packet':
            guard(s)
            j['claude']=w.claude(folder,tick,j)
            step(s,j,'second_review')
        if j['phase']=='second_review':
            guard(s)
            write(folder/'review.txt',w.review_packet(j))
            j['gemini']=w.gemini(folder,tick,j)
            if 'FAIL' in (j['claude'],j['gemini']):
                raise Blocked('review_disagrees')
            step(s,j,'publish')
    except Exception as e:
        j['error']=str(e) if isinstance(e,Blocked) else type(e).__name__
        step(s,j,'publish')
    finish(s,h,j,folder)

def run(s,mode):
    guard(s)
    if w.git('rev-parse','HEAD')!=s.get('sha'):
        raise Blocked('head_changed')
    hub=authorize(s)
    cycles=31 if mode in ('watch','crash-test') else 1
    for _ in range(cycles):
        guard(s)
        remote_guard(hub)
        active=[j for j in s['jobs'].values() if j['phase'] not in ('blocked','review')]
        if not active:
            if any(j['batch']==s['batch'] and j['phase']=='blocked' for j in s['jobs'].values()):
                raise Hold()
            if s['calls']>=MAX_JOBS or s['tokens']>=MAX_TOKENS:
                event('batch_limit', calls=s['calls'])
                return
            for issue in hub.ready():
                if start(s,issue):
                    active=[s['jobs'][str(issue['id'])]]
                    break
        if active:
            j=active[0]
            process(s,hub,j,'crash' if mode=='crash-test' else mode=='yield')
            if j['phase']=='blocked':
                return 2
            if s['calls']>=MAX_JOBS:
                event('batch_limit',calls=s['calls'])
                return
        else:
            event('idle')
        if mode in ('watch','crash-test'):
            for _ in range(POLL):
                guard(s)
                time.sleep(1)

def main(mode):
    BASE.mkdir(parents=True,exist_ok=True)
    for name in ('jobs','tmp'):
        (BASE/name).mkdir(exist_ok=True)

    if mode in ('pause','stop'):
        write(PAUSE if mode=='pause' else STOP,now())
        event(mode)
        return
    if mode=='status':
        print(json.dumps(dict(load(),paused=PAUSE.exists(),stopped=STOP.exists()),indent=2))
        return
    try:
        with locked():
            LOG.setLevel(logging.INFO)
            LOG.addHandler(logging.handlers.RotatingFileHandler(BASE/'events.jsonl',maxBytes=262144,backupCount=4,encoding='utf-8'))
            s=load()
            if mode=='resume':
                PAUSE.unlink(missing_ok=True)
                event('unpaused',stopped=STOP.exists())
                return
            if mode=='clear-stop':
                STOP.unlink(missing_ok=True)
                event('stop_cleared')
                return
            if mode=='retire':
                if any(x['phase'] not in ('blocked','review') for x in s['jobs'].values()):
                    raise Blocked('unfinished_checkpoint')
                s['until']=0
                save(s)
                event('retired',calls=s['calls'],tokens=s['tokens'])
                return
            if mode in ('arm','arm-smoke'):
                if s['until']>time.time() or any(x['phase'] not in ('blocked','review') for x in s['jobs'].values()):
                    raise Blocked('batch_not_finished')
                w.resources()
                floor=max([PARENT_ID]+[x['id'] for x in s['jobs'].values()])
                s.update(until=time.time()+1800,batch=int(time.time()),calls=0,tokens=0,
                         floor=floor, smoke_gcm=(mode=='arm-smoke'), sha=w.git('rev-parse','HEAD'))
                save(s)
                event('armed',until=s['until'])
                return
            if mode=='extend':
                if s['until']>time.time() or not any(x['phase'] not in ('blocked','review') for x in s['jobs'].values()):
                    raise Blocked('no_expired_checkpoint')
                if s.get('extended')==s['batch']:
                    raise Blocked('extension_exhausted')
                s['extended']=s['batch']
                s['until']=time.time()+1800
                save(s)
                event('extended_same_budget')
                return
            event('started',mode=mode)
            for attempt in range(2):
                try:
                    return run(s,mode)
                except Blocked as exc:
                    if str(exc)!='github_network' or attempt:
                        raise
                    event('transport_retry')
                    time.sleep(10)
                    s=load()
    except Hold:
        event('safe_stop')
    except Exception as exc:
        error=str(exc) if isinstance(exc,Blocked) else type(exc).__name__
        event('BLOCKED', reason=error)
        if error!='already_running' and mode in ('watch','once','yield','crash-test') and 's' in locals():
            try:
                h=authorize(s)
                alert=s.setdefault('alerts',{}).setdefault(str(s['batch']),dict(id='parent-'+str(s['batch']),n=PARENT,notes={}))
                note(s,h,alert,
                     'blocked','**BLOCKED** · Studio Runner · '+error)
            except Exception:
                event('alert_not_delivered')
        return 2

if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('mode',choices=['clear-stop','arm','arm-smoke','crash-test','retire','extend','once','watch','yield','pause','resume','stop','status'])
    sys.exit(main(parser.parse_args().mode))
