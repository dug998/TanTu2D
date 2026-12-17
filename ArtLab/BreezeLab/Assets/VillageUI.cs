using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public sealed partial class Village {
 GUIStyle label;
 void Pic(Texture2D t,Rect r,Color c){GUI.color=c;GUI.DrawTexture(r,t);GUI.color=Color.white;}
 void Box(float x,float y,float w,float h,Color c)=>Pic(Texture2D.whiteTexture,new Rect(x,y,w,h),c);
 void Oval(Texture2D tex,V p,float w,float h,Color c)=>Pic(tex,new Rect(p.x-w/2,p.y-h/2,w,h),c);
 void Text(string s,float x,float y,int size,Color c,float width=360,bool left=false){
  if(label==null)label=new GUIStyle(){font=font,fontStyle=FontStyle.Bold,clipping=TextClipping.Overflow};
  size+=size<16?2:1;label.fontSize=size;label.alignment=left?TextAnchor.MiddleLeft:TextAnchor.MiddleCenter;
  Rect r=new Rect(left?x:x-width/2,y-size,width,size*2);
  label.normal.textColor=new Color(.01f,.028f,.06f,.82f);r.y+=2;GUI.Label(r,s,label);r.y-=2;label.normal.textColor=c;GUI.Label(r,s,label);r.x+=.42f;GUI.Label(r,s,label);
 }
 void Panel(Rect r,bool active=false){
  Color edge=active?mint:new Color(.83f,.64f,.37f,.96f);
  GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,edge,0,12);
  r.x+=1.5f;r.y+=1.5f;r.width-=3;r.height-=3;
  GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,active?new Color(.04f,.29f,.31f,.97f):ink,0,11);
 }
 void Sprite(string name,V foot,float height,bool flip=false,float opacity=1){
  var tex=art[name];float w=height*tex.width/tex.height;
  Rect r=new Rect(foot.x-w/2,foot.y-height,w,height);
  GUI.color=new Color(1,1,1,opacity);
  GUI.DrawTextureWithTexCoords(r,tex,flip?new Rect(1,0,-1,1):new Rect(0,0,1,1));
  GUI.color=Color.white;
 }

 void Sfx(int id){if(!muted&&!qa)sound.Play(id);}
 void Tell(string text){hint=text;message=1.45f;}
 void Mode(int f){
  if((f==0||f==3)&&!Ground(hero)){Tell("Chọn mặt đất trống để hạ xuống");return;}
  travel=false;form=f;Sfx(2);Tell(new[]{"Đi bộ","Phi hành","Cưỡi hạc","Linh lộc"}[form]);
 }
 void Action(int i){
  if(i<4)Mode(i);
  if(i==4&&Ground(hero)){red=!red;Mode(0);}
  if(i==5&&swipe<=0){swipe=.24f;Sfx(0);}
  if(i==6&&ring<=0){ring=.68f;Sfx(6);}
  if(i==7&&dash<=0){dash=1.6f;blink=.19f;Sfx(6);}
 }
 Rect KeyRect(int i)=>new Rect(410+58*i,644,54,60);
 void Size(int i){scale=Clamp(i,0,2);zoomGoal=.75f+scale*.25f;}
 static V Cardinal(bool w,bool s,bool a,bool d)=>new V((d?1:0)-(a?1:0),(s?1:0)-(w?1:0));
 void Update(){
  if(qa)return;
  if(Input.GetKeyDown(KeyCode.Escape)){if(help)help=false;else Application.Quit();return;}
  if(Input.GetKeyDown(KeyCode.R)){ResetRun();return;}
  V m=Mouse();bool press=Input.GetMouseButtonDown(0);
  if(Input.GetKeyDown(KeyCode.Tab))mobile=!mobile;
  if(Input.GetKeyDown(KeyCode.F4))hidden=!hidden;
  if(Input.GetKeyDown(KeyCode.H))help=!help;
  if(Input.GetKeyDown(KeyCode.M)){muted=!muted;Tell(muted?"Tắt âm thanh":"Bật âm thanh");}
  if(help){if(press)help=false;return;}
  if(!hidden&&press){
   if(m.x>1086&&m.y<161){if(m.y>117)Size((int)(m.x-1096)/55);press=false;}
   if(m.x<283&&m.y<91){help=true;return;}
   for(int i=0;i<8;i++)if(KeyRect(i).Contains(m)){Action(i);press=false;break;}
  }
  if(Input.GetKeyDown(KeyCode.F1))Size(0);
  if(Input.GetKeyDown(KeyCode.F2))Size(1);
  if(Input.GetKeyDown(KeyCode.F3))Size(2);
  if(Input.mouseScrollDelta.y!=0)Size(scale+(Input.mouseScrollDelta.y>0?1:-1));
  if(Input.GetKeyDown(KeyCode.Alpha1))Action(1);
  if(Input.GetKeyDown(KeyCode.Alpha2))Action(2);
  if(Input.GetKeyDown(KeyCode.Alpha3))Action(3);
  if(Input.GetKeyDown(KeyCode.Alpha4))Action(0);
  if(Input.GetKeyDown(KeyCode.C))Action(4);
  if(Input.GetKey(KeyCode.Space)||Input.GetMouseButton(1))Action(5);
  if(Input.GetKeyDown(KeyCode.Q))Action(6);
  if(Input.GetKeyDown(KeyCode.LeftShift)||Input.GetKeyDown(KeyCode.E))Action(7);
  V dir=Cardinal(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow),Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow),Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow),Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow));
  stick=V.zero;
  if(mobile&&m.x<270&&m.y>450&&Input.GetMouseButton(0)){dir=stick=V.ClampMagnitude((m-new V(136,579))/67,1);press=false;}
  if(press&&m.x>=0&&m.x<1280&&m.y>=0&&m.y<720){Route((m-new V(640,360))/zoom+cam);if(!travel)Tell("Hãy chọn chỗ trống gần đường");}
  Drive(Min(Time.deltaTime,.0667f),dir);
 }
 readonly string[] icons={"Jade","Soar","Crane","Deer","Scarlet","Slash","Lotus","Fox"};
 readonly string[] keys={"4","1","2","3","C","Space","Q","E"};
 string Area(){
  if(hero.y<943)return hero.x<2220?"Sân luyện công":"Cối xay nước";
  if(Abs(hero.x-2310)<221)return hero.y<1600?"Cầu đá thượng":"Cầu đá hạ";
  if(hero.y<1637)return hero.x<2220?"Chợ đầu làng":"Hiệu thuốc";
  return hero.x<2220?"Lối vào làng":"Bến suối";
 }
 void HUD(){
  var white=Color.white;
  foreach(var p in people){
   V t=ScreenPoint(new V(p.image.transform.position.x,-p.image.transform.position.y-49));
   if(D(t,ScreenPoint(hero-new V(0,40+alt)))<71||t.y<12||t.y>660||t.x<60||t.x>1220)continue;
   string title=p.kind=="Elder"?"Trưởng thôn":p.kind=="Healer"?"Dược sư":p.kind=="Hawker"?"Thương nhân":"Đệ tử";
   GUI.DrawTexture(new Rect(t.x-62,t.y-13,124,27),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,new Color(.025f,.075f,.065f,.72f),0,12);
   Text(title,t.x,t.y,14,p.kind=="Elder"?gold:mint);
  }
  Panel(new Rect(18,18,247,66));
  Oval(circle,new V(52,51),53,53,gold);Oval(circle,new V(52,51),50,50,ink);
  Sprite(red?"Scarlet":"Jade",new V(52,74),45);
  Text("Làng tân thủ",90,38,19,gold,160,true);Text(Area(),90,63,14,white,170,true);
  Text("H",243,40,13,mint);
  Panel(new Rect(1092,17,170,137));
  GUI.BeginGroup(new Rect(1099,24,156,94));
  V center=new V(78,47);float k=.085f;
  Pic(art["Locator"],new Rect(78-hero.x*k,47-hero.y*k,W*k,H*k),new Color(.81f,.9f,.8f));
  foreach(var p in people)Oval(circle,center+(p.anchor-hero)*k,4,4,gold);
  V c=center+(cam-hero)*k;float w=1280*k/zoom,h=720*k/zoom;
  Box(c.x-w/2,c.y-h/2,w,1,white);Box(c.x-w/2,c.y+h/2,w,1,white);
  Box(c.x-w/2,c.y-h/2,1,h,white);Box(c.x+w/2,c.y-h/2,1,h,white);
  Oval(circle,center,12,12,ink);Oval(circle,center,8,8,mint);
  Oval(circle,center+face*6,4,4,white);
  GUI.EndGroup();
  for(int i=0;i<3;i++){
   float x=1122+i*55;
   Text(i==0?"F1  −":i==1?"F2":"F3  +",x,135,13,i==scale?gold:white);
   if(i==scale)Box(x-18,147,36,2,mint);
  }
  if(message>0){Panel(new Rect(472,28,336,44));Text(hint,640,49,16,gold);}
  for(int i=0;i<8;i++){
   Rect r=KeyRect(i);bool active=i==form||i==4&&red||i==5&&swipe>0||i==6&&ring>0;
   Panel(r,active);
   var tx=art[icons[i]];float hh=Min(35,46f*tx.height/tx.width);
   Sprite(icons[i],r.center+new V(0,hh*.5f-8),hh);
   Text(keys[i],r.center.x,r.y+47,12,active?mint:gold);
   if(i==7&&dash>0)Box(r.x+4,r.y+35,46*dash/1.6f,3,mint);
  }
  if(mobile){
   Oval(circle,new V(136,579),150,150,new Color(0,0,0,.43f));
   Oval(rim,new V(136,579),144,144,gold);Oval(circle,new V(136,579)+stick*55,43,43,mint);
  }
  if(help){
   Box(0,0,1280,720,new Color(0,.02f,.04f,.56f));Panel(new Rect(333,124,614,472));
   Text("Du ngoạn làng tân thủ",640,172,26,gold);
   string[] rows={"WASD  /  phím mũi tên  /  nhấp đường để tự đi","F1  ·  F2  ·  F3    hoặc    cuộn chuột để đổi tầm nhìn","1   Phi hành      2   Hạc      3   Linh lộc      4   Đi bộ","E hoặc Shift   Lướt      C   Đổi y phục","Space   Vung kiếm      Q   Linh khí","Tab   Cần điều khiển      M   Âm thanh      F4   Ẩn giao diện","R   Về đầu làng      Esc   Thoát"};
   for(int i=0;i<rows.Length;i++)Text(rows[i],640,230+i*42,16,white);
   Text("H   Đóng hướng dẫn",640,553,16,mint);
  }
 }
 void Falls(float x,float y,float h){
  V p=ScreenPoint(new V(x,y));
  if(p.x< -300||p.x>1580||p.y<0||p.y>720+h*zoom)return;
  for(int i=0;i<24;i++){
   float u=Repeat(i*.618f+time*(1.6f+.2f*Sin(i*73)),1);
   V pos=p+new V(Sin(i*39)*51f,h*(.68f*u-.83f))*zoom;
   Oval(halo,pos,zoom*5,zoom*42,new Color(.84f,1,1,.73f*Sin(PI*u)));
   Oval(rim,p+new V(86*Sin(i*53),-24+.11f*h*(u-.5f))*zoom,zoom*(5+u*30),zoom*(4+u*12),new Color(.9f,1,1,.46f*(1-u)));
  }
 }
 void Butterfly(V first,V second,float phaseOffset,Color color){
  var s=ScreenPoint(first);
  if(s.x< -260||s.x>1540||s.y< -180||s.y>930)return;
  float t=Repeat(time+phaseOffset,15.5f);
  bool returning=t>8;
  float u=Clamp01((returning?t-8:t)/4.2f);
  float flight=Sin(PI*u),theta=phaseOffset+time*3.1f;
  V pos=V.Lerp(first,second,returning?1-SmoothStep(0,1,u):SmoothStep(0,1,u));
  pos+=new V(flight*16*Sin(theta),flight*(-42+10*Sin(theta*1.71f)));
  float half=1.1f+(3.8f+flight)*(.5f+.5f*Cos(time*8+phaseOffset+t*12*flight));
  V at=ScreenPoint(pos);
  if(D(hero,pos)<58)return;
  Oval(circle,at,2.5f*zoom,6*zoom,new Color(.23f,.17f,.13f,.95f));
  for(int i=-1;i<2;i+=2){
   V center=at+new V((half*.56f+1)*i,-1.5f)*zoom;
   Oval(circle,center,(half+1.35f)*zoom,6.7f*zoom,new Color(.32f,.21f,.15f,.85f));
   Oval(circle,center,half*zoom,5.5f*zoom,color);
   Oval(circle,center+new V(0,4)*zoom,half*.85f*zoom,3.8f*zoom,color);
  }
 }
 void FX(){
  Butterfly(new V(1034,2110),new V(870,1980),.1f,new Color(1,.83f,.23f));
  Butterfly(new V(1345,2121),new V(1478,2099),6.1f,new Color(.76f,.98f,1));
  Butterfly(new V(1892,1448),new V(1730,1494),4.2f,new Color(.74f,.97f,1));
  Butterfly(new V(2570,708),new V(2712,787),7.9f,new Color(1,.76f,.23f));
  for(int i=0;i<70;i++){
   float y=Repeat(517*i+52*time,2432);
   if(y<482||Abs(y-1360)<124||Abs(y-2020)<117||Abs(y-963)<128||Abs(y-1660)<128||Abs(y-570)<107)continue;
   float x=2310+66*Sin((y-1130)/244)+42*Sin((y+87)/169);
   V p=ScreenPoint(new V(x+88*Sin(i*71+time*.25f),y));
   if(p.x>0&&p.x<1280&&p.y>0&&p.y<720)
    Oval(circle,p,zoom*(13+Sin(i+time)*9),zoom*1.8f,new Color(.87f,1,1,.24f+.21f*Sin(3*time+i)));
  }
  for(int i=0;i<23;i++){
   float u=Repeat(i*.618f+time*1.4f,1);
   V p=ScreenPoint(new V(2312+29*Sin(35*i)-u*27,667+u*24-31*Sin(3.14f*u)));
   if(p.x>0&&p.x<1280&&p.y>0&&p.y<720)Oval(circle,p,4*zoom,4*zoom,new Color(.85f,1,1,.74f*(1-u)));
  }
  Falls(2340,498,329);Falls(2265,1087,248);Falls(2331,1784,248);
  foreach(var p in dynamicProps){
   V a=ScreenPoint(p.anchor);
   if(a.x< -240||a.x>1500||a.y< -75||a.y>1000)continue;
   if(p.kind=="Lantern")Oval(halo,a-new V(0,p.height*.74f)*zoom,102*zoom,108*zoom,new Color(1,.67f,.15f,.33f+.08f*Sin(time*6+a.x*.02f)));
   if(p.kind=="Cherry"||p.kind=="Willow"||p.kind=="Oak"){
    for(int i=0;i<6;i++){
     float u=Repeat(i*.618f+.18f*time+p.anchor.x*.021f,1);
     V d=new V(87*Sin(29*i)+98*u+20*Sin(i+time*1.6f)+32*Sin(.83f*time-p.anchor.x*.005f),p.height*(.83f*u-.74f));
     Color leaf=p.kind=="Cherry"?new Color(1,.71f,.77f):new Color(.88f,.87f,.39f);leaf.a=.85f*Sin(PI*u);
     Oval(circle,a+d*zoom,(3+4*Abs(Sin(time*5+i)))*zoom,(2+1.9f*Sin(time*3+i))*zoom,leaf);
    }
   }
  }
  if(travel){
   V stop=ScreenPoint(target);float r=34+6*Sin(time*6);
   Oval(rim,stop,r,r*.48f,gold);
   Oval(circle,stop,7,4,Color.white);
  }
  if(blink>0||Flying)for(int i=1;i<16;i++){
   V p=ScreenPoint(trail[i]-new V(0,alt+7));
   Oval(halo,p,(18-i)*zoom*3,(18-i)*zoom,new Color(.49f,1,.89f,.55f-i*.03f));
  }
  if(swipe>0)Sprite("Slash",ScreenPoint(hero+face*52-new V(0,alt)),zoom*(52+swipe*140),facing>0,Min(1,swipe*8));
  if(ring>0){
   float r=zoom*(238-305*ring);Color beam=mint;beam.a=ring;
   Oval(rim,ScreenPoint(hero),r,r*.61f,beam);Oval(halo,ScreenPoint(hero),r,r*.61f,beam);
  }
 }
 void OnGUI(){
  if(Event.current.type!=EventType.Repaint||full)return;
  GUI.matrix=Matrix4x4.TRS(border,Quaternion.identity,new Vector3(ratio,ratio,1));
  GUI.BeginGroup(new Rect(0,0,1280,720));FX();if(!hidden||help)HUD();GUI.EndGroup();
 }
}
