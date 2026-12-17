import time
import unittest
from unittest.mock import patch

import audit
import boot_probe as boot
import hub
import runner as r
import worker as w

class Security(unittest.TestCase):
    def test_api(self):
        good=hub.ROOT+'/issues/9/comments'
        self.assertTrue(hub.permitted('POST',good,{'body':'**STUDIO RUNNER · HEARTBEAT'}))
        for route in ['/repos/other/repo/issues/9/comments',good+'/../comments',hub.ROOT+'/pulls/1/merge']:
            self.assertFalse(hub.permitted('POST',route,{'body':'**STUDIO RUNNER'}))
        for body in ['untrusted', '**STUDIO RUNNER '+('gh'+'p_')+'example',
                     '**STUDIO RUNNER '+'abc@'+'example.org', '**STUDIO RUNNER '+'x'*3000]:
            self.assertFalse(hub.permitted('POST',good,{'body':body}))
        self.assertFalse(hub.permitted('DELETE',hub.ROOT+'/issues/9/labels/studio%3Adone',None))
        self.assertFalse(hub.permitted('POST',hub.ROOT+'/issues/9/labels',{'labels':['studio:done']}))
        self.assertFalse(hub.permitted('GET',hub.ROOT+'/contents/secret',None))

    def test_no_implicit_credentials(self):
        with patch.dict(hub.os.environ,{},clear=True),self.assertRaisesRegex(hub.Blocked,'scoped_auth_missing'):
            hub.credential()

    def test_protected_process(self):
        with self.assertRaisesRegex(hub.Blocked,'command_denied'):
            w.run(['something_else.exe'],w.BASE,lambda:None,'codex')

    def test_reserve(self):
        with patch.object(w.shutil,'disk_usage') as stats,self.assertRaisesRegex(hub.Blocked,'disk_reserve'):
            stats.return_value.free=0
            w.resources()

    def test_armed_parent(self):
        class Fake:
            def issue(self,n):
                return dict(id=hub.PARENT_ID,state='open',labels=[{'name':'studio:blocked'}])
        with self.assertRaises(r.Hold):
            r.remote_guard(Fake())

    def test_reboot_ticket(self):
        s=dict(until=0,calls=2)
        t=dict(expiry=time.time()+30,stage='waiting',boot=100,fingerprint=boot.fingerprint(s))
        self.assertFalse(boot.eligible(t,100,s))
        self.assertTrue(boot.eligible(t,101,s))
        self.assertFalse(boot.eligible(t,101,dict(s,calls=1)))
        self.assertFalse(boot.eligible(dict(t,stage='posting'),102,s))
        self.assertFalse(boot.eligible(dict(t,expiry=1),102,s))

    def test_audit_canaries(self):
        for x in ['gh'+'p_'+'x'*32,'api_'+'key='+'"01234567890"','https:' + '//' + 'a:pass' + '@site']:
            self.assertTrue(list(audit.findings(x)))

    def test_close_terminates_process_tree(self):
        import os,sys,ctypes,subprocess
        from winjob import bounded
        # The helper below runs only a local sleeper. Hold a process handle across cleanup.
        monitor=ctypes.WinDLL('kernel32')
        monitor.OpenProcess.restype=ctypes.c_void_p
        code="import time,os;print(os.getpid(),flush=True);time.sleep(20)"
        with bounded([sys.executable,'-I','-c',code],w.BASE,os.environ.copy()) as p:
            p.stdin.write(b'!')
            p.stdin.close()
            pid=int(p.stdout.readline().strip())
            handle=ctypes.c_void_p(monitor.OpenProcess(0x00100000,False,pid))
            self.assertTrue(handle)
            self.assertEqual(monitor.WaitForSingleObject(handle,0),258)
        try:
            self.assertEqual(monitor.WaitForSingleObject(handle,3500),0)
        finally:
            monitor.CloseHandle(handle)

    def test_before_tool_budget(self):
        with patch.object(w.shutil,'disk_usage') as stats:
            stats.return_value.free=2**34
            w.resources()

    def test_supervisor_single_restart(self):
        import tempfile,supervisor
        from pathlib import Path
        with tempfile.TemporaryDirectory(dir=w.BASE/'tmp') as tmp:
            root=Path(tmp)
            with patch.multiple(r,BASE=root,STATE=root/'checkpoint.json',STOP=root/'stop',PAUSE=root/'pause'):
                r.save(dict(batch=123,until=time.time()+600,calls=1))
                launches=[]
                def crash(mode):
                    launches.append(mode)
                    return 75
                self.assertEqual(supervisor.supervise('crash-test',crash,lambda _:None),75)
                self.assertEqual(launches,['crash-test','watch'])
                self.assertEqual(r.load()['calls'],1)
                self.assertEqual(r.load()['restart_used'],123)
                supervisor.supervise('watch',crash,lambda _:None)
                self.assertEqual(len(launches),3)
                r.STOP.touch()
                supervisor.supervise('watch',crash,lambda _:None)
                self.assertEqual(len(launches),3)

    def test_supervisor_respects_blocked(self):
        import supervisor
        with patch.object(r,'guard'),patch.object(r,'load'),patch.object(r,'locked') as lock:
            self.assertEqual(supervisor.supervise('watch',lambda _:2),2)
            lock.assert_not_called()
