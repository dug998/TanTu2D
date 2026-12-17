"""Replay verification only. Uses GitHub GETs. Never runs Unity or a model."""
import json
import sys
import runner as r
from hub import ROOT, OWNER
import worker as w

def verify():
    s=r.load()
    h=r.authorize(s)
    checks={}
    jobs=[j for j in s['jobs'].values() if j['batch']==s['batch']]
    assert len(jobs)==2 and s['calls']==2
    assert [j['kind'] for j in jobs]==['scene-check','handoff-check']
    assert jobs[1]['previous']==jobs[0]['n']
    trial=dict(batch=s['batch'])
    assert r.previous(s,h,trial)==jobs[1]['proof']
    ledger=[json.loads(x) for x in (r.BASE/'events.jsonl').read_text().splitlines()]
    for j in jobs:
        assert j['phase']=='review'
        issue=h.issue(j['n'])
        assert issue['id']==j['id'] and issue['user']['id']==OWNER
        assert any(x['name']=='studio:review' for x in issue['labels'])
        row=[x for x in ledger if x.get('issue')==j['n']]
        assert sum(x['event']=='accepted' for x in row)==1
        assert sum(x.get('stage')=='codex_inflight' and x['event']=='checkpoint' for x in row)==1
        comments=h.api(f"{ROOT}/issues/{j['n']}/comments?per_page=100")
        matches=[x for x in comments if x['user']['id']==OWNER and f"<!-- bridge-v2:{j['id']}:report -->" in x['body']]
        assert len(matches)==1 and matches[0]['html_url']==j['notes']['report']
        disk=(r.BASE/'jobs'/str(j['id'])/'STUDIO_HANDOFF.md').read_text(encoding='utf-8')
        assert matches[0]['body'].replace('\r\n','\n').split('\n\n<!--')[0]==disk==r.report(j)
        assert w.digest(disk.encode())==j['report_hash']
        assert w.git('rev-parse','refs/heads/codex/studio-'+str(j['id']))==j['sha']
        checks[j['n']]=dict(report=matches[0]['html_url'],answer=j['result']['answer'],
            heartbeat=j['beats'],sha256_lf=j['report_hash'],codex_calls=1)
    first=jobs[0]['n']
    initial=next(x['pid'] for x in ledger if x.get('issue')==first and x['event'] in ('yield_after_codex','fault_after_checkpoint'))
    resumed=next(x['pid'] for x in ledger if x.get('issue')==first and x['event']=='resume')
    assert initial!=resumed and s['until']==0
    assert any(x['event']=='batch_limit' and x['calls']==2 for x in ledger)
    result={'checked_utc':r.now(),'batch':s['batch'],'proof_sha256':jobs[0]['proof'],
            'original_pid':initial,'resumed_pid':resumed,'reported_tokens':s['tokens'],
            'issues':checks,'criteria':trial['checks']}
    r.write(r.BASE/'verification.json',json.dumps(result,indent=2))
    print('VERIFIED',result)

if __name__=='__main__':
    if not __debug__:
        sys.exit('Assertions must be enabled')
    verify()
