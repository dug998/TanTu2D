"""Windows fixture owner. Only the pinned DDL is consumed by schema.py."""
import ctypes as ct, ctypes.wintypes as wt, os, sys, time, json, secrets, socket
import re, shutil, subprocess as sp, hashlib, threading, queue, stat, uuid
from pathlib import Path
from contextlib import contextmanager
W=Path('D:/Ca_Nhan/PRD00B_work')
P=Path(__file__).resolve().parent
sys.path.insert(0,str(P))
import schema
E=W/'PRD-00B_EVIDENCE/00B2-1681'
F=W/'fixtures'
BASE=Path('D:/mysql8')
SERVER=BASE/'bin/mysqld.exe'
CLIENT=BASE/'bin/mysql.exe'
NET=Path(os.environ['SystemRoot'])/'System32/netstat.exe'
LOCAL='127.0.0.1'
from typing import NamedTuple
import struct
sid=None
output=None
class Target(NamedTuple):
    nonce:str
    port:int
    @property
    def db(self): return 'tantu_test_'+self.nonce
    @property
    def root(self): return F/self.nonce
    @property
    def channel(self): return 'TT'+self.nonce
def explicit_context(user_sid):
    global sid
    require(sys.flags.isolated and re.fullmatch('S-1-5-[0-9-]+',user_sid) and Path.cwd()==P,'context')
    sid=user_sid
K,A=ct.WinDLL('kernel32',use_last_error=True),ct.WinDLL('advapi32',use_last_error=True)
V=ct.c_void_p
class SA(ct.Structure):
    _fields_=[('n',wt.DWORD),('d',V),('inherit',wt.BOOL)]
class Halt(Exception): pass
def require(ok,reason):
    if not ok: raise Halt(reason)
def event(label,**data):
    line=json.dumps(dict(t=time.strftime('%H:%M:%S'),step=label,**data),ensure_ascii=False)
    if output is None: return
    with output.open('a',encoding='utf8') as f: f.write(line+'\n')
def safe(p):
    require(p.is_absolute() and p.resolve()==p,'path')
    for node in [*p.parents,p]:
        require(not (node.lstat().st_file_attributes & stat.FILE_ATTRIBUTE_REPARSE_POINT),'reparse')
    return p
def bind(api,result,*args):
    api.argtypes=args
    api.restype=result
DWORD=wt.DWORD
B=wt.BOOL
S=wt.LPCWSTR
H=wt.HANDLE
R=ct.POINTER(V)
bind(A.GetNamedSecurityInfoW,DWORD,S,ct.c_int,DWORD,R,R,R,R,R)
bind(A.ConvertSecurityDescriptorToStringSecurityDescriptorW,B,V,DWORD,DWORD,ct.POINTER(ct.c_wchar_p),V)
bind(A.ConvertStringSecurityDescriptorToSecurityDescriptorW,B,S,DWORD,R,V)
bind(K.LocalFree,V,V)
bind(K.CreateDirectoryW,B,S,ct.POINTER(SA))
bind(K.CreateFileW,H,S,DWORD,DWORD,ct.POINTER(SA),DWORD,DWORD,H)
bind(K.CloseHandle,B,H)
bind(K.QueryFullProcessImageNameW,B,H,DWORD,wt.LPWSTR,ct.POINTER(DWORD))
bind(K.GetProcessId,DWORD,H)
bind(K.GetProcessTimes,B,H,*([ct.POINTER(ct.c_ulonglong)]*4))
def check_acl(text,protected):
    require(sid is not None and text.startswith('O:'+sid+'D:'),'owner')
    flags=text.split('D:',1)[1].split('(',1)[0]
    require(not protected or 'P' in flags,'unprotected DACL')
    entries=re.findall(r'\(([^)]+)\)',text)
    require(len(entries)==1 and entries[0].startswith('A;') and entries[0].endswith(';;;'+sid)
            and ';FA;' in entries[0] and 'IO' not in entries[0].split(';')[1],'ACL')
def acl(p,protected=True):
    desc=V()
    require(A.GetNamedSecurityInfoW(str(p),1,5,None,None,None,None,ct.byref(desc))==0,'read ACL')
    s=ct.c_wchar_p()
    try:
        require(A.ConvertSecurityDescriptorToStringSecurityDescriptorW(desc,1,5,ct.byref(s),None),'parse ACL')
        check_acl(s.value,protected)
        event('ACL',kind=p.suffix or 'dir',sddl=s.value.replace(sid,'OWNER'))
    finally:
        K.LocalFree(desc)
        if s: K.LocalFree(ct.cast(s,V))
@contextmanager
def attrs(directory):
    desc=V()
    inherit='OICI' if directory else ''
    require(A.ConvertStringSecurityDescriptorToSecurityDescriptorW('O:'+sid+'D:P(A;'+inherit+';FA;;;'+sid+')',1,ct.byref(desc),None),'build ACL')
    try: yield SA(ct.sizeof(SA),desc,False)
    finally: K.LocalFree(desc)
def private_dir(p,created=None):
    safe(p.parent)
    with attrs(True) as sa:
        require(K.CreateDirectoryW(str(p),ct.byref(sa)),'exclusive mkdir')
        if created: created()
    acl(safe(p))
def securefile(path,s):
    acl(safe(path.parent))
    with attrs(False) as sa:
        handle=K.CreateFileW(str(path),0x40000000,0,ct.byref(sa),1,0x80,None)
        require(handle not in (None,ct.c_void_p(-1).value),'exclusive secret')
        try:
            import msvcrt
            fd=msvcrt.open_osfhandle(handle,os.O_WRONLY|os.O_BINARY)
        except BaseException:
            K.CloseHandle(handle)
            raise
        with os.fdopen(fd,'wb') as f: f.write((s+'\n').encode('ascii'))
    acl(safe(path))
def digest(p): return hashlib.sha256(safe(p).read_bytes()).hexdigest()
table=ct.WinDLL('iphlpapi').GetExtendedTcpTable
bind(table,DWORD,V,ct.POINTER(DWORD),B,DWORD,ct.c_int,DWORD)
def listeners():
    result=[]
    for family,width,portoff,pidoff in [(socket.AF_INET,24,8,20),(socket.AF_INET6,56,20,52)]:
        size=DWORD()
        require(table(None,ct.byref(size),False,family,3,0)==122,'listener size')
        for _ in range(4):
            buf=ct.create_string_buffer(size.value)
            rc=table(buf,ct.byref(size),False,family,3,0)
            if rc!=122: break
        require(rc==0,'listener inventory')
        n=struct.unpack_from('<I',buf)[0]
        require(4+n*width<=len(buf),'TCP table length')
        for i in range(n):
            pos=4+width*i
            host=socket.inet_ntop(family,buf[pos+4:pos+8] if width==24 else buf[pos:pos+16])
            port=struct.unpack_from('>H',buf,pos+portoff)[0]
            pid=struct.unpack_from('<I',buf,pos+pidoff)[0]
            result.append((host+':'+str(port),pid))
    return result
def own(pid): return [a for a,b in listeners() if b==pid]
def checkport(port):
    return not any(a.endswith(':'+str(port)) for a,b in listeners())
def child_id(proc):
    h=wt.HANDLE(int(proc._handle))
    buf=ct.create_unicode_buffer(32768)
    size=wt.DWORD(len(buf))
    ft=[ct.c_ulonglong() for _ in range(4)]
    require(K.QueryFullProcessImageNameW(h,0,buf,ct.byref(size)),'child path')
    require(K.GetProcessTimes(h,*[ct.byref(v) for v in ft]),'child birth')
    return (K.GetProcessId(h),ft[0].value,Path(buf.value))
def env_for(tmp):
    d={k:v for k,v in os.environ.items() if k.upper() in {'SYSTEMROOT','WINDIR','SYSTEMDRIVE','COMSPEC','NUMBER_OF_PROCESSORS','PROCESSOR_ARCHITECTURE'}}
    d.update(TEMP=str(tmp),TMP=str(tmp),PATH=str(BASE/'bin')+';'+str(NET.parent),MYSQL_HISTFILE='NUL')
    return d
def readpipe(f,q,server):
    try:
        for line in f:
            if server:
                if b'ready for connections' in line.lower(): q.put('READY')
                if b'[ERROR]' in line:
                    q.put('ERR '+' '.join(re.findall(r'MY-\d+',line.decode('ascii','ignore'))))
            else: q.put(line.decode('utf-8','replace').rstrip('\r\n'))
    finally: q.put(None)
def readerr(f,errors):
    for line in f:
        errors.extend(re.findall(rb'ERROR (\d+)',line))
class Child:
    def __init__(self,case,args,label,server):
        self.case,self.args,self.label,self.server=case,args,label,server
        self.q=queue.Queue()
        self.errors=[]
        self.p=sp.Popen([str(x) for x in args],cwd=case.root,env=env_for(case.tmp),stdin=sp.DEVNULL if server else sp.PIPE,
                 stdout=sp.PIPE,stderr=sp.STDOUT if server else sp.PIPE,creationflags=sp.CREATE_NO_WINDOW)
        case.children.append(self)
        self.identity=child_id(self.p)
        require(self.p.pid not in previous_pids,'reused PID')
        require(self.identity[0]==self.p.pid and self.identity[2]==args[0],'child identity')
        event(label+' started',pid=self.p.pid,image=args[0].name,created=self.identity[1])
        self.out=threading.Thread(target=readpipe,args=(self.p.stdout,self.q,server),daemon=True)
        self.out.start()
        if not server:
            self.err=threading.Thread(target=readerr,args=(self.p.stderr,self.errors),daemon=True)
            self.err.start()
    def verify(self):
        require(self.p.poll() is None and child_id(self.p)==self.identity,'PID ownership')
        safe(self.case.root)
        if self.server:
            self.case.invariant()
            require('--datadir='+str(safe(self.case.data)) in self.p.args,'datadir owner')
    def wait(self,limit=30):
        self.p.wait(timeout=limit)
        self.out.join(2)
        if not self.server: self.err.join(2)
        event(self.label+' exit',pid=self.p.pid,code=self.p.returncode,errors=[int(x) for x in self.errors])
        return self.p.returncode
    def force_guard(self):
        self.verify()
        if self.server:
            path=safe(self.case.pidfile)
            require(path.read_text().strip()==str(self.p.pid),'PID file changed')
            self.verify()
    def drain(self):
        if self.p.poll() is None:
            if not self.server and self.p.stdin and not self.p.stdin.closed:
                try: self.p.stdin.close()
                except OSError: pass
            try: self.p.wait(30)
            except sp.TimeoutExpired:
                self.force_guard()
                self.p.kill() # Popen uses the original process HANDLE, never a PID lookup
                self.p.wait(30)
                event('forced stop by retained handle',pid=self.p.pid)
                self.case.forced=True
        require(self.p.poll() is not None and not own(self.p.pid),'teardown check')
def route(host,port,db,expected_port,expected_db,protocol='TCP',owned=True,external=False):
    require(host==LOCAL and protocol=='TCP' and port==expected_port and 1024<port<=65535 and port!=3306
            and re.fullmatch(r'tantu_test_[a-f0-9]{32}',db) and db==expected_db and owned and not external,'route rejected')
class Case:
    def __init__(self):
        acl(safe(F))
        self._target=Target(secrets.token_hex(16),0)
        self.root=self._target.root
        self.data=self.root/'data'
        self.tmp=self.root/'tmp'
        self.sec=self.root/'secrets'
        self.pidfile=self.root/'server.pid'
        self.init=self.sec/'setup.txt'
        self.db=self._target.db
        self.channel=self._target.channel
        self.users={'root':'root','dml':'u'+secrets.token_hex(9),'stop':'s'+secrets.token_hex(9)}
        self.keys={k:'aQ9!'+secrets.token_hex(30) for k in self.users}
        self.children=[]
        self.forced=self.tcp=self.verified=False
        self.port=self.conns=0
        self.reserve=self.fileid=None
        self.ca=self.data/'ca.pem'
    def anchor(self):
        self.fileid=self.root.stat().st_ino
    def invariant(self):
        t=self._target
        require(re.fullmatch('[0-9a-f]{32}',t.nonce),'nonce')
        require(self.root==t.root and self.fileid and safe(self.root).stat().st_ino==self.fileid,'root identity')
        require((self.tmp,self.data,self.sec,self.pidfile,self.init,self.ca)==
            (t.root/'tmp',t.root/'data',t.root/'secrets',t.root/'server.pid',t.root/'secrets/setup.txt',t.root/'data/ca.pem'),'paths')
    def create(self):
        private_dir(self.root,self.anchor)
        for d in (self.tmp,self.sec,self.data): private_dir(d)
        event('A private nonce tree',acl='protected',no_reparse=True)
    def remove_secret(self,f):
        if os.path.lexists(f):
            require(safe(f).stat().st_nlink==1,'secret link')
            acl(f)
            f.unlink()
        require(not os.path.lexists(f),'secret remains')
    def cleanup(self):
        problems=[]
        for child in reversed(self.children):
            try: child.drain()
            except Exception: problems.append('PID')
        if self.reserve is not None:
            try:
                self.reserve.close()
                self.reserve=None
            except Exception: problems.append('socket')
        if self.fileid is None:
            require(not os.path.lexists(self._target.root),'unverified directory')
            return
        self.invariant()
        for f in [self.init]+[self.sec/(x+'.cnf') for x in ('root','dml','stop')]:
            try: self.remove_secret(f)
            except Exception: problems.append('secret')
        require(not problems,'quarantined '+str(problems))
        acl(self.root)
        if self._target.port: require(checkport(self._target.port),'port in use on cleanup')
        for f in self.root.rglob('*'):
            safe(f)
            if f.is_file(): require(f.stat().st_nlink==1,'hard link')
        self.invariant()
        shutil.rmtree(self.root)
        require(not os.path.lexists(self.root),'directory remains')
        event('finally',pids_exited=[c.p.pid for c in self.children],port_unused=True,
              nonce_removed=True,files_removed=True,forced=self.forced,connections=self.conns)
        require(not self.forced,'emergency termination')
    def serverargs(self):
        return [SERVER,'--no-defaults','--no-monitor','--console','--persisted-globals-load=OFF',
            '--basedir='+str(BASE),'--datadir='+str(self.data),'--tmpdir='+str(self.tmp),
            '--pid-file='+str(self.pidfile),'--skip-log-bin','--general-log=OFF','--slow-query-log=OFF',
            '--local-infile=0','--mysqlx=0','--named-pipe=OFF']
    def initialize(self):
        require(not self._target.port and self.reserve is None,'already allocated')
        self.reserve=socket.socket(socket.AF_INET,socket.SOCK_STREAM)
        self.reserve.setsockopt(socket.SOL_SOCKET,socket.SO_EXCLUSIVEADDRUSE,1)
        self.reserve.bind((LOCAL,0))
        self._target=self._target._replace(port=self.reserve.getsockname()[1])
        self.port=self._target.port
        require(self.port not in previous_ports and checkport(self.port) and self.port!=3306,'port not private')
        c=Child(self,self.serverargs()+['--initialize','--skip-networking'],'B initialize',True)
        end=time.monotonic()+120
        samples=0
        while c.p.poll() is None and time.monotonic()<end:
            require(not own(c.p.pid),'unexpected init listener')
            samples+=1
            time.sleep(.15)
        require(c.wait(1)==0 and c.q.get(timeout=2) is None,'initialization')
        u=safe(self.data/'auto.cnf').read_text(encoding='ascii')
        self.uuid=str(uuid.UUID(re.search(r'server-uuid\s*=\s*([0-9a-f-]+)',u,re.I)[1]))
        event('B new datadir',uuid_recorded=True,listener_checks=samples,port=self.port)
    def prepare(self):
        securefile(self.init,"ALTER USER 'root'@'localhost' IDENTIFIED BY '"+self.keys['root']+"';")
    def start(self,tcp):
        self.tcp=tcp
        self.verified=False
        args=self.serverargs()
        if tcp:
            require(self.locked and not list(self.sec.iterdir()) and digest(self.ca)==self.ca_hash
                    and checkport(self.port) and self.server.p.returncode==0,'E prerequisites')
            args+=['--port='+str(self.port),'--bind-address='+LOCAL,'--skip-name-resolve',
                   '--shared-memory=OFF','--require-secure-transport=ON']
        else:
            args+=['--skip-networking','--shared-memory','--shared-memory-base-name='+self.channel,
                   '--init-file='+str(self.init)]
        self.invariant()
        require(self.port==self._target.port and self.channel==self._target.channel,'endpoint anchor')
        if tcp:
            self.reserve.close()
            self.reserve=None
        self.server=Child(self,args,'E TCP' if tcp else 'C MEMORY',True)
        c=self.server
        deadline=time.monotonic()+60
        while time.monotonic()<deadline:
            if c.p.poll() is None:
                active=own(c.p.pid)
                require(not active or (tcp and active==[LOCAL+':'+str(self.port)]),'unexpected endpoint')
            try: line=c.q.get(timeout=.25)
            except queue.Empty: continue
            if line=='READY': break
            raise Halt('startup '+str(line))
        else: raise Halt('readiness timeout')
        self.verify()
        if not tcp:
            self.remove_secret(self.init)
            acl(safe(self.ca),False)
            self.ca_hash=digest(self.ca)
        event('endpoint',listeners=own(c.p.pid),mode='TCP' if tcp else 'MEMORY',tcp_listeners=len(own(c.p.pid)),pidfile_match=True)
    def verify(self):
        self.invariant()
        require(self.port==self._target.port and self.channel==self._target.channel and self.db==self._target.db,'binding')
        self.server.verify()
        require(safe(self.pidfile).read_text().strip()==str(self.server.p.pid),'wrong PID')
        ls=listeners()
        active=[a for a,b in ls if b==self.server.p.pid]
        if self.tcp:
            addr=LOCAL+':'+str(self.port)
            require(active==[addr] and sum(a==addr for a,b in ls)==1 and digest(self.ca)==self.ca_hash,'TCP guard')
        else: require(not active,'listener before E')
    def send(self,c,sql):
        self.verify()
        c.verify()
        c.p.stdin.write((sql+';\n').encode('ascii'))
        c.p.stdin.flush()
    def query(self,c,sql):
        marker=secrets.token_hex(12)
        self.send(c,sql+";\nSELECT '"+marker+"'")
        rows=[]
        end=time.monotonic()+15
        while True:
            line=c.q.get(timeout=max(0,end-time.monotonic()))
            require(line is not None,'unexpected client EOF')
            if line==marker: return rows
            rows.append(line)
    def single(self,c,sql):
        rows=self.query(c,sql)
        require(len(rows)==1,'row count')
        return rows[0]
    def identity(self,c,key,selected):
        user=self.users[key]+'@'+(LOCAL if self.tcp else 'localhost')
        data=self.single(c,"SELECT CURRENT_USER(),@@server_uuid,@@pid_file,@@datadir,@@local_infile,@@named_pipe,@@shared_memory,@@skip_networking,@@foreign_key_checks,@@sql_mode,COALESCE(DATABASE(),'-'),@@port,@@bind_address,@@skip_name_resolve,@@shared_memory_base_name").split('\t')
        require(len(data)==15,'metadata field count')
        require(data[0]==user and data[1]==self.uuid,'principal/UUID')
        require(Path(data[2])==self.pidfile and Path(data[3])==self.data,'directories')
        require(data[4:9]==(['0','0','0','0','1'] if self.tcp else ['0','0','1','1','1']),'channel flags')
        require('STRICT_TRANS_TABLES' in data[9] or 'STRICT_ALL_TABLES' in data[9],'not strict')
        require(data[10]==(self.db if selected else '-'),'schema mismatch')
        require(self.single(c,"SELECT COUNT(*) FROM information_schema.plugins WHERE PLUGIN_NAME='mysqlx' AND PLUGIN_STATUS='ACTIVE'")=='0','mysqlx active')
        if self.tcp:
            require(data[11:14]==[str(self.port),LOCAL,'1'],'bind flags')
            require(self.single(c,'SELECT @@require_secure_transport')=='1','transport policy')
            row=self.single(c,"SHOW SESSION STATUS LIKE 'Ssl_cipher'").split('\t')
            require(len(row)==2 and row[1],'TLS missing')
            event('TLS',cipher=row[1],secure_transport=1)
        else: require(data[14]==self.channel,'channel mismatch')
        self.verified=True
    def spawn_client(self,key,args):
        self.verify()
        t=self._target
        require(key in ('stop','dml','root') and (key!='root')==self.tcp,'principal')
        cfg=t.root/'secrets'/(key+'.cnf')
        expected=[CLIENT,'--defaults-file='+str(cfg),'--no-login-paths','--batch','--unbuffered',
                  '--raw','--skip-column-names','--skip-reconnect','--local-infile=0','--connect-timeout=8']
        if self.tcp:
            route(LOCAL,self.port,self.db,t.port,t.db)
            expected+=['--protocol=TCP','--host='+LOCAL,'--port='+str(t.port),'--ssl-mode=VERIFY_CA','--ssl-ca='+str(t.root/'data/ca.pem')]
            if key=='dml': expected+=['--database='+t.db]
        else: expected+=['--protocol=MEMORY','--shared-memory-base-name='+t.channel,'--ssl-mode=DISABLED']
        require(tuple(args)==tuple(expected),'client arguments')
        return Child(self,tuple(args),'client '+key,False)
    @contextmanager
    def client(self,key):
        self.verify()
        cfg=self.sec/(key+'.cnf')
        require(self.tcp==(key!='root'),'bad transport')
        args=[CLIENT,'--defaults-file='+str(cfg),'--no-login-paths','--batch','--unbuffered',
              '--raw','--skip-column-names','--skip-reconnect','--local-infile=0','--connect-timeout=8']
        if self.tcp:
            route(LOCAL,self.port,self.db,self._target.port,self._target.db)
            args+=['--protocol=TCP','--host='+LOCAL,'--port='+str(self.port),'--ssl-mode=VERIFY_CA','--ssl-ca='+str(self.ca)]
            if key=='dml': args+=['--database='+self.db]
        else: args+=['--protocol=MEMORY','--shared-memory-base-name='+self.channel,'--ssl-mode=DISABLED']
        securefile(cfg,'[client]\nuser='+self.users[key]+'\npassword='+self.keys[key])
        try:
            c=self.spawn_client(key,args)
            self.conns+=1
            self.identity(c,key,key=='dml')
            self.remove_secret(cfg)
            event('verified '+key,uuid_match=True,account_match=True,strict=True,local_infile=0,
                  mysqlx_active=0,protocol='VERIFY_CA' if self.tcp else 'MEMORY',client_file_removed=True)
            yield c
        finally:
            try:
                if os.path.lexists(cfg): self.remove_secret(cfg)
            finally:
                if 'c' in locals() and c.p.poll() is None:
                    try: c.p.stdin.close()
                    except OSError: pass
                    c.wait(15)

    def shutdown(self,c):
        require(self.verified and c.p.poll() is None and self.server.p.poll() is None,'lost session')
        self.send(c,'SHUTDOWN')
        c.p.stdin.close()
        rc=c.wait(30)
        require(self.server.wait(30)==0 and not own(self.server.p.pid) and rc==0,'shutdown')
        event('authenticated shutdown',phase='E' if self.tcp else 'D')
    def local(self):
        self.start(False)
        self.locked=self.selected=False
        with self.client('root') as c:
            try:
                def admin(stmt,selected=True):
                    self.identity(c,'root',selected)
                    require(not self.query(c,stmt),'unexpected admin output')
                admin("CREATE DATABASE "+self.db+" CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci",False)
                self.query(c,"USE "+self.db)
                self.selected=True
                self.identity(c,'root',True)
                require(self.single(c,"SELECT @@collation_database")=='utf8mb4_0900_ai_ci','collation')
                partial=self.single(c,'SELECT @@partial_revokes')
                require(partial in ('0','1'),'unknown partial_revokes')
                target=self.db if partial=='1' else self.db.replace('_','\\_')
                scope=chr(96)+target+chr(96)+'.*'
                for key in ['dml','stop']:
                    principal="'"+self.users[key]+"'@'127.0.0.1'"
                    admin("CREATE USER "+principal+" IDENTIFIED BY '"+self.keys[key]+"' REQUIRE SSL")
                    grant="SELECT, INSERT, UPDATE, DELETE ON "+scope if key=='dml' else "SHUTDOWN ON *.*"
                    admin("GRANT "+grant+" TO "+principal)
                    rows=self.query(c,'SHOW GRANTS FOR '+principal)
                    wanted=['GRANT '+grant+' TO ']
                    if key=='dml': wanted+=['GRANT USAGE ON *.* TO ']
                    require(len(rows)==len(wanted) and all(any(x.startswith(y) for x in rows) for y in wanted)
                            and all('GRANT OPTION' not in x for x in rows),'grant scope '+key)
                    require(self.single(c,"SELECT COUNT(*) FROM mysql.user WHERE User='"+self.users[key]+"' AND Host='127.0.0.1' AND ssl_type='ANY'")=='1','SSL required')
                    event('D grant '+key,grants=[x.replace(self.users[key],key).replace(target,'DB') for x in rows],exact=True,partial_revokes=int(partial))
                require(self.single(c,"SELECT COUNT(*) FROM mysql.user WHERE User='root' AND Host<>'localhost'")=='0','root hosts')
                require(self.single(c,"SELECT COUNT(*) FROM information_schema.tables WHERE table_schema=DATABASE()")=='0','DB not empty')
                schema.install(self,c,event)
                admin("ALTER USER 'root'@'localhost' ACCOUNT LOCK")
                require(self.single(c,"SELECT COUNT(*) FROM mysql.user WHERE User='root' AND Host='localhost' AND account_locked='Y' AND authentication_string<>''")=='1','root lock')
                self.locked=True
                event('D locked root',schema_verified=True,ca_recorded=True)
            finally:
                if self.verified and c.p.poll() is None and self.server.p.poll() is None:
                    self.identity(c,'root',self.selected)
                    self.shutdown(c)
        self.keys.pop('root')
        require(self.locked and self.server.p.returncode==0,'D failure')
    def network(self):
        self.start(True)
        with self.client('stop') as sc:
            try:
                with self.client('dml') as c:
                    before=self.query(c,'SHOW TABLES')
                    require(len(before)==24 and 'probe_denied' not in before,'tables before')
                    self.identity(c,'dml',True)
                    self.send(c,'CREATE TABLE probe_denied (id INT PRIMARY KEY)')
                    c.p.stdin.close()
                    rc=c.wait(15)
                    require(rc!=0 and c.errors==[b'1142'],'expected CREATE denial')
                    event('E DDL denied',mysql_error=1142)
                with self.client('dml') as check:
                    require(self.query(check,'SHOW TABLES')==before,'table created')
                    event('E unchanged after denial',tables=len(before))
                serve(self)
            finally:
                if self.verified and sc.p.poll() is None and self.server.p.poll() is None:
                    self.identity(sc,'stop',False)
                    self.shutdown(sc)
                else: raise Halt('stop session lost')
def lifecycle(case,body):
    try:
        case.create()
        body(case)
    finally:
        case.cleanup()

previous_ports=set()
previous_pids=set()

def serve(case):
    """Private redirected pipes only. Never send raw logs, or accept connection options."""
    case.verify()
    print(json.dumps(dict(Nonce=case._target.nonce,Port=case.port,Pid=case.server.p.pid,
                          User=case.users['dml'],Secret=case.keys['dml'],Uuid=case.uuid,
                          CaHash=case.ca_hash)),flush=True)
    inbox=queue.Queue()
    def receive():
        # Read the pipe without locking Python buffered stdin during emergency exit.
        buf=b''
        while chunk:=os.read(0,256):
            buf+=chunk
            while b'\n' in buf:
                line,buf=buf.split(b'\n',1)
                inbox.put(line.strip().decode('ascii'))
        inbox.put('eof')
    # Only one thread owns stdin throughout both cycles (see run).
    global commands
    if commands is None:
        commands=inbox
        threading.Thread(target=receive,daemon=True).start()
    end=time.monotonic()+120
    while time.monotonic()<end:
        case.verify()
        try: command=commands.get(timeout=.1)
        except queue.Empty: continue
        if command=='done':
            event('PlayerStore assertions completed')
            return
        require(command=='verify','test aborted')
        case.verify()
        print('owned',flush=True)
    raise Halt('application timeout')

commands=None

def cycle(case):
    case.initialize()
    case.prepare()
    case.local()
    case.network()

def run():
    global output
    require(not sys.stdin.isatty() and not sys.stdout.isatty() and
            stat.S_ISFIFO(os.fstat(1).st_mode) and stat.S_ISFIFO(os.fstat(0).st_mode),'private pipe')
    explicit_context(sys.stdin.readline().strip())
    for path in (P,F,E,SERVER,CLIENT,W/'tmp'): safe(path)
    acl(F)
    require(not list(F.iterdir()) and shutil.disk_usage(W).free>4*1024**3,'preflight')
    # An exclusive run ledger prevents a second test invocation reusing this authorization.
    ledger=E/'cycles.jsonl'
    ledger.touch(exist_ok=False)
    output=ledger
    for path in (SERVER,CLIENT):
        args=[path,'--no-defaults']+(['--no-login-paths'] if path==CLIENT else [])+['--version']
        v=sp.check_output(args,stderr=sp.STDOUT,creationflags=sp.CREATE_NO_WINDOW,env=env_for(W/'tmp'),timeout=15)
        require(b'8.4.9 ' in v,'tool version')
        event(path.name,version='8.4.9',exit_code=0)
    roots=set()
    for n in (1,2):
        event('begin',cycle=n)
        schema.plan(event)
        case=Case()
        require(case.root not in roots,'nonce reuse')
        roots.add(case.root)
        try: lifecycle(case,cycle)
        finally: schema.plan(event)
        previous_pids.update(c.p.pid for c in case.children)
        previous_ports.add(case.port)
        require(not list(F.iterdir()) and all(checkport(p) for p in previous_ports),'postflight')
        event('complete',cycle=n,fixtures=0)
        print('clean',flush=True)
    # Reader has consumed the last command. Wait for EOF before interpreter finalization.
    print('finished',flush=True)
    require(commands.get(timeout=10)=='eof','stdin not closed')

if __name__=='__main__':
    try: run()
    except BaseException as exc:
        import traceback
        frames=[(Path(f.filename).name,f.lineno) for f in traceback.extract_tb(exc.__traceback__)]
        event('BLOCKED',reason=str(exc) if isinstance(exc,(Halt,ValueError)) else type(exc).__name__,lines=frames)
        sys.exit(2)
