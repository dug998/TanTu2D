using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public sealed partial class Village:MonoBehaviour{
 readonly Dictionary<string,Texture2D> art=new Dictionary<string,Texture2D>();
 readonly Dictionary<string,UnityEngine.Sprite> sprites=new Dictionary<string,UnityEngine.Sprite>();
 readonly V[] trail=new V[18];
 V hero,cam,target,face=V.right,pet,stick;
 float zoom=1,time,phase,alt,trailClock,dash,blink,message,swipe,ring;
 bool travel,walking,help,qa,red,muted,mobile,hidden,full;
 int form,scale=1;
 string hint="";
 Font font;
 Texture2D circle,halo,rim;
 Camera lens;
 JadeSound sound;
 const string rootName="Tán Tu";
 Color gold=new Color(1,.855f,.54f),ink=new Color(.045f,.085f,.115f,.95f),mint=new Color(.55f,.98f,.8f);
 float ratio=>Min(Screen.width/1280f,Screen.height/720f);
 V border=>new V((Screen.width-1280*ratio)/2,(Screen.height-720*ratio)/2);
 V ScreenPoint(V p)=>new V(640,360)+(p-cam)*zoom;
 V Mouse()=>(new V(Input.mousePosition.x,Screen.height-Input.mousePosition.y)-border)/ratio;
 static float D(V a,V b)=>V.Distance(a,b);
 class Prop{
  public SpriteRenderer image,roof,shadow;
  public V anchor;
  public string kind;
  public float width,height,fade=1,localTime,pace=1;
  public bool tree,npc;
 }
 readonly List<Prop> dynamicProps=new List<Prop>();
 readonly List<Prop> people=new List<Prop>();
 SpriteRenderer player,buddy,shade,petShade,wheel;
 void Awake(){
  Application.targetFrameRate=60;QualitySettings.vSyncCount=1;
  lens=GetComponent<Camera>();lens.orthographic=true;
  var back=new GameObject("Letterbox").AddComponent<Camera>();
  back.depth=lens.depth-1;back.cullingMask=0;back.clearFlags=CameraClearFlags.SolidColor;back.backgroundColor=Color.black;
  font=Font.CreateDynamicFontFromOSFont(new[]{"Segoe UI","Arial"},24);
  mask=Resources.Load<TextAsset>("Block").bytes;
  foreach(var b in Resources.LoadAll<TextAsset>("")){
   if(b.name=="Block"||b.name=="Banks"||b.name=="Geography")continue;
   var tx=new Texture2D(2,2,TextureFormat.RGBA32,true);
   if(tx.LoadImage(b.bytes)){tx.wrapMode=TextureWrapMode.Clamp;tx.filterMode=FilterMode.Trilinear;art[b.name]=tx;}
  }
  for(int k=0;k<12;k++){
   var src=art["Run"+k];var tx=new Texture2D(src.width,src.height,TextureFormat.RGBA32,true);
   var pixels=src.GetPixels32();
   for(int i=0;i<pixels.Length;i++){var c=pixels[i];if(c.b>c.r*1.17f&&c.g>c.r*1.1f)pixels[i]=new Color32(c.b,(byte)(c.r*.65f),(byte)(c.g*.38f),c.a);}
   tx.SetPixels32(pixels);tx.Apply(true,true);tx.filterMode=FilterMode.Trilinear;tx.wrapMode=TextureWrapMode.Clamp;art["Ruby"+k]=tx;
  }
  circle=Disc(0);halo=Disc(1);rim=Disc(2);art["Shade"]=halo;
  sound=gameObject.AddComponent<JadeSound>();
  qa=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-villageqa")>=0;Application.runInBackground=qa;
  InitWeather();IndexRoads();LoadWorld();ResetRun();if(qa)StartCoroutine(Proof());
 }
 Texture2D Disc(int kind){
  var t=new Texture2D(128,128,TextureFormat.RGBA32,false);
  for(int y=0;y<128;y++)for(int x=0;x<128;x++){
   float r=V.Distance(new V(x,y),new V(63.5f,63.5f))/63;
   t.SetPixel(x,y,new Color(1,1,1,kind==0?Clamp01((1-r)*42):kind==1?Pow(Clamp01(1-r*r),3):Clamp01((.035f-Abs(r-.955f))*45)));
  }t.Apply();return t;
 }

 void ResetRun(){
  velocity=camVelocity=V.zero;phase=walkBlend=heading=0;facing=1;
  form=0;scale=1;zoom=zoomGoal=1;blink=dash=alt=swipe=ring=message=0;
  face=V.right;travel=walking=help=full=false;hero=new V(1160,2034);pet=hero+new V(-38,11);
  cam=ClampCam(hero-new V(0,37));for(int i=0;i<trail.Length;i++)trail[i]=hero;RenderStep(0);
 }
 UnityEngine.Sprite Art(string name){
  if(sprites.TryGetValue(name,out var s))return s;
  var t=art[name];s=UnityEngine.Sprite.Create(t,new Rect(0,0,t.width,t.height),new V(.5f,.5f),1,0,SpriteMeshType.FullRect);
  int layer=WindLayer(name);if(layer>=2)Crown(s,layer==4?4:14);sprites[name]=s;return s;
 }
 SpriteRenderer Piece(string name,float x,float foot,float w,float h,int order,bool flip=false){
  var sr=new GameObject(name).AddComponent<SpriteRenderer>();sr.sprite=Art(name);sr.flipX=flip;sr.sortingOrder=order;
  int layer=WindLayer(name);if(layer>=0)sr.sharedMaterial=landMaterials[layer];
  Pose(sr,x,foot,w,h);
  return sr;
 }
 void Pose(SpriteRenderer sr,float x,float foot,float w,float h){
  var s=sr.sprite.bounds.size;
  sr.transform.position=new Vector3(x,h*.5f-foot,0);
  sr.transform.localScale=new Vector3(w/s.x,h/s.y,1);
 }
 SpriteRenderer ShadowAt(float x,float y,float w,float h,int order,float intensity){
  var s=Piece("Shade",x,y+h*.55f,w,h,order);s.color=new Color(.065f,.041f,.12f,intensity);return s;
 }
 void LoadWorld(){
  for(int j=0;j<3;j++)for(int i=0;i<4;i++){
   int h=j==2?768:832;Piece("Land"+i+j,i*1024+512,j*832+h,1024.08f,h+.08f,-100);
  }
  foreach(string line in Resources.Load<TextAsset>("Geography").text.Split('\n')){
   if(string.IsNullOrWhiteSpace(line))continue;
   var row=line.Trim().Split(',');string k=row[0];
   int x=int.Parse(row[1]),y=int.Parse(row[2]),w=int.Parse(row[3]),h=int.Parse(row[4]),z=int.Parse(row[5])*3;
   bool flip=row[6]=="1",house=art.ContainsKey(k+"Roof");
   if(k=="Bluff"&&y>400){CliffSection(x,y,w,h,z,flip);continue;}
   bool tree=k=="Willow"||k=="Pine"||k=="Bamboo"||k=="Oak"||k=="Cherry";
   bool npc=k=="Hawker"||k=="Healer"||k=="Elder"||k=="Student";
   var p=new Prop{kind=k,width=w,height=h,anchor=new V(x,y),tree=tree,npc=npc};
   if(house){
    float cut=h*(float)art[k+"Roof"].height/art[k].height;
    p.image=Piece(k+"Wall",x,y,w,h-cut+.5f,z,flip);
    p.roof=Piece(k+"Roof",x,y-h+cut+.4f,w,cut+.48f,z+1,flip);
   }else p.image=Piece(k,x,y,w,h,z,flip);
   if(k=="Wheel")wheel=p.image;
   if(z>690&&h>23&&k!="Reeds"){
    p.shadow=ShadowAt(x-w*.04f,y-h*(house?.048f:.022f),w*(tree?1.05f:1.27f),h*(house?.24f:.29f),225,npc?.73f:.49f);
   }
   if(tree||house||npc||k=="Lantern"||k=="Flag"||k=="Herb"||k=="Tea"||k=="Fruit"||k=="Cart"||k=="Fence")dynamicProps.Add(p);
   if(npc)people.Add(p);
  }
  for(int i=0;i<3;i++){
   birds[i]=Piece("Heron",0,0,48,37,10400);
   glides[i]=ShadowAt(0,0,64,23,250,.32f);
  }
  art["Wood"]=Texture2D.whiteTexture;
  Beam(2368,568,2558,498,21,1480);Beam(2506,521,2506,614,16,2013);
  Beam(2374,577,2446,679,19,2052);Beam(2370,578,2393,684,15,2051);
  Beam(2381,646,2422,640,12,2053);
  Piece("Rock",2422,699,86,34,2056);
  player=Piece("Jade",0,0,58,64,5000);buddy=Piece("Fox",0,0,42,25,5000);
  shade=ShadowAt(0,0,65,20,226,.73f);petShade=ShadowAt(0,0,37,14,226,.45f);
 }
 readonly SpriteRenderer[] birds=new SpriteRenderer[3],glides=new SpriteRenderer[3];
 void Beam(float x,float y,float x1,float y1,float height,int order){
  float length=D(new V(x,y),new V(x1,y1));
  Color[] colors={new Color(.2f,.13f,.083f),new Color(.57f,.307f,.142f),new Color(.824f,.534f,.266f)};
  for(int i=0;i<3;i++){
   float h=i==0?height:i==1?height-4:2;
   var sr=Piece("Wood",(x+x1)/2,(y+y1+h)*.5f-(i==2?height*.22f:0),length-i*3,h,order+i);
   sr.transform.localEulerAngles=new Vector3(0,0,Atan2(y-y1,x1-x)*Rad2Deg);
   sr.color=colors[i];
  }
 }
 static readonly string[] Forms={"Jade","Soar","Crane","Deer"};
 readonly string[] run=new string[24];
 void RenderStep(float dt){
  Shader.SetGlobalFloat("_BreezeClock",time);
  Shader.SetGlobalVector("_BreezeHero",new Vector4(hero.x,hero.y,alt>8?0:walkBlend,0));
  if(run[0]==null)for(int i=0;i<24;i++)run[i]=(i<12?"Run":"Ruby")+(i%12);
  if(!full){
   lens.orthographicSize=360/zoom;lens.transform.position=new Vector3(cam.x,-cam.y,-10);lens.rect=new Rect(border.x/Screen.width,border.y/Screen.height,1280*ratio/Screen.width,720*ratio/Screen.height);
  }
  wheel.transform.localEulerAngles=new Vector3(0,0,-time*27);
  foreach(var p in dynamicProps){
   V a=p.anchor;
   if(!full&&(Abs(a.x-cam.x)>1230||Abs(a.y-cam.y)>950))continue;
   if(p.npc)Resident(p,ref a,dt);
   float x=Abs(hero.x-a.x),y=a.y-hero.y;
   bool obscures=alt<18&&x<p.width*.44f+8&&y>0&&y<p.height-4;
   p.fade=MoveTowards(p.fade,obscures?.35f:1,dt*6);
   p.image.color=new Color(1,1,1,p.fade);if(p.roof)p.roof.color=p.image.color;
  }

  wheel.transform.position=new Vector3(2368,-568,0)+wheel.transform.rotation*new Vector3(0,3.5f,0);
  for(int i=0;i<birds.Length;i++){
   float t=Repeat(time+13,39)-i*.34f;
   float x=t*278-350;
   float y=998+315*Sin(x*.0014f)+i*42-13*Sin(t*1.7f);
   var bird=birds[i];bird.transform.position=new Vector3(x,-y,0);
   bird.transform.localEulerAngles=new Vector3(0,0,5*Sin(time*2+i*1.3f));
   glides[i].transform.position=new Vector3(x-30,-y-129,0);
  }
  string name=Forms[form];if(form==0&&red)name="Scarlet";
  if(form==0&&(walking||heading!=0&&walkBlend>.01f))name=run[(red?12:0)+heading+(walking?(int)phase%4:1)];
  player.sprite=Art(name);player.flipX=facing<0;
  float h=form==0?64:form==1?46:form==2?94:91;
  float lift=alt+(Flying?Sin(time*4)*3:Lerp(.4f*Sin(time*2.5f),.68f+.68f*Cos(phase*PI),walkBlend));
  float anchor=form==0&&walking&&heading==0?5*facing:0;
  float lean=swipe>0?Sin(PI*swipe/.24f)*facing*7:0;
  Pose(player,hero.x-anchor+lean,hero.y-lift,h*art[name].width/art[name].height,h);
  player.sortingOrder=alt>16?9900:RoundToInt(hero.y*3)+2;
  shade.transform.position=new Vector3(hero.x-3,-hero.y,0);
  shade.color=new Color(.07f,.03f,.12f,.74f/(1+alt*.016f));
  buddy.flipX=facing<0;buddy.transform.position=new Vector3(pet.x,-pet.y+25+4*Sin(time*4)+alt*.52f,0);
  buddy.sortingOrder=alt>16?9899:RoundToInt(pet.y*3)+1;
  petShade.transform.position=new Vector3(pet.x,-pet.y,0);
 }
}
