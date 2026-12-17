using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public sealed partial class Village {
 const int W=4096,H=2432, nx=W/16, ny=H/16;
 byte[] mask;
 bool Flying=>form==1||form==2;
 bool Ground(V p)=>p.x>=0&&p.x<W&&p.y>=0&&p.y<H&&mask[(int)p.x/4+(int)p.y/4*(W/4)]==0;
 bool Valid(V p)=>p.x>=112&&p.x<W-112&&p.y>=195&&p.y<H-112&&(Flying||Ground(p));
 bool Clear(V a,V b){
  if(!Valid(b))return false;
  if(Flying)return true;
  // Supercover DDA checks every crossed cell, including both sides of an exact corner.
  int x=(int)a.x/4,y=(int)a.y/4,ex=(int)b.x/4,ey=(int)b.y/4;
  int sx=ex>x?1:-1,sy=ey>y?1:-1;
  double dx=System.Math.Abs((double)b.x-a.x),dy=System.Math.Abs((double)b.y-a.y);
  double tx=(sx==1?(x+1)*4-a.x:a.x-x*4)*dy;
  double ty=(sy==1?(y+1)*4-a.y:a.y-y*4)*dx;
  while(x!=ex||y!=ey){
   bool stepX=x!=ex&&(y==ey||tx<=ty);
   bool stepY=y!=ey&&(x==ex||ty<=tx);
   if(stepX&&stepY&&(mask[y*1024+x+sx]!=0||mask[(y+sy)*1024+x]!=0))return false;
   if(stepX){x+=sx;tx+=4*dy;}
   if(stepY){y+=sy;ty+=4*dx;}
   if(mask[y*1024+x]!=0)return false;
  }
  return true;
 }
 V velocity,camVelocity,origin;
 float progressed;
 float zoomGoal,walkBlend;
 int facing=1,heading;
 readonly List<V> path=new List<V>();
 int waypoint;
 readonly float[] cost=new float[nx*ny];
 readonly int[] from=new int[nx*ny];
 // Indexed binary heap, one entry at most per road cell.
 readonly int[] heap=new int[nx*ny+1],indexInHeap=new int[nx*ny],seen=new int[nx*ny];
 readonly float[] priority=new float[nx*ny];
 int generation,count;
 void SetHeap(int i,int v){heap[i]=v;indexInHeap[v]=i;}
 void QueueCell(int v,float score){
  int i=seen[v]==generation?indexInHeap[v]:++count;
  seen[v]=generation;priority[v]=score;
  while(i>1&&priority[heap[i/2]]>score){SetHeap(i,heap[i/2]);i/=2;}
  SetHeap(i,v);
 }
 int Pop(){
  int v=heap[1],tail=heap[count--];indexInHeap[v]=-1;
  if(count==0)return v;
  int i=1;
  while(i*2<=count){
   int child=i*2;
   if(child<count&&priority[heap[child+1]]<priority[heap[child]])child++;
   if(priority[tail]<=priority[heap[child]])break;
   SetHeap(i,heap[child]);i=child;
  }
  SetHeap(i,tail);return v;
 }
 readonly List<V> reverse=new List<V>();
 V Cell(int i)=>new V((i%nx)*16+8,i/nx*16+8);
 readonly int[] roads=new int[nx*ny];
 readonly bool[] linked=new bool[nx*ny];
 void IndexRoads(){
  int seed=2034/16*nx+1160/16;
  var queue=new Queue<int>();linked[seed]=true;queue.Enqueue(seed);
  while(queue.Count>0){
   int u=queue.Dequeue();
   for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++){
    if(i==0&&j==0)continue;
    int v=u+j*nx+i;
    if(!Clear(Cell(u),Cell(v)))continue;
    roads[u]|=1<<((j+1)*3+i+1);
    if(!linked[v]){queue.Enqueue(v);linked[v]=true;}
   }
  }
 }
 readonly List<V> startLink=new List<V>(),endLink=new List<V>();
 readonly int[] steps={1,-1,1024,-1024};
 V Micro(int index)=>new V((index%1024)*4+2,(index/1024)*4+2);
 int Connect(V p,List<V> link){
  link.Clear();int u=Near(p);
  if(u>=0)return u;
  int s=(int)p.y/4*1024+(int)p.x/4;
  var trace=new Dictionary<int,int>();var queue=new Queue<int>();
  trace[s]=-1;queue.Enqueue(s);
  while(queue.Count>0){
   int a=queue.Dequeue();
   u=Near(Micro(a));
   if(u>=0){
    while(a>=0){link.Add(Micro(a));a=trace[a];}
    return u;
   }
   foreach(int step in steps){
    int k=a+step;if(mask[k]!=0||trace.ContainsKey(k))continue;
    trace[k]=a;queue.Enqueue(k);
   }
  }
  return -1;
 }
 int Near(V p){
  int center=Clamp((int)p.y/16,0,ny-1)*nx+Clamp((int)p.x/16,0,nx-1),best=-1;
  float distance=1e9f;
  for(int j=-2;j<=2;j++)for(int i=-2;i<=2;i++){
   int u=center+j*nx+i;if(u<0||u>=from.Length||!linked[u])continue;
   V c=Cell(u);float d=(c-p).sqrMagnitude;
   if(d<distance&&Clear(p,c)){best=u;distance=d;}
  }
  return best;
 }
 void Route(V goal){
  travel=false;path.Clear();waypoint=0;origin=hero;progressed=0;
  if(!Valid(goal)){
   V best=goal;float score=1e9f;
   for(int r=4;r<=340&&score>r;r+=4)for(int i=0;i<64;i++){
    V q=goal+r*new V(Cos(i*PI/32),Sin(i*PI/32));
    if(!Valid(q))continue;
    float s=r+D(hero,q)*.003f;
    if(s<score){best=q;score=s;}
   }
   if(!Valid(best))return;
   goal=best;
  }
  target=goal;
  if(Clear(hero,goal)){path.Add(goal);travel=true;return;}
  int start=Connect(hero,startLink),end=Connect(goal,endLink);
  if(start<0||end<0)return;
  generation++;count=0;cost[start]=0;QueueCell(start,0);
  while(count>0){
   int u=Pop();
   if(u==end){
    reverse.Clear();reverse.Add(goal);for(int z=endLink.Count-1;z>=0;z--)reverse.Add(endLink[z]);
    for(int i=end;i!=start;i=from[i])reverse.Add(Cell(i));
    reverse.Add(Cell(start));reverse.AddRange(startLink);
    V at=hero;
    for(int j=reverse.Count-1;j>=0;){
     int b=j;
     while(b>0&&Clear(at,reverse[b-1]))b--;
     at=reverse[b];path.Add(at);j=b-1;
    }
    travel=true;return;
   }

   for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++){
    if((roads[u]&(1<<((j+1)*3+i+1)))==0)continue;
    int k=u+j*nx+i;if(k<0||k>=cost.Length)continue;
    float value=cost[u]+(i*j==0?16:22.6274f);
    if(seen[k]==generation&&(indexInHeap[k]<0||value+.001f>=cost[k]))continue;
    V q=Cell(k);
    float h=D(q,goal)*1.08f;
    cost[k]=value;from[k]=u;QueueCell(k,value+h);
   }
  }
 }
 void Drive(float dt,V input){
  if(input.sqrMagnitude>.001f)travel=false;
  if(travel){
   if(waypoint>=path.Count){travel=false;velocity=V.zero;}
   else input=(path[waypoint]-hero).normalized;
  }
  Tick(dt,V.ClampMagnitude(input,1));
 }
 static bool Foot(V a,V b,float x,float y){V d=a-b;return d.x*d.x/(x*x)+d.y*d.y/(y*y)<1;}
 void Step(V dir,float length){
  int n=Max(1,CeilToInt(length/1.4f));
  V m=dir*(length/n);
  for(int i=0;i<n;i++){
   if(Clear(hero,hero+m)){hero+=m;continue;}
   V side=new V(-dir.y,dir.x);
   bool shifted=false;
   // Restrict assistance to nearby corners with a clear exit ahead.
   if(!travel&&blink<=0){
    for(int s=2;s<=14&&!shifted;s+=2)for(int sign=-1;sign<=1;sign+=2){
     V offset=side*(s*sign);V p=hero+offset;
     if(!Clear(hero,p)||!Clear(p,p+dir*7))continue;
     V slide=hero+side*(sign*length/n);
     if(Clear(hero,slide)){hero=slide;shifted=true;break;}
    }
   }
   if(shifted)continue;
   V dx=new V(m.x,0),dy=new V(0,m.y);
   if(Valid(hero+dx))hero+=dx;
   if(Valid(hero+dy))hero+=dy;
  }
 }
 void MoveHero(float dt,V dir){
  if(blink>0){travel=false;velocity=V.zero;Step(face,dt*705);return;}
  float speed=form==0?155:form==1?254:form==2?295:228;
  if(travel){
   velocity=V.zero;float remaining=speed*dt;
   while(remaining>0&&waypoint<path.Count){
    V delta=path[waypoint]-origin;float length=delta.magnitude;
    float len=Max(0,length-progressed);
    if(len>.01f)face=delta.normalized;
    float advance=Min(remaining,len);
    progressed+=advance;
    V next=advance>=len?path[waypoint]:V.Lerp(origin,path[waypoint],progressed/length);
    if(!Valid(next)){travel=false;break;}
    hero=next;remaining-=advance;
    if(advance>=len){waypoint++;origin=hero;progressed=0;}
   }
   if(waypoint>=path.Count)travel=false;
   return;
  }
  velocity=V.MoveTowards(velocity,dir*speed,dt*speed*(dir.sqrMagnitude>0?19:32));
  if(dir.sqrMagnitude>.001f)face=dir.normalized;
  if(velocity.sqrMagnitude>.001f){
   V before=hero;Step(velocity.normalized,velocity.magnitude*dt);
   if(Abs(hero.x-before.x)<.0001f)velocity.x=0;
   if(Abs(hero.y-before.y)<.0001f)velocity.y=0;
  }
 }

 V ClampCam(V p)=>new V(Clamp(p.x,640/zoom,W-640/zoom),Clamp(p.y,360/zoom,H-360/zoom));
 void Tick(float dt,V dir){
  time+=dt;blink-=dt;dash-=dt;message-=dt;swipe-=dt;ring-=dt;
  zoom=Lerp(zoom,zoomGoal,1-Exp(-10*dt));
  if(Abs(zoom-zoomGoal)<.001f)zoom=zoomGoal;

  V prev=hero;MoveHero(dt,dir);
  float distance=D(prev,hero);
  walking=distance>.01f;
  if(walking){
   phase+=distance/14f;
   if(Abs(face.x)>.25f)facing=face.x<0?-1:1;
   if(Abs(face.y)>.77f)heading=face.y>0?4:8;else if(Abs(face.y)<.74f)heading=0;
  }
  walkBlend=MoveTowards(walkBlend,walking?1:0,dt*14);
  alt=MoveTowards(alt,form==1?46:form==2?56:0,dt*134);
  alt=Min(alt,Max(0,hero.y-117));
  pet=V.Lerp(pet,hero+new V(facing>0?-38:38,11),1-Exp(-6*dt));
  trailClock+=dt;while(trailClock>=.017f){trailClock-=.017f;for(int i=17;i>0;i--)trail[i]=trail[i-1];trail[0]=hero;}
  cam=V.SmoothDamp(cam,ClampCam(hero-new V(0,37+alt*.62f)),ref camVelocity,.16f,1200,dt);

  cam=ClampCam(cam);
  RenderStep(dt);
 }
}
