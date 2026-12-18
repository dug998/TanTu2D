using UnityEngine;
using System.Collections;
using System.IO;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public sealed partial class Village {
 GUIStyle style;
 void Label(string txt,float x,float y,float w,int size=15){
  style.fontSize=size;GUI.Label(new Rect(x,y,w,28),txt,style);
 }
 void OnGUI(){
  if(Event.current.type!=EventType.Repaint)return;
  if(style==null){style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter};style.normal.textColor=new Color(1,.96f,.87f);}
  GUI.matrix=Matrix4x4.TRS(border,Quaternion.identity,new Vector3(ratio,ratio,1));
  GUI.BeginGroup(new Rect(0,0,1280,720));Paint();
  Color ink=new Color(.07f,.13f,.19f,.91f);
  if(full){

  }else{
   Box(16,16,190,36,ink);Label((hero.y-Base.y<895?"ĐẠI ĐIỆN":hero.y-Base.y<1510?"CẦU ĐÁ":"SÂN LUYỆN")+"   /   "+RoundToInt(64*zoom*(mobile?.75f:1))+" px",16,20,190);
   Box(1140,16,118,48,ink);Label(mobile?"MOBILE SIM":"PC   /   TAB",1140,26,118);
   if(mobile){
    void Pad(float x,float y,float r,string txt){
     Draw("Disc",x-r,y-r,2*r,2*r);
     Box(x-13,y-r+5,26,3,new Color(.91f,.74f,.39f));
     Label(txt,x-r,y-14,2*r,20);
    }
    Pad(97,615,72,"");Pad(1196,636,68,recovery>0?recovery.ToString("0.0")+" s":Near()>=3?"Luyện":"Đánh");Pad(1060,646,54,"Né");
    V stick=V.ClampMagnitude(velocity/165f,1)*36;
    Draw("Shade",97+stick.x-24,615+stick.y-24,48,48);
   }else{
    Box(16,652,242,50,ink);Label("WASD   Di chuyển    /    M   Bản đồ",16,651,242,13);Label("Space   Đánh    /    Q   Né",16,672,242,13);
    Box(1000,652,258,50,ink);Label("H   Qua cầu    /    R   Khởi đầu",1000,651,258,13);Label("Tab   Mobile    /    Esc   Thoát",1000,672,258,13);
   }
  }
  if(!full){
   V mark=Pos(hero);float x=Round(mark.x),y=Round(mark.y-64*z)-20;
   for(int i=0;i<11;i++){Box(x-12+i,y+i,25-2*i,2,ink);if(i>1&&i<9)Box(x-9+i,y+i,19-2*i,1,new Color(1,.83f,.23f));}
   Box(x-15,y-15,30,16,ink);Label("TÔI",x-15,y-21,30,11);
  }
  if(!full){Compass();Direction();Prompt();}GUI.EndGroup();
 }

 readonly V[] spots={new V(768,524),new V(768,824),new V(768,1160),new V(768,1490),new V(768,1730)};
 void Stage(int k,float scale,bool phone){
  talk=struck=-1;recovery=0;time=0;zoom=zoomGoal=scale;mobile=phone;full=false;
  walkBlend=phase=swipe=blink=0;face=V.down;
  V p=Base+spots[k];Place(p.x,p.y);
 }
 IEnumerator Save(string name){
  yield return new WaitForEndOfFrame();
  var t=ScreenCapture.CaptureScreenshotAsTexture();
  File.WriteAllBytes(folder+name+".png",t.EncodeToPNG());Destroy(t);
 }
 IEnumerator Proof(){
  yield return null;
  var log=new System.Text.StringBuilder("phone,case,x,y,stage,near,talk,ground,pass\n");
  for(int m=0;m<2;m++){
   bool phone=m==1;
   chapter=0;Stage(0,1,phone);
   string tag=phone?"Mobile":"PC";
   void Check(string name,bool ok){
    V p=hero-Base;
    log.AppendLine(System.FormattableString.Invariant($"{phone},{name},{p.x:F1},{p.y:F1},{chapter},{Near()},{talk},{Ground(hero)},{ok&&Ground(hero)}"));
   }
   void Ticks(int count){for(int j=0;j<count;j++){Drive(1f/60,V.zero);AdvanceUse(1f/60);}}
   void Click(V at){V input=V.zero;ActionAt(at,ref input,true);}
   void Act(){if(phone)Click(Near()>=3?new V(1196,636):useArea.center);else Use();}
   void WalkTo(float x,float y){Click(Pos(Base+new V(x,y)));Ticks(300);}
   Check("spawn",Near()<0&&chapter==0);
   yield return Save(tag+"Start");
   WalkTo(930,480);Act();Check("wrongGuide",talk==1&&chapter==0);Act();
   WalkTo(610,480);Act();Check("recover",talk==0&&chapter==1);
   yield return Save(tag+"Meet");
   Act();
   void Path(bool down){
    for(int t=0;t<12;t++){
     V a=hero-Base;float y=down?Min(1730,a.y+190):Max(524,a.y-190);
     WalkTo(768,y);
     if(Abs(hero.y-Base.y-(down?1730:524))<8)break;
    }
   }
   Path(true);Check("walkSouth",D(hero,Base+spots[4])<10);
   yield return Save(tag+"South");
   WalkTo(961,1646);Act();Check("earlyStrike",struck==5&&chapter==1);
   WalkTo(867,1730);Act();Check("coach",talk==2&&chapter==2);Act();
   WalkTo(961,1646);Act();Check("hit",struck==5&&chapter==3);
   yield return Save(tag+"Hit");
   WalkTo(768,1730);Path(false);Check("walkNorth",D(hero,Base+spots[0])<10);
   WalkTo(610,480);Act();Check("report",talk==0&&chapter==4);Act();
   yield return Save(tag+"End");
  }
  File.WriteAllText(folder+"First.csv",log.ToString());Application.Quit();
 }
}
