using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public sealed partial class Village {
 class Item {
  public string id;public V p;public float w,h;public int role;
  public Item(string s,int x,int y,int width,int height,int r){id=s;p=Base+new V(x,y);w=width;h=height;role=r;}
 }
 readonly List<Item> props=new List<Item>();
 static readonly V Base=new V(1280,64);
 V Center=>full?Base+new V(768,1152):Base+new V(Clamp(cam.x-Base.x,640/z,1536-640/z),Clamp(cam.y-Base.y-137*(1-SmoothStep01((cam.y-Base.y-490)/680)),360/z,2304-360/z));
 static readonly V[] training={new V(394,1664),new V(522,1604),new V(1014,1604),new V(1142,1664),new V(394,1816),new V(1142,1816)};
 static readonly V[] guides={new V(547,453),new V(989,453),new V(932,1768)};
 bool Walk(float x,float y){
  float dx=Abs(x-768);
  foreach(V p in training)if(Abs(x-p.x)<26&&Abs(y-p.y)<16)return false;
  foreach(V p in guides)if(Abs(x-p.x)<23&&Abs(y-p.y)<17)return false;
  if(y>=335&&y<=430&&dx<100)return true;
  if(y>=416&&y<622&&dx<Min(622,449+(y-416)*1.65f,492+(622-y)*1.85f))return true;
  if(y>=610&&y<685&&dx<170)return true;
  if(y>=675&&y<872&&dx<163+(y-675)*.21f)return true;
  if(y>=865&&y<957&&dx<129)return true;
  if(y>=949&&y<1454&&dx<113+(y-949)*.077f)return true;
  if(y>=1444&&y<1552&&dx<154)return true;
  if(y<1546||y>=1962)return false;
  if(dx>475&&Abs(y-1593)<47)return false;
  if(dx>490&&Abs(y-1891)<49)return false;
  return dx*dx/(628*628)+(y-1740)*(y-1740)/(227*227)<1;
 }
 void World(){
  mask=new byte[1024*608];
  for(int i=0;i<mask.Length;i++)mask[i]=(byte)(Walk(i%1024*4+2-Base.x,i/1024*4+2-Base.y)?0:1);
  IndexRoads();
  foreach(V p in guides)props.Add(new Item("NPC",(int)p.x,(int)p.y,45,64,2));
  foreach(V p in training)props.Add(new Item("Wood",(int)p.x,(int)p.y,38,73,4));
  props.Add(new Item("Player",768,528,45,64,3));
  props.Add(new Item("Pine",96,423,181,181,0));
  props.Add(new Item("Pink",1438,433,174,174,0));
  props.Add(new Item("Pink",308,925,180,180,0));
  props.Add(new Item("Pine",1229,940,220,220,0));
  props.Add(new Item("Pine",198,1480,214,214,0));
  props.Add(new Item("Pink",1342,1467,201,201,0));
  props.Add(new Item("Pink",318,2011,194,194,0));
  props.Add(new Item("Pine",1240,2026,225,225,0));
  var map=Load("Valley");var pixels=map.GetPixels32();
  if(map.width!=1024||map.height!=1536)throw new System.Exception("Valley size");
  for(int n=0;n<pixels.Length;n++){
   float x=n%1024*1.5f,y=(1535-n/1024)*1.5f;
   Color c=pixels[n];
   float far=(1-SmoothStep01((y-70)/350f))*SmoothStep01((Abs(x-768)-330)/250f);
   far=Max(far,SmoothStep01((y-1980)/270));
   float stone=SmoothStep01((y-335)/110f)*SmoothStep01((c.r-c.b-.035f)*7)*SmoothStep01((c.g-.38f)*4);
   float tone=c.r*.28f+c.g*.57f+c.b*.15f;
   Color muted=Color.Lerp(c,new Color(tone,tone,tone),.07f+.18f*stone+.22f*far);
   Color a=Color.Lerp(muted*(.982f-.093f*stone),new Color(.61f,.73f,.805f),far*.31f);
   a.a=1;pixels[n]=a;
  }
  map.SetPixels32(pixels);map.Apply(false,true);tex["Map"]=map;
  var atlas=Load("Wind");var src=atlas.GetPixels32();
  for(int r=0;r<2;r++)for(int k=0;k<3;k++){
   string name=(r==0?"Pine":"Pink")+k;
   var a=new Texture2D(512,512,TextureFormat.RGBA32,true);
   var dst=new Color32[512*512];
   for(int y=0;y<512;y++)for(int x=0;x<512;x++){
    int i=(1023-r*512-y)*1536+x;
    Color32 c=src[i];Color32 alt=src[i+k*512];
    float lockRoot=1-SmoothStep01((y-239)/55f);
    if(Abs(x-256)<45&&y>210)lockRoot*=Clamp01((Abs(x-256)-20)/25f);
    Color32 p=lockRoot>.5f?alt:c;
    p.a=(byte)Clamp((p.a-28)*1.15f,0,255);
    dst[(511-y)*512+x]=p;
   }
   a.SetPixels32(dst);a.Apply();tex[name]=a;
   if(qa)System.IO.File.WriteAllBytes(folder+name+".png",a.EncodeToPNG());
  }
  Destroy(atlas);
 }
 float SmoothStep01(float t)=>SmoothStep(0,1,t);
 int Frame(float offset){
  int k=FloorToInt(time*3.1f+offset)%4;return k==3?2:k==1?1:0;
 }
 void RenderStep(float dt){
  foreach(var it in props)if(it.role==3)it.p=hero;
  props.Sort((a,b)=>a.p.y==b.p.y?a.p.x.CompareTo(b.p.x):a.p.y.CompareTo(b.p.y));
 }
 void Petals(V center,bool pink,float seed){
  for(int i=0;i<15;i++){
   float t=Repeat(time*(.34f+.035f*(i%4))+i*.618f+seed,1);
   float phase=i*7.51f+time*3;
   float x=(i%5-2)*24+68*t+Sin(phase)*12;
   float y=-114+13*(i%3)+92*t+6*Sin(phase*.71f);
   Color c=pink?new Color(1,.72f,.8f):new Color(.77f,.86f,.33f);
   float f=SmoothStep01(t*7)*SmoothStep01((1-t)*6);
   c.a=f;
   float xx=Round(center.x+x*z),yy=Round(center.y+y*z);
   Box(xx,yy+z,5*z,3*z,new Color(.29f,.18f,.14f,f*.58f));
   Box(xx,yy,Round((4+Sin(phase))*z),Max(1,Round(3*z)),c);
   Box(xx+2*z,yy-z,2*z,2*z,new Color(1,.95f,.79f,f));
  }
 }
 void Cascade(float x,float y,float width,float height,float seed){
  V top=Pos(Base+new V(x,y));
  float flow=life?time*.88f+.07f*Sin(1.6f*time+seed*7):time;
  for(int j=0;j<9;j++){
   float t=Repeat(flow*(.95f+.16f*(j%3))+j*.37f+seed,1);
   float d=(.21f*t+.79f*t*t)*height;
   for(int i=0;i<8;i++){
    float a=d-height*i*.042f;
    if(a<0||a>=height)continue;
    float fade=Sin(PI*a/height);
    float mid=top.x+((j+.48f)*width/9+Sin(6*time+j+i*.3f)*1.45f)*z;
    float w=Max(1,Round(z*width/9*(1.15f-.11f*i)));
    Color c=i<=1?new Color(1,1,.99f,.93f*fade):new Color(.03f,.52f,.79f,.59f*fade);
    Box(Round(mid-w*.5f),Round(top.y+a*z),w,Max(1,Round(.043f*height*z)),c);
   }
  }
  for(int j=0;j<31;j++){
   float f=Repeat(j*.618f+seed,1);
   float t=Repeat(flow*(.85f+f*.65f)+j*.413f,1);
   float length=height*(.05f+.13f*f);
   float w=Sin(PI*t);
   Box(Round(top.x+(f*width+1.1f*Sin(j+time*3))*z),Round(top.y+t*(height-length)*z),Max(1,Round(z*(j%3==0?3:1))),Round(length*z),new Color(.83f,.97f,1,.86f*w));
  }
  if(height>100)for(int j=0;j<20;j++){
   float t=Repeat(flow*1.6f+j*.147f,1);
   float u=Sin(j*4.71f+.9f);
   float px=top.x+width*z*(.5f+u*(.36f+.49f*t));
   float py=top.y+(height+5-71*t*(1-t)+6*t)*z;
   Box(Round(px),Round(py),4*z,4*z,new Color(.95f,1,1,.85f*(1-t)));
  }
  for(int j=0;j<11;j++){
   float t=Repeat(flow*.85f+j*.38f,1);
   float v=(j*.71f+seed)%1;
   Box(top.x+((v-.5f)*width*1.56f+width*.5f-8*t)*z,top.y+(height+3+22*t+5*Sin(j))*z,(6+16*t)*z,Max(1,2*z),new Color(.83f,.97f,1,(1-t)*.73f));
  }
 }
}
