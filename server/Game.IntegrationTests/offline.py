"""No DB, OS process, socket, destructive operation or actual credential."""
import sys,runpy
from unittest.mock import Mock,patch
from types import SimpleNamespace
from contextlib import contextmanager,ExitStack
def audit(name,args):
    if name in ('subprocess.Popen','os.system','os.kill','socket.__new__','os.remove','os.mkdir'):
        raise RuntimeError('forbidden '+name)
sys.addaudithook(audit)
m=runpy.run_path('fixture.py')
Case,Child,Halt=m['Case'],m['Child'],m['Halt']
g=Case.verify.__globals__
seen=[]
def expect(flag):
    if not flag: raise AssertionError('unexpected result')
class Spawn(Exception): pass
@contextmanager
def sim():
    with ExitStack() as stack:
        fake=Mock(side_effect=Spawn)

        secret=Mock()
        packet=SimpleNamespace(pid='410001',identity=(410001,100,m['SERVER']),ls=[('127.0.0.1:61677',410001)])
        def safe(p):
            if p==case.root: return SimpleNamespace(stat=lambda:SimpleNamespace(st_ino=123))
            if p==case.pidfile: return SimpleNamespace(read_text=lambda:packet.pid)
            return p
        stack.enter_context(patch.dict(g,dict(acl=lambda *a:None,safe=lambda x:x,child_id=lambda p:packet.identity,
              digest=lambda p:'pinned',listeners=lambda:packet.ls,securefile=secret)))
        case=Case()
        case._target=case._target._replace(port=61677)
        case.port=61677
        case.tcp=True
        case.fileid=123
        case.ca_hash='pinned'
        c=object.__new__(Child)
        c.server=True
        c.case=case
        c.identity=packet.identity
        c.p=Mock(pid=410001,args=['--datadir='+str(case.data)])
        c.p.poll.return_value=None
        case.server=c
        g['safe']=safe
        stack.enter_context(patch.object(m['Path'],'exists',return_value=False))
        stack.enter_context(patch.object(g['os'].path,'lexists',return_value=False))
        g['Child']=fake
        yield case,c,packet,fake,c.p.kill
def exercise(name):
    with sim() as (a,c,env,boundary,stop):
        if name=='db_mutated': a.db='tantu_test_'+'a'*32
        if name=='port_mutated': a.port=61678;env.ls=[('127.0.0.1:61678',410001)]
        if name=='changed_inode': a.fileid=456
        if name=='bad_pidfile': env.pid='123'
        if name=='reuse': env.identity=(410001,101,m['SERVER'])
        if name=='handle': env.identity=(123,100,m['SERVER'])
        if name=='executable': env.identity=(410001,100,m['CLIENT'])
        if name=='datadir': c.p.args=[]
        if name=='CA': a.ca_hash='other'
        if name=='owner': env.ls=[('127.0.0.1:61677',410002)]
        if name=='other_listener': env.ls.append(('0.0.0.0:65000',410001))
        if name=='dead': c.p.poll.return_value=0
        if name=='channel': a.channel='different'
        changes={'host':'--host=192.0.2.1','localhost':'--host=localhost','ipv6':'--host=::1',
            'multi':'--host=127.0.0.1,localhost','port':'--port=3307','3306':'--port=3306',
            'prefix':'--database=other','other_nonce':'--database=tantu_test_'+'1'*32,
            'pipe':'--protocol=PIPE','memory':'--protocol=MEMORY','infile':'--local-infile=1',
            'tls':'--ssl-mode=PREFERRED','external':'--defaults-file=foreign.cnf'}
        real=a.spawn_client
        def alter(k,args):
            if name in changes:
                v=changes[name]
                i=next(i for i,x in enumerate(args) if str(x).startswith(v.split('=')[0]+'='))
                args[i]=v
            if name=='extra': args.append('--host=localhost')
            if name=='last_second_pid': env.identity=(410001,999,m['SERVER'])
            return real(k,args)
        a.spawn_client=alter
        if name.startswith('drain'):
            c.p.wait.side_effect=g['sp'].TimeoutExpired('mock',30)
            if name=='drain_pidfile': env.pid='123'
            if name=='drain_reuse': env.identity=(410001,101,m['SERVER'])
            if name=='drain_missing':
                original=g['safe']
                def no_pidfile(p):
                    if p==a.pidfile: raise FileNotFoundError()
                    return original(p)
                g['safe']=no_pidfile
            if name=='drain_handle': env.identity=(0,100,m['SERVER'])
            try: c.drain()
            except (Halt,FileNotFoundError): pass
            else: raise AssertionError(name)
            expect(not c.p.kill.called and not stop.called)
        else:
            try:
                with a.client('dml'): raise AssertionError('unexpected connection')
            except Halt: expect(name!='control')
            except Spawn: expect(name=='control')
            expect(boundary.call_count==int(name=='control'))
        seen.append(name)
        print('PASS',name,'mock_boundary',boundary.call_count,'stop_attempts',stop.call_count)
for n in ('control db_mutated port_mutated changed_inode bad_pidfile reuse handle executable datadir CA owner other_listener dead channel host localhost ipv6 multi port 3306 prefix other_nonce pipe memory infile tls external extra last_second_pid drain_pidfile drain_reuse drain_missing drain_handle').split(): exercise(n)
with sim() as (a,c,env,boundary,stop):
    a.create=Mock(side_effect=Halt('setup interrupted'))
    a.cleanup=Mock()
    try: g['lifecycle'](a,Mock())
    except Halt: pass
    expect(a.cleanup.call_count==1)
    print('PASS partial setup enters finally')
with sim() as (a,c,env,boundary,stop):
    a.children=[Mock(),Mock()]
    a.children[1].drain.side_effect=Halt('simulated drain failure')
    a.remove_secret=Mock(side_effect=[OSError(),None,None,None])
    try: a.cleanup()
    except Halt as e: expect('quarantined' in str(e))
    else: raise AssertionError('missing quarantine')
    expect(a.remove_secret.call_count==4 and a.children[0].drain.called and not stop.called)
    print('PASS all four secret cleanups attempted and quarantine on failure')
g['sid']='S-1-5-21-1'
good='O:S-1-5-21-1D:P(A;OICI;FA;;;S-1-5-21-1)'
g['check_acl'](good,True)
for bad in (good.replace('D:P','D:'),good.replace('-1D:', '-2D:'),good+'(A;;FA;;;WD)'):
    try: g['check_acl'](bad,True)
    except Halt: continue
    raise AssertionError('ACL accepted')
print('PASS synthetic SDDL owner, protection and extra ACE')
print('Offline only. No real clients/SQL/termination. Client and drain cases:',len(seen))


# §4.3 exceptions. Exercise real dispatch / finally with fake OS, SQL and processes.
for failure in ['partial-setup','after-create-db']:
    with sim() as (a,c,env,boundary,kill):
        trace=[]
        a.tcp=False
        a.verified=True
        a.children=[Mock()]
        a.children[0].p.pid=410001
        a.children[0].drain.side_effect=lambda:trace.append('drain')
        a.remove_secret=lambda p: trace.append('secret')
        env.ls=[]
        def fake_dir(p,created=None):
            if created:
                a.fileid=123
            elif failure=='partial-setup':
                raise Halt(failure)
        a.initialize=Mock()
        a.prepare=Mock()
        a.start=lambda tcp: expect(not tcp)
        a.network=Mock()
        a.identity=Mock()
        a.shutdown=lambda client:trace.append('shutdown')
        @contextmanager
        def local(key):
            expect(key=='root')
            yield c
        a.client=local
        def query(client,s):
            if s.startswith('CREATE DATABASE '):
                trace.append('database')
                return []
            raise Halt(failure)
        a.query=query
        with patch.dict(g,private_dir=fake_dir),patch.object(m['Path'],'rglob',return_value=[]), \
             patch.object(g['shutil'],'rmtree',side_effect=lambda p:trace.append('tree')):
            try: g['lifecycle'](a,g['cycle'])
            except Halt as ex: expect(str(ex)==failure)
            else: raise AssertionError(failure)
        prefix=[] if failure=='partial-setup' else ['database','shutdown']
        expect(trace==prefix+['drain']+['secret']*4+['tree'])
        expect(not a.network.called and not kill.called and not boundary.called)
        print('PASS simulated',failure,*trace)
s=m['schema']
b=s.plan(lambda *a,**kw: None)
cols,idx,refs=s.model(b)
expect(len(cols)==24 and len(refs)==23 and list(map(len,b))==[13,1,2,1,4,1])
for invalid in ['/*! USE tantu */;', 'SELECT 1.2;', 'DELIMITER $$', "SELECT 'unclosed;"]:
    try: list(s.statements(invalid))
    except ValueError: continue
    raise AssertionError('lexer')
expect(list(s.statements("SELECT 'a;b'; -- ;"))==["SELECT 'a;b'"])
print('PASS schema manifest, model and lexer')

# 1681 is allowed only once and only for the two pinned CREATE statements.
def must_reject(fn, *args):
    try:
        fn(*args)
    except ValueError:
        return
    raise AssertionError('unexpected 1681 acceptance')

for ordinal, table, column in [(5,'player_item','khoa'), (9,'player_mount','dang_cuoi')]:
    sql = b[0][ordinal-1]
    target = s.width_target(s.SOURCES[0], ordinal, sql)
    expect(target == (table, column))
    for source in [s.SOURCES[1], ('other.sql', s.WIDTH_SOURCE[1]), (s.WIDTH_SOURCE[0], '0'*64)]:
        must_reject(s.width_target, source, ordinal, sql)
    must_reject(s.width_target, s.SOURCES[0], ordinal+1, sql)
    for changed in [sql.replace(table,'wrong'), sql.replace(column,'other'),
                    sql.replace('TINYINT(1)','TINYINT'), sql+' ']:
        must_reject(s.width_target, s.SOURCES[0], ordinal, changed)
    print('PASS 1681 pinned source and DDL', table)
    row = (table,column,'tinyint(1)','NO','0','-','-')
    read = Mock(return_value=[row])
    warning = s.WIDTH_WARNING
    for rows in [[], [warning]]:
        s.verify_warnings(target, rows, read)
    expect(read.call_count==2)
    for rows in [[warning,warning], [warning+'!'], [warning.replace('1681','1682')],
                 [warning.replace('Warning','Note')], [warning,'other']]:
        must_reject(s.verify_warnings,target,rows,read)
    must_reject(s.verify_warnings,None,[warning],read)
    expect(read.call_count==2)
    print('PASS 1681 exact diagnostic and multiplicity', table)
    for bad in [[],[row,row]] + [[row[:n]+(v,)+row[n+1:]] for n,v in
            enumerate(['other','bad','tinyint(1) unsigned','YES','1','auto_increment','generated'])]:
        must_reject(s.verify_warnings,target,[warning],Mock(return_value=bad))
        must_reject(s.verify_warnings,target,[],Mock(return_value=bad))
    print('PASS 1681 metadata positive and negative', table)
