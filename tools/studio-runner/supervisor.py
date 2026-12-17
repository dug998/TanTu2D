"""Supervise one finite runner. Never replay an uncertain model invocation."""
import json
import os
import subprocess
import sys
import time
import runner as r
import worker as w

def supervise(mode, invoke, delay=time.sleep):
    if mode not in ('watch','crash-test'):
        raise ValueError('unknown mode')
    for attempt in range(2):
        try:
            r.guard(r.load())
        except r.Hold:
            return 0
        status=invoke(mode if attempt==0 else 'watch')
        if status in (0,2) or attempt:
            return status
        with r.locked():
            s=r.load()
            if (s.get('restart_used')==s['batch'] or r.PAUSE.exists()
                or r.STOP.exists() or s['until']<=time.time()+5):
                return status
            # Reserve restart before launching. A crash here cannot refund a restart.
            s['restart_used']=s['batch']
            r.save(s)
            line=dict(utc=r.now(),supervisor=os.getpid(),batch=s['batch'],
                      exit_code=status,action='retry_once')
            r.write(r.BASE/'restart.json',json.dumps(line))
        delay(5)

def invoke(mode):
    # Same user, same job policy. Runner owns lock and rejects changed HEAD.
    return subprocess.call([sys.executable,'-E','-s','-X','utf8',
                            str(w.HERE/'runner.py'),mode],cwd=r.BASE,
                           stdin=subprocess.DEVNULL,creationflags=subprocess.CREATE_NO_WINDOW)

if __name__=='__main__':
    sys.exit(supervise(sys.argv[1],invoke))
