"""Only the six byte-pinned migrations. This is not a general SQL loader."""
from pathlib import Path
import hashlib
import re
from manifest import SOURCES

ROOT = Path(__file__).resolve().parents[2]
PARENTS = {
    'sect': ('sect_id', 'TEST_SECT'), 'realm': ('realm_id', 'TEST_REALM'),
    'map': ('map_id', 'TEST_MAP_A', 'TEST_MAP_B'), 'skill': ('skill_id', 'TEST_SKILL'),
    'item': ('item_id', 'TEST_ITEM'), 'currency': ('cur_id', 'CUR_LT', 'CUR_LT_KHOA'),
    'quest': ('quest_id', 'TEST_QUEST'), 'buff': ('buff_id',),
    'toa_ky_v11': ('mount_id', 'TEST_MOUNT')
}
BASE = 'account player player_potential player_skill player_item player_currency player_quest player_buff player_mount player_kiep_log party chat_log funnel_event'
ORDER = [BASE, 'player', 'player player', 'player', 'player_item player_item player player_shop_limit', 'player_unlock']
CHARSET = 'utf8mb4_0900_ai_ci'

def check(ok, reason):
    if not ok:
        raise ValueError(reason)

def statements(text):
    # Keep quoted tokens intact. Fail closed on syntax absent from the pinned grammar.
    token = re.compile(r"--[ \t][^\r\n]*|'(?:\\.|''|[^'\\])*'|[A-Za-z0-9_]+|[(),;=]|\s+")
    pos, buf = 0, []
    while pos < len(text):
        m = token.match(text, pos)
        check(m, 'unexpected SQL token')
        val = m[0]
        pos = m.end()
        if val == ';':
            stmt = ''.join(buf).strip()
            check(stmt, 'empty statement')
            yield stmt
            buf.clear()
        elif not val.startswith('--'):
            buf.append(val)
    check(not ''.join(buf).strip(), 'unfinished SQL')

def plan(event):
    batches = []
    for i, (name, expected) in enumerate(SOURCES):
        path = ROOT/name
        check(path.resolve() == path, 'source link')
        data = path.read_bytes()
        actual = hashlib.sha256(data).hexdigest()
        check(actual == expected, 'source hash')
        stmts = list(statements(data.decode('utf-8-sig')))
        if i < 5:
            check(stmts.pop(0) == 'USE tantu', 'USE mismatch')
        for n, (stmt, table) in enumerate(zip(stmts, ORDER[i].split(), strict=True)):
            op = 'CREATE TABLE ' if i in (0,5) or (i,n)==(4,3) else 'ALTER TABLE '
            check(stmt.startswith(op + ('IF NOT EXISTS ' if i==5 else '') + table + ' ') or
                  (i==4 and n==1 and re.match(r'ALTER TABLE player_item\s+ADD COLUMN ',stmt)), 'DDL order')
        event('source', path=name, sha256=actual, count=len(stmts), diff='-USE tantu;' if i<5 else '')
        batches.append(stmts)
    check(len(batches)==6, 'source count')
    return batches

def parent_sql():
    for name, (key, *_) in PARENTS.items():
        yield f"CREATE TABLE {name} ({key} VARCHAR(64) NOT NULL, PRIMARY KEY ({key})) ENGINE=InnoDB"

def model(batches):
    # Derive final column order, keys and InnoDB supporting indexes from pinned DDL.
    cols, indexes, refs = {}, {}, {}
    def column(field):
        name, kind, flags = field.split(' ', 2)
        nullable = 'NO' if 'NOT NULL' in flags else 'YES'
        default = flags.split('DEFAULT ')[-1].split()[0].strip("'") if 'DEFAULT ' in flags else '<null>'
        typ = kind.split('(')[0].lower() + kind[len(kind.split('(')[0]):]
        collation = CHARSET if typ.startswith(('varchar','enum')) else '-'
        return (name,typ,nullable,default,'auto_increment' if 'AUTO_INCREMENT' in flags else '-',collation)
    for stmt in [*parent_sql(), *(s for batch in batches for s in batch)]:
        s = ' '.join(stmt.replace('IF NOT EXISTS ', '').split())
        table = s.split()[2]
        if s.startswith('ALTER'):
            if 'DROP FOREIGN KEY' in s:
                del refs[table,'player_item_ibfk_2']
            else:
                for add in s.split('ADD COLUMN ')[1:]:
                    spec, after = add.rstrip(', ').split(' AFTER ')
                    fields = cols[table]
                    fields.insert([f[0] for f in fields].index(after)+1, column(spec))
            continue
        fields = cols[table] = []
        keys = indexes[table] = []
        fk = 0
        for field in re.split(r',\s*(?![^()]*\))', s[s.index('(')+1:s.rindex(')')].strip()):
            if field.startswith(('PRIMARY KEY','UNIQUE KEY','KEY ')):
                names = field.split('(')[1][:-1].replace(' ','')
                keys.append(('PRIMARY' if field.startswith('PRIMARY') else names.split(',')[0],
                             int(field.startswith('KEY ')), names))
            elif field.startswith('FOREIGN KEY'):
                fk += 1
                child, parent, pk = re.fullmatch(r'FOREIGN KEY \((\w+)\) REFERENCES (\w+)\((\w+)\)',field).groups()
                refs[table,f'{table}_ibfk_{fk}'] = (child,parent,pk)
                if not any(k[2].split(',')[0]==child for k in keys):
                    keys.append((child,1,child))
            else:
                fields.append(column(field))
                if ' UNIQUE' in field:
                    keys.append((fields[-1][0],0,fields[-1][0]))
    return cols,indexes,refs

FK_SQL = """SELECT k.table_name,k.constraint_name,k.column_name,k.referenced_table_name,k.referenced_column_name
 FROM information_schema.key_column_usage k JOIN information_schema.referential_constraints r
 ON k.constraint_schema=r.constraint_schema AND k.constraint_name=r.constraint_name AND k.table_name=r.table_name
 WHERE k.table_schema=DATABASE() AND k.referenced_table_schema=DATABASE() AND r.unique_constraint_schema=DATABASE()"""

def validate(read, batches, event):
    cols, indexes, refs = model(batches)
    tables = read('tables', 'SELECT table_name,engine,table_collation FROM information_schema.tables WHERE table_schema=DATABASE()')
    check(sorted(tables)==sorted((t,'InnoDB',CHARSET) for t in cols), 'tables')
    actual = read('columns', """SELECT table_name,column_name,column_type,is_nullable,COALESCE(column_default,'<null>'),
        IF(extra='','-',extra),COALESCE(collation_name,'-') FROM information_schema.columns
        WHERE table_schema=DATABASE() ORDER BY table_name,ordinal_position""")
    for t, fields in cols.items():
        observed = [r[1:] for r in actual if r[0]==t]
        check(observed==fields, 'columns '+t)
    check(sorted(read('foreign keys',FK_SQL))==sorted(k+v for k,v in refs.items()),'foreign keys')
    actual = read('indexes', """SELECT table_name,index_name,non_unique,GROUP_CONCAT(column_name ORDER BY seq_in_index)
        FROM information_schema.statistics WHERE table_schema=DATABASE() GROUP BY table_name,index_name,non_unique""")
    residual = ('player_item','item_id','1','item_id') in actual
    event('residual item_id index', present=residual)
    if not residual:
        indexes['player_item'].remove(('item_id',1,'item_id'))
    check(sorted(actual)==sorted((t,n,str(u),c) for t,keys in indexes.items() for n,u,c in keys),'indexes')

# MySQL 8.4.9, H00-02_1681_REQUEST. Bind the exception to the exact input
# and the actual statements sent to mysql, not to a message substring.
WIDTH_SOURCE = ('docs/gdd/sql/player_schema.sql',
                'c8e81c8b3a2d713da00672003fba1c38a7af7c60fd93ec97376d657e96774275')
WIDTH_DDL = {
    5: ('player_item', 'khoa', '3cfe92f20af56a083d9a18a8e78ce0a34a54ba3fbdbb5b8044cf843979dc0563'),
    9: ('player_mount', 'dang_cuoi', '4ed62428708f3f10ae325e0cb758ed9c104bf4985b1191a087c978a817073a27')
}
WIDTH_WARNING = 'Warning\t1681\tInteger display width is deprecated and will be removed in a future release.'

def width_target(source, ordinal, sql):
    if source != WIDTH_SOURCE or ordinal not in WIDTH_DDL:
        check('TINYINT(1)' not in sql, 'unexpected display width')
        return None
    table, column, expected = WIDTH_DDL[ordinal]
    check(sql.startswith(f'CREATE TABLE {table} (') and sql.count('TINYINT(1)') == 1
          and re.search(rf'\b{column}\s+TINYINT\(1\) NOT NULL DEFAULT 0,', sql)
          and hashlib.sha256(sql.encode('ascii')).hexdigest() == expected, 'wrong width DDL')
    return table, column

def verify_warnings(target, warnings, read):
    check(not warnings or (target is not None and warnings == [WIDTH_WARNING]), 'SQL warnings')
    if target is None:
        return
    table, column = target
    # The owner verifies DATABASE() and @@server_uuid before each read.
    rows = read('1681 metadata', f"""SELECT table_name,column_name,column_type,is_nullable,
        column_default,IF(extra='','-',extra),IF(generation_expression='','-','generated')
        FROM information_schema.columns WHERE table_schema=DATABASE()
        AND table_name='{table}' AND column_name='{column}'""")
    check(rows == [(table,column,'tinyint(1)','NO','0','-','-')], 'width column mismatch')

def install(case, client, event):
    def run(sql):
        case.identity(client,'root',True)
        return case.query(client,sql)
    def read(label,sql):
        rows = [tuple(row.split('\t')) for row in run(sql)]
        event(label, rows=rows)
        return rows
    def apply(sql, source=None, ordinal=None):
        target = width_target(source, ordinal, sql)
        # SHOW WARNINGS must precede the SELECT marker in the mysql batch protocol.
        warnings = run(sql+';\nSHOW WARNINGS')
        event('SHOW WARNINGS', ddl=' '.join(sql.split()[:3]), ordinal=ordinal, rows=warnings)
        verify_warnings(target, warnings, read)
    batches = plan(event)
    for stmt in parent_sql():
        apply(stmt)
    for i, batch in enumerate(batches):
        if i==4:
            before = sorted(read('FK before 04',FK_SQL))
            item = ('player_item','player_item_ibfk_2','item_id','item','item_id')
            check([r for r in before if r[0]=='player_item' and (r[1]==item[1] or r[2]=='item_id')]==[item],'FK 04')
            before.remove(item)
        if i==5:
            check(run("SELECT COUNT(*) FROM information_schema.tables WHERE table_schema=DATABASE() AND table_name='player_unlock'")==['0'],'05 exists')
        for ordinal, stmt in enumerate(batch, 1):
            apply(stmt, SOURCES[i], ordinal)
        if i==4:
            after = sorted(read('FK after 04',FK_SQL))
            after.remove(('player_shop_limit','player_shop_limit_ibfk_1','player_id','player','player_id'))
            check(after==before and ('player_item','player_item_ibfk_1','player_id','player','player_id') in after,'FK delta')
    validate(read,batches,event)
    for table, (key,*values) in PARENTS.items():
        for value in values:
            apply(f"INSERT INTO {table} ({key}) VALUES ('{value}')")
        check(sorted(run(f'SELECT {key} FROM {table}'))==sorted(values),'seed '+table)
    event('schema and synthetic seed verified')
