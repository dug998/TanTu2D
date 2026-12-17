"""Windows job owned only by the runner. The child waits for input until assigned."""
import ctypes as c
from ctypes import wintypes as wt
from contextlib import contextmanager
import subprocess
import sys

class Basic(c.Structure):
    _fields_=[('process_time',c.c_int64),('job_time',c.c_int64),('flags',wt.DWORD),
              ('min_ws',c.c_size_t),('max_ws',c.c_size_t),('active',wt.DWORD),
              ('affinity',c.c_size_t),('priority',wt.DWORD),('scheduling',wt.DWORD)]

class Extended(c.Structure):
    _fields_=[('basic',Basic),('io',c.c_uint64*6),('process_memory',c.c_size_t),
              ('job_memory',c.c_size_t),('peak_process',c.c_size_t),('peak_job',c.c_size_t)]

kernel=c.WinDLL('kernel32',use_last_error=True)
create=kernel.CreateJobObjectW
create.argtypes=[c.c_void_p,wt.LPCWSTR]
create.restype=wt.HANDLE
configure=kernel.SetInformationJobObject
configure.argtypes=[wt.HANDLE,c.c_int,c.c_void_p,wt.DWORD]
assign=kernel.AssignProcessToJobObject
assign.argtypes=[wt.HANDLE,wt.HANDLE]
close=kernel.CloseHandle
close.argtypes=[wt.HANDLE]

# No shell. The approved argv comes only from the local caller. The launcher's
# stdout is bounded even if the underlying tool produces excessive diagnostics.
LAUNCHER="""
import sys,subprocess
payload=sys.stdin.buffer.read()
if not payload.startswith(b'!'):
    sys.exit(71)
p=subprocess.Popen(sys.argv[1:],stdin=subprocess.PIPE,stdout=subprocess.PIPE,
                   stderr=subprocess.DEVNULL,creationflags=subprocess.CREATE_NO_WINDOW)
if len(payload)>1:
    p.stdin.write(payload[1:])
p.stdin.close()
size=0
for chunk in iter(lambda:p.stdout.read1(65536),b''):
    size+=len(chunk)
    if size>2000000:
        sys.exit(74)
    sys.stdout.buffer.write(chunk)
    sys.stdout.buffer.flush()
sys.exit(p.wait())
"""

@contextmanager
def bounded(command,cwd,env):
    job=create(None,None)
    if not job:
        raise c.WinError(c.get_last_error())
    proc=None
    try:
        limits=Extended()
        limits.basic.flags=0x2000 | 0x200 | 0x8  # kill on close, job memory, active process count
        limits.job_memory=6*1024**3
        limits.basic.active=48
        if not configure(job,9,c.byref(limits),c.sizeof(limits)):
            raise c.WinError(c.get_last_error())
        proc=subprocess.Popen([sys.executable,'-I','-S','-c',LAUNCHER,*command],
            cwd=cwd,env=env,stdin=subprocess.PIPE,stdout=subprocess.PIPE,
            stderr=subprocess.DEVNULL,creationflags=subprocess.CREATE_NO_WINDOW)
        if not assign(job,int(proc._handle)):
            raise c.WinError(c.get_last_error())
        yield proc
    finally:
        close(job)
        if proc is not None:
            if proc.poll() is None:
                proc.kill()
            proc.wait(timeout=8)
            for pipe in (proc.stdin,proc.stdout):
                pipe.close()
