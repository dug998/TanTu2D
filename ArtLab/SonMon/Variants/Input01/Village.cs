using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public sealed partial class Village:MonoBehaviour {
 readonly V[] trail=new V[18];
 V target,hero,cam,face=V.down,pet;
 float zoom=1,time,phase,alt,trailClock,dash,blink,message,swipe,ring;
 bool travel,walking,qa,mobile,full,dense,procession,original;
 int form;
 string folder;
 static float D(V a,V b)=>V.Distance(a,b);
 float ratio=>(mobile?.75f:1f)*Min(Screen.width/1280f,Screen.height/720f);
 V border=>new V((Screen.width-1280*ratio)/2,(Screen.height-720*ratio)/2);
 float z=>full?.3125f:zoom;
 V Pos(V p)=>new V(640,360)+(p-Center)*z;
 void Place(float x,float y){hero=new V(x,y);cam=ClampCam(hero-new V(0,37));camVelocity=velocity=V.zero;travel=false;RenderStep(0);}
 void Awake(){
  qa=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-sectQA")>=0;
  folder=System.IO.Path.GetFullPath(Application.dataPath+"/../../QA/");
  QualitySettings.vSyncCount=0;Application.targetFrameRate=60;
  Screen.SetResolution(1280,720,false);Screen.SetResolution(1280,720,false);zoomGoal=1;Art();World();Stage(0,1,false);
  if(qa)StartCoroutine(Proof());
 }
 void ActionAt(V p,ref V dir,bool tapped){
  if(p.x<0||p.y<0||p.x>=1280||p.y>=720)return;
  if(mobile&&D(p,new V(97,615))<=72){dir=V.ClampMagnitude((p-new V(97,615))/55,1);return;}
  if(!tapped||frameMap.Contains(p))return;
  if(talk>=0?new Rect(369,531,542,82).Contains(p):new Rect(16,55,334,38).Contains(p))return; if(Near()>=0&&(!mobile||Near()<3)&&useArea.Contains(p)){Use();return;}
  if(new Rect(1140,16,118,48).Contains(p)){mobile=!mobile;return;}
  if(mobile&&D(p,new V(1196,636))<=68){Strike();return;}
  if(mobile&&D(p,new V(1060,646))<=54){blink=.16f;return;}
  if(new Rect(16,16,190,36).Contains(p)||(!mobile&&(new Rect(16,652,242,50).Contains(p)||new Rect(1000,652,258,50).Contains(p))))return;
  Route(Center+(p-new V(640,360))/zoom);
 }
 bool ClosePanel(){
  if(full){full=false;return true;}
  if(talk>=0){talk=-1;return true;}
  return false;
 }
 void Update(){

  if(qa)return;
  if(Input.GetKeyDown(KeyCode.Escape)){if(!ClosePanel())Application.Quit();return;}
  if(Input.GetKeyDown(KeyCode.E))Use(); if(Input.GetKeyDown(KeyCode.H))Route(Base+new V(768,(hero.y-Base.y<895||(hero.y-Base.y<1510&&(chapter==1||chapter==2)))?1730:524));
  if(Input.GetKeyDown(KeyCode.Tab))mobile=!mobile;
  if(Input.GetKeyDown(KeyCode.M))full=!full;



  if(Input.GetKeyDown(KeyCode.R)){chapter=0;Stage(0,1,mobile);}
  if(!full&&Input.GetKeyDown(KeyCode.Space))Strike();
  if(Input.GetKeyDown(KeyCode.Q))blink=.16f;
  if(Input.GetKeyDown(KeyCode.F1))zoomGoal=0.84f;
  if(Input.GetKeyDown(KeyCode.F2))zoomGoal=1;
  if(Input.GetKeyDown(KeyCode.F3))zoomGoal=1.25f;
  if(!full)zoomGoal=Clamp(zoomGoal+Input.mouseScrollDelta.y*.25f,0.84f,1.25f);
  V dir=new V(Input.GetAxisRaw("Horizontal"),-Input.GetAxisRaw("Vertical"));
  if(!full){
   if(Input.touchCount==0&&Input.GetMouseButton(0))ActionAt((new V(Input.mousePosition.x,Screen.height-Input.mousePosition.y)-border)/ratio,ref dir,Input.GetMouseButtonDown(0));
   for(int i=0;i<Input.touchCount;i++){var t=Input.GetTouch(i);ActionAt((new V(t.position.x,Screen.height-t.position.y)-border)/ratio,ref dir,t.phase==TouchPhase.Began);}
  }
  Drive(Min(.05f,Time.deltaTime),dir);AdvanceUse(Time.deltaTime);
 }
 void Box(float x,float y,float w,float h,Color c){GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;}
 void Draw(string key,float x,float y,float w,float h){
  GUI.DrawTexture(new Rect(Round(x),Round(y),Round(x+w)-Round(x),Round(y+h)-Round(y)),tex[key]);
 }
 void Actor(Item it,V p){
  p=new V(Round(p.x),Round(p.y));
  bool me=it.role==3,npc=it.role==2;
  int d=me?(RoundToInt(Atan2(-face.x,face.y)*4/PI)+8)%8:npc?0:(int)it.w;
  var t=tex["Hero"+d];float w=t.width;
  float step=me?Sin(phase*PI*.5f)*walkBlend:procession&&!npc?Sin(time*9+it.p.y):0;
  float lift=Round(Abs(step)*2+Sin(time*3+it.p.x)*.68f);
  if(npc)lift=Round(1.16f*Sin(time*2.4f+it.p.x));
  float hit=me&&swipe>0?Sin(swipe*PI/.42f):0;
  if(me){
   for(int i=0;i<56;i++){
    float ang=i*PI/28;
    Box(Round(p.x+23*Cos(ang)*z),Round(p.y+7*Sin(ang)*z),Max(2,3*z),Max(1,2*z),new Color(.96f,.82f,.43f,.9f));
   }
   Box(p.x-5*z,p.y-77*z,10*z,4*z,new Color(1,.8f,.24f));
   Box(p.x-2*z,p.y-73*z,4*z,3*z,new Color(1,.8f,.24f));
  }
  GUI.color=me?Color.white:npc?new Color(1,.82f,.5f):new Color(.62f,.76f,.8f);
  void Part(float x,float y,float width,float height,float dx,float dy){
   GUI.DrawTextureWithTexCoords(new Rect(Round(p.x+(x-w/2+dx)*z),Round(p.y+(y-64+dy)*z),width*z,height*z),t,new Rect(x/w,1-(y+height)/64,width/w,height/64));
  }
  float half=Floor(w/2);
  Part(0,55,half,9,-step*2,-Max(0,step)*3);
  Part(half,55,w-half,9,step*2,Min(0,step)*3);
  Part(0,41,w,16,step,-lift);
  Part(0,0,w,42,hit*3-step*.7f,-lift);
  GUI.color=Color.white;
  if(hit>0)for(int i=0;i<24;i++){float angle=Atan2(face.y,face.x)+1.8f-swipe*8-i*.047f;Box(p.x+Cos(angle)*48*z,p.y-24*z+Sin(angle)*33*z,(2+i*.15f)*z,3*z,new Color(.7f,1,1,i/24f));}
 }

 void Paint(){
  V corner=Pos(Base);
  Draw("Map",corner.x,corner.y,1536*z,2304*z);
  Cascade(78,709,58,131,.21f);Cascade(1410,703,48,137,.78f);
  Cascade(235,111,33,61,.31f);Cascade(1358,105,28,59,.61f);
  Cascade(164,1044,70,104,.18f);Cascade(1306,1042,72,104,.64f);
  foreach(var it in props){
   V p=Pos(it.p);float w=(it.role==1?45:it.w)*z,h=it.h*z;
   if(p.x+w<0||p.x-w>1280||p.y<0||p.y-h>720)continue;
   if(it.role==0)Draw("Shade",p.x-w*.29f,p.y-10*z,w*.58f,21*z);
   else Draw("Shade",p.x-w*.48f,p.y-h*.095f,w*.96f,h*.18f);
  }
  foreach(var it in props){
   V p=Pos(it.p);float w=it.w*z,h=it.h*z;
   if(p.x+w<0||p.x-w>1280||p.y+h*.19f<0||p.y-h>720)continue;
   if(it.role==0){Draw(it.id+Frame(it.p.x*.015f),p.x-w/2,p.y-h*418/512,w,h);Petals(p,it.id=="Pink",it.p.x*.025f);continue;}
   if(it.role==4){Draw("Wood",p.x-w/2,p.y-h,w,h);continue;}
   if(it.role>0){Actor(it,p);continue;}

  }
  DrawForeground(corner);
 }
 // Restore only the near post silhouette in front of feet behind a parapet.
 void DrawForeground(V corner){
  V foot=(hero-Base)/1.5f;
  void Post(float x,float y){
   if(foot.y>y||foot.y<y-76||Abs(foot.x-x)>44)return;
   void Band(float top,float bottom,float radius){
    float l=Round(corner.x),t=Round(corner.y);
    float w=Round(corner.x+1536*z)-l,h=Round(corner.y+2304*z)-t;
    float x0=Round(l+(x-radius)*w/1024),x1=Round(l+(x+radius)*w/1024);
    float y0=Round(t+(y+top)*h/1536),y1=Round(t+(y+bottom)*h/1536);
    GUI.DrawTextureWithTexCoords(new Rect(x0,y0,x1-x0,y1-y0),tex["Map"],new Rect((x0-l)/w,1-(y1-t)/h,(x1-x0)/w,(y1-y0)/h));
   }
   Band(-77,-69,4);Band(-69,-63,15);Band(-63,-42,11);Band(-42,-36,14);Band(-36,-28,6);Band(-28,0,15);
  }
  Post(392,640);Post(632,640);Post(389,784);Post(635,784);Post(359,966);Post(665,966);
  Post(331,468);Post(693,468);Post(146,456);Post(878,456);
 }
}
