from PIL import Image, ImageDraw, ImageFilter, ImageOps
import numpy as np, random, math, json, csv, hashlib
from pathlib import Path
from math import sin,cos,exp,pi
root=Path(__file__).resolve().parent.parent
a=root/'BreezeArt'; r=root/'BreezeLab/Assets/Resources'
out=a/'Parts';out.mkdir(exist_ok=True)
rng=random.Random(51); R=rng.randint; pick=rng.choice
sizes={}; rects=[]
def save(im,name,sp=True):
 im.save(r/(name+'.bytes'),format='PNG',compress_level=2)
 if sp:
  im.save(out/(name+'.png'))
  sizes[name]=im.size
def parts(file,cols,rows,names):
 im=Image.open(a/(file+'.png')).convert('RGBA')
 for i,n in enumerate(names.split()):
  row,j=divmod(i,len(cols)-1)
  bbox=cols[j],rows[row],cols[j+1],rows[row+1]
  if file=='River' and n=='Cascade':bbox=(935,296,1774,618)
  if file=='River' and n=='Stair':bbox=(935,0,1774,289)
  x=im.crop(bbox)
  box=x.getchannel('A').point(lambda z:255 if z>46 else 0).getbbox()
  x=x.crop(box)
  save(x,n)
  rects.append([file,n,bbox,box,x.size])
  if n in ['Dojo','Clinic','Mill','Home']:
   cut=int({'Dojo':.566,'Clinic':.565,'Mill':.41,'Home':.47}[n]*x.height)
   save(x.crop((0,0,x.width,cut)),n+'Roof')
   save(x.crop((0,cut,x.width,x.height)),n+'Wall')
parts('Homes',[0,575,1026,1536],[0,562,1024],'Dojo Clinic Home Mill Fruit Tea')
parts('Nature',[0,433,862,1315],[0,398,765,1196],'Oak Bamboo Pine Willow Rock Azalea Bush Reeds Cherry')
parts('River',[0,897,1774],[0,303,580,887],'Bridge Stair Bluff Cascade Wheel Fence')
parts('Life',[0,365,724,1086,1448],[0,369,714,1086],'Elder Healer Hawker Student Cart Lantern Dummy Herb Crate Flag Sign Heron')
(a/'parts.json').write_text(json.dumps(rects,indent=1))
W,H=4096,2432
rows=np.arange(H)
def stream(y):return 2310+round(66*sin((y-1130)/244.)+42*sin((y+87)/169.))
def bank(y):return 133+round(11*sin(y*.017)+10*cos(y*.041)+11*sin(y*.032)+25*cos(y*.009))
# Predetermined crossings are kept clear of the terrain and decorative collision.
bridges=[(stream(y),y) for y in (1360,2020)]
stairs=[(1232,963),(3320,963),(1160,1660),(3480,1660)]
roads=Image.new('L',(W,H)); ink=ImageDraw.Draw(roads)
def route(points,width):
 ink.line(points,fill=255,width=width,joint='curve')
 for x,y in points:
  h=width//2-1
  ink.ellipse((x-h,y-h,x+h,y+h),255)
route([(245,1392),(534,1341),(800,1378),(1131,1346),(1475,1365),(1796,1340),(2100,1360),(2673,1360),(2920,1334),(3260,1340),(3500,1390),(3890,1345)],145)
route([(176,1982),(440,1934),(800,2020),(1230,2009),(1544,2085),(1940,1986),(2125,2020),(2510,2020),(2790,1960),(3030,2055),(3519,2000),(3950,2100)],139)
route([(1180,2300),(1204,2060),(1160,1800),(1160,1570),(1198,1381),(1232,1170),(1232,817),(1245,535)],158)
route([(3480,2225),(3502,1940),(3480,1740),(3480,1490),(3350,1285),(3320,1100),(3320,792),(3130,666),(2725,676)],137)
route([(552,1370),(666,1180),(960,1160),(1198,1330),(1530,1197),(1840,1220),(1950,1362)],76)
route([(2805,1395),(2930,1190),(3250,1165),(3320,1200)],84)
route([(423,1992),(611,1856),(951,1870),(1190,1980),(1644,1870),(1980,1968)],73)
route([(2682,2040),(2870,2180),(3180,2160),(3490,2030),(3770,1880)],74)
route([(320,656),(657,714),(967,647),(1220,664),(1585,722),(1860,630),(2020,480)],116)
route([(2610,534),(2680,555),(2744,697),(3040,754),(3310,666),(3790,697)],97)
route([(3020,720),(3047,514),(3429,457),(3660,703)],70)
route([(1600,1310),(1650,1490),(1990,1490),(2060,1394)],75)
rr=np.array(roads)
ground=Image.open(a/'Ground.png').convert('RGB')
N=np.random.default_rng(12)
def noise(w,h):
 return np.asarray(Image.fromarray(N.integers(0,256,(h,w),dtype=np.uint8)).resize((W,H),Image.Resampling.BICUBIC),dtype=np.float32)/127.5-1
coarse=noise(32,22)
patch=noise(18,12)
shade=noise(61,36)
fine=noise(308,183)
xf=noise(90,68)*14+fine*5
yf=noise(82,63)*14+noise(390,230)*6
tiles=[]
for j in range(4):
 x=(j%2)*627+12;y=(j//2)*627+12
 sz=[390,364,490,464][j]
 orig=ground.crop((x,y,x+603,y+603)).resize((sz,sz),Image.Resampling.LANCZOS)
 im=np.array(orig)
 tiles.append(np.concatenate([np.concatenate([im,im[:,::-1]],axis=1),np.concatenate([im[::-1],im[::-1,::-1]],axis=1)],axis=0))
field=np.zeros((H,W,3),dtype=np.uint8)
river=np.zeros((H,W),dtype=np.uint8)
roadblur=np.asarray(roads.filter(ImageFilter.GaussianBlur(11)))
for yy in range(0,H,128):
 s=slice(yy,yy+128);y,x=np.mgrid[yy:yy+128,:W]
 jitterx=xf[s].astype(int);jittery=yf[s].astype(int)
 def tex(i,warp):
  t=tiles[i];return t[(y+jittery*warp)%len(t),(x+jitterx*warp)%len(t)].astype(np.float32)
 def mix(a,b,f):
  f=np.clip(f,0,1)[:,:,None];return a*(1-f)+b*f
 def patches(i):
  texmap=tiles[i]
  mixmap=np.clip(.5+1.75*coarse[s]+.54*fine[s],0,1)
  aa=texmap[(y)%len(texmap),(x+y//12)%len(texmap)].astype(np.float32)
  bb=texmap[(y+157+x//16)%len(texmap),(x+109-y//21)%len(texmap)].astype(np.float32)
  return mix(aa,bb,mixmap)
 # Blend grass, warm walking lanes and shadow over broad bands of terrain.
 meadow=patch[s]*.65+shade[s]*.23+coarse[s]*.12
 grassbase=mix(np.array([115.,151.,73.]),np.array([174.,185.,84.]),.54+meadow)
 dirtbase=mix(np.array([187.,142.,90.]),np.array([224.,193.,135.]),.5+meadow)
 g=mix(grassbase,patches(0)*[.69,.72,.69]+[28,42,18],.52+shade[s]*.12)
 dirt=mix(dirtbase,patches(1)*[1.02,1.06,1.10],.47+shade[s]*.15)
 f=roadblur[(y+jittery).clip(0,H-1),(x+jitterx).clip(0,W-1)].astype(np.float32)/255
 f=np.clip(f*1.28-.18+fine[s]*.095+coarse[s]*.24,0,1)
 stone=np.maximum(np.maximum(abs(x-1232)-381,abs(y-635)-221)*-1,np.maximum(abs(x-1232)-102,abs(y-812)-200)*-1)
 base=mix(mix(g,dirt,f),tex(2,0)*[.93,.99,1.08],(stone+yf[s]*1.45+fine[s]*6+shade[s]*13)/23+.5)
 dx=x-np.array([stream(k) for k in range(yy,yy+128)])[:,None]
 shore=abs(dx)-np.array([bank(k) for k in range(yy,yy+128)])[:,None]+jitterx*.5
 water=patches(3)*[.81,1.01,1.07]+[16,17,19]
 water=mix(water,np.array([64,199,174]),(shore+114)/195)
 base=mix(base,tex(2,1)*[.72,.77,.81],(26-shore)/18)
 base=mix(base,water,-shore/9)
 base=mix(base,np.array([192,244,217]),np.maximum(0,1-abs(shore+7)*.32)*.71)
 river[s]=np.where(shore<3,255,0)
 val=1+coarse[s]*.075+fine[s]*.010+shade[s]*.041
 base*=val[:,:,None]
 field[s]=base.clip(0,255).astype('uint8')
# River coverage for the runtime current shader. Geometry and texture masks share the bank.
flow=river.copy()
assert .03<(flow>0).mean()<.12
save(Image.fromarray(flow).resize((1024,608),Image.Resampling.BILINEAR),'WaterMask',False)
im=Image.fromarray(field)
for j in range(3):
 for i in range(4):
  save(im.crop((i*1024,j*832,(i+1)*1024,min(H,(j+1)*832))),f'Land{i}{j}',False)
im.resize((1024,608)).save(a/'GroundPlan.png')
# Place anchored sprites. Logical y grows south, feet are at the base.
items=[]
solid=np.zeros_like(rr);solid[river>0]=1
def place(tag,x,y,h,w=0,rx=0,ry=0,z=0,flip=False):
 if not w:w=round(h*sizes[tag][0]/sizes[tag][1])
 items.append([tag,x,y,w,h,z or y,int(flip)])
 if rx:
  cy=y-ry+3
  x0,x1=max(0,x-rx),min(W,x+rx+1);y0,y1=max(0,cy-ry),min(H,cy+ry+1)
  if x0<x1 and y0<y1:
   yy,xx=np.mgrid[y0:y1,x0:x1];mask=((xx-x)/rx)**(4 if rx>=50 else 2)+((yy-cy)/ry)**(4 if rx>=50 else 2)<=1
   solid[y0:y1,x0:x1][mask]=1
# Nonuniform stone courses use the same heightfield for walkability, art and edge props.
profiles=[]
def cliffs(y,stair1,stair2):
 cx=stream(y)
 controls = ([(0,40),(220,87),(372,22),(628,-49),(844,-65),(970,3),(1170,0),(1376,0),(1512,43),(1690,-16),(1810,-62),(2040,-16),(2224,0),(2450,8),(2662,-45),(2801,-49),(3008,36),(3108,38),(3195,0),(3450,0),(3580,-63),(3760,-57),(3958,48),(4096,13)] if y<1200 else
 [(0,-51),(268,-84),(508,20),(690,59),(850,7),(921,-29),(1043,0),(1281,0),(1392,-41),(1575,-21),(1756,60),(1868,59),(2037,11),(2190,0),(2535,0),(2697,39),(2902,69),(3080,-26),(3263,-39),(3360,0),(3622,0),(3789,73),(4038,-16),(4096,-50)])
 def relief(x):
  for (ax,ay),(bx,by) in zip(controls,controls[1:]):
   if ax<=x<=bx:
    u=(x-ax)/(bx-ax)
    n=sin(x*.021+y)*8+sin(x*.041)*3.1+sin(x*.0061)*5.9
    edge=max(0,min(1,(abs(x-stair1)-118)/80,(abs(x-stair2)-118)/80,(abs(x-cx)-175)/130))
    return round(edge*(ay+(by-ay)*u*u*(3-2*u)+n))
  return 0
 h=[relief(x) for x in range(W)]
 profiles.append(h)
 for x,d in enumerate(h):
  solid[y+d-56:y+d+68,x]=1
 for start,end in [(-38,stair1-118),(stair1+118,cx-142),(cx+142,stair2-118),(stair2+118,W+38)]:
  n=max(1,round((end-start)/458));span=(end-start)/n
  for i in range(n):
   x=round(start+(i+.5)*span)
   place('Bluff',x,y+79,181,round(span)+34,0,0,20,i%2)
  sx=start+R(25,90)
  while sx<end-20:
   base=y+relief(sx)
   if R(0,4)!=1:
    place(pick(['Bush','Bush','Rock','Azalea']),sx,base+R(92,106),R(44,80),0,0,0,35,R(0,1))
    for j in range(R(2,5)):
     dx=sx+R(-60,58)
     place(pick(['Bush','Bush','Rock','Reeds']),dx,y+relief(dx)+R(79,113),R(18,41),0,0,0,38,R(0,1))
   if R(0,3):
    place(pick(['Bush','Azalea','Bush','Reeds']),sx,base-R(38,57),R(29,67),0,0,0,48,R(0,1))
   sx+=R(117,215)
 for x in (stair1,stair2):
  place('Stair',x,y+83,161,266,0,0,56)
  solid[y-72:y+84,x-100:x+101]=0
  for dx in [-156,156]:
   place('Lantern',x+dx,y+106,94,0,5,5)
   side=1 if dx>0 else -1
   place('Reeds',x+dx+side*44,y+87,R(47,66),0,0,0,52)
   place('Rock',x+dx+side*25,y+104,R(23,33),0,0,0,53)
   place('Bush',x+dx-side*18,y+86,25,0,0,0,54)
 place('Cascade',cx,y+124,248,447,0,0,57)
cliffs(963,1232,3320);cliffs(1660,1160,3480)
(r/'Banks.csv').write_text('\n'.join(','.join(map(str,p)) for p in profiles),encoding='utf-8')
for x,y in bridges:
 place('Bridge',x,y+143,244,482,0,0,70)
 solid[y-33:y+34,x-245:x+246]=0
# Outer reach and water source
place('Cascade',stream(342),498,329,544,0,0,46)
for sx in range(-25,4200,518):
 if abs(sx-stream(240))>230:place('Bluff',sx,248,198,555,0,0,30,R(0,1))
solid[:249,:]=1;solid[0:421,stream(385)-150:stream(385)+150]=1
solid[:,:114]=1;solid[:,W-114:]=1;solid[H-113:,:]=1
wheelX=stream(571)+136
place('Wheel',wheelX,681,226,233,72,70)
place('Reeds',2460,686,67)
place('Rock',2497,648,48)
place('Mill',2644,555,243,327,136,48)
place('Crate',2837,560,66);place('Fence',2862,762,57,193,88,7)
place('Willow',2693,854,178,0,10,9)
place('Dojo',1232,553,363,456,184,57)
for x in [914,1555]:
 place('Flag',x,558,166,0,9,7)
 place('Lantern',x,742,91,0,5,6)
for x in [986,1066,1452]:place('Dummy',x,665,82,0,11,7)
for x in [877,1022,1441,1586]:place('Fence',x,849,52,162,73,8)
for x in [823,1645]:
 for y in [479,548,765,827]:place('Bush',x,y,46)
 place('Rock',x,799,56)
place('Student',1356,729,65)
place('Sign',1366,845,67)
place('Home',536,1258,252,323,119,42)
place('Home',837,1173,228,289,105,40,0,True)
place('Crate',374,1265,79)
place('Fruit',1543,1253,154,183,81,23)
place('Tea',1778,1236,149,184,80,23)
place('Cart',1497,1488,95,131,45,13)
place('Hawker',1673,1274,64)
place('Elder',2010,1347,67)
place('Lantern',1903,1240,102,0,4,5)
place('Sign',2089,1470,72)
place('Crate',1653,1221,52)
place('Herb',1876,1474,44)
place('Clinic',3144,1210,262,315,121,42)
place('Healer',3043,1331,64)
place('Cart',2852,1227,113,152,56,17)
place('Crate',2946,1259,69)
place('Herb',2904,1281,47)
place('Home',3731,1219,238,302,116,41,0,True)
place('Cart',3611,1493,93,120,48,12)
place('Home',3662,575,235,300,110,39)
place('Lantern',3399,615,104,0,6,5)
for x,y in [(1740,1532),(1936,1532),(600,1517),(796,1517),(3820,1530),(3624,1530),(2812,1538),(3008,1538),(718,2190),(3155,2260),(3351,2260),(914,2190)]:
 place('Fence',x,y,58,206,94,7)
for x,y in [(873,2013),(1332,2158),(1634,1933),(1944,2090),(2428,2123),(2788,1855),(3784,2028),(371,1513),(3875,1263),(1647,697)]:
 place('Herb',x,y,51)
place('Cart',830,1895,106,145,54,17,0,True)
place('Sign',1055,1980,72)
place('Crate',947,1907,60)
place('Lantern',1315,1898,97,0,5,6)
place('Lantern',966,2110,94,0,5,6)
place('Student',2552,2090,65)
place('Fruit',3152,1902,141,0,72,22)
place('Hawker',3253,1918,66)
place('Fence',3098,1940,47,156,68,6)
# Landmarks and large trees
for n,x,y,h in [('Cherry',764,803,256),('Pine',1780,601,290),('Pine',434,629,305),('Oak',991,1499,239),('Cherry',1342,1251,221),('Willow',2110,1236,258),('Willow',2686,1540,167),('Oak',3320,1519,231),('Pine',2752,1218,194),('Cherry',3535,1191,209),('Oak',754,2174,261),('Pine',1470,1881,212),('Willow',2018,1930,222),('Cherry',2579,1933,224),('Oak',2973,2223,241),('Pine',3856,2017,225),('Cherry',3140,563,186),('Oak',1924,798,196)]:
 place(n,x,y,h,0,15,9)
for x,y in [(230,1085),(406,1490),(1059,1169),(1872,1097),(1930,1516),(3634,680),(3365,515),(2956,508),(3730,1895),(620,1955),(1507,2210),(2672,2134),(284,1958),(506,603),(330,784)]:
 place('Bamboo',x,y,155,0,14,10)
# Thick wooded boundary
for row in range(2):
 for x in range(-40,W+120,141):
  for y in (R(80,143)+112*row,H+R(180,228)-137*row):
   if abs(x-stream(y))<215:continue
   place(pick(['Oak','Pine','Bamboo','Oak']),x+R(-31,35),y,R(190,314),0,0,0,0,R(0,1))
for x in [14,W-14]:
 for y in range(135,H+225,140):
  place(pick(['Pine','Oak','Bamboo','Oak']),x+R(-48,48),y,R(190,302),0,0,0,0,R(0,1))
# Riverbank and foam
for side in [-1,1]:
 for y in range(300,H+1,41):
  x=stream(y)+side*(bank(y)+R(1,24))
  if min(abs(y-q) for q in [963,1660,1360,2020])<105 or side==1 and y<702:continue
  place(pick(['Reeds','Rock','Bush','Reeds']),x,y,R(38,90),0,0,0,0,R(0,1))
# Leave open lanes. Place grass in groups where moisture would collect.
for i in range(374):
 x=R(58,W-58);y=R(289,H-39)
 if solid[y,x] or rr[y,x] or (800<x<1660 and 374<y<871):continue
 if min(abs(y-a-b[x]) for a,b in zip([963,1660],profiles))<119:continue
 n=R(2,5)
 for j in range(n):
  u=x+R(-36,36);v=y+R(-18,18)
  if solid[v,u] or rr[v,u]:continue
  tag=pick(['Bush','Azalea','Bush','Reeds','Rock']) if j==0 else pick(['Bush','Reeds','Bush'])
  place(tag,u,v,R(31,52) if j==0 else R(14,29),0,0,0,72,R(0,1))
for x,y in [(1070,1971),(1353,2146),(861,2094),(756,1880),(1301,1885),(1456,1486),(1839,1473),(1830,1252),(2002,1241),(1996,1476),(3048,572),(2562,715),(3034,1246),(3497,699),(1043,821),(1440,815),(2024,1914)]:
 for i in range(5):
  place('Reeds' if i<3 else 'Bush',x+R(-36,36),y+R(-7,6),R(17,36),0,0,0,72,R(0,1))
# collision = 4 units per cell, used by both player and cursor.
walk=solid.reshape(H//4,4,W//4,4).max(axis=(1,3))
# Keep ground destinations on the same connected component as the entrance.
from collections import deque
seed=(1160//4,2034//4)
q=deque([seed])
assert not walk[seed[1],seed[0]]
walk[seed[1],seed[0]]=2
while q:
 x,y=q.popleft()
 for dx,dy in ((1,0),(-1,0),(0,1),(0,-1)):
  if not walk[y+dy,x+dx]:
   walk[y+dy,x+dx]=2
   q.append((x+dx,y+dy))
walk=(walk!=2).astype('uint8')
assert np.sum(walk==0)>250000
print('ground cells',int(np.count_nonzero(walk==0)))
(r/'Block.bytes').write_bytes(walk.tobytes())
(r/'Geography.csv').write_text('\n'.join(','.join(map(str,row)) for row in items),encoding='utf-8')
(a/'Placement.csv').write_bytes((r/'Geography.csv').read_bytes())
print('objects',len(items),'bridges',bridges,'mill',wheelX, 'river', [(y,stream(y)) for y in (342,963,1660)])
