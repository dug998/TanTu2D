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
  Directory.CreateDirectory(folder);Directory.CreateDirectory(folder+"../tmp");yield return null;
  var check=new System.Text.StringBuilder("mobile,id,x,y,ground,pass\n");
  for(int m=0;m<2;m++)for(int k=0;k<3+training.Length;k++){
   Stage(0,1,m==1);
   V a=At(k);Place(a.x-57,a.y+24);
   bool ok=Ground(hero)&&Near()==k;
   void Tap(){V dir=V.zero;if(m==0)Use();else ActionAt(k>=3?new V(1196,636):useArea.center,ref dir,true);}
   Tap();
   if(k<3){
    ok&=talk==k;Tap();ok&=talk<0;Tap();ok&=talk==k;
    if(k==0)yield return Save("Guide"+m);
   }else{
    ok&=struck==k&&swipe>0;AdvanceUse(.22f);Tap();ok&=recovery<.7f&&recovery>0;
    if(k==5)yield return Save("Hit"+m);
    AdvanceUse(.7f);ok&=struck<0;swipe=0;Strike();ok&=struck==k&&swipe>0;
   }
   Place(Base.x+768,Base.y+524);AdvanceUse(1);Tap();ok&=talk<0&&struck<0;
   check.AppendLine(System.FormattableString.Invariant($"{mobile},{k},{a.x-Base.x},{a.y-Base.y},{Ground(hero)},{ok}"));
  }
  File.WriteAllText(folder+"Checks.csv",check.ToString());
  var edges=new System.Text.StringBuilder("file,x,y,mobile,scale,px,py,ground,cx,cy\n");
  V[] probes={new V(160,550),new V(1376,550),new V(768,344),new V(662,1000),new V(874,1000),new V(162,1740),new V(1374,1740),new V(768,1954)};
  for(int j=0;j<probes.Length;j++)for(int h=0;h<3;h++){
   Stage(0,new[]{.84f,1f,1.25f}[h],false);
   V e=probes[j];
   Place(Base.x+e.x,Base.y+e.y);face=(new V(768,1160)-e).normalized;
   for(int m=0;m<2;m++){
    mobile=m==1;V pin=SnapPoint(MapPoint(hero))*ratio+border;
    V at=Center-Base;
    string file="Edge"+j+h+m;
    edges.AppendLine(System.FormattableString.Invariant($"{file},{e.x},{e.y},{mobile},{zoom},{pin.x},{pin.y},{Ground(hero)},{at.x},{at.y}"));
    yield return Save("../tmp/"+file);
   }
  }
  File.WriteAllText(folder+"Edges.csv",edges.ToString());

  chapter=0;Stage(0,1,false);
  var log=new System.Text.StringBuilder("tick,x,y,ground,travel,near,talk,hit,mobile,stage,px,py\n");
  int saved=0;for(int i=0;i<1440;i++){
   void Go(float x,float y)=>Route(Base+new V(x,y));
   if(i==48)Go(610,480);
   if(i==98||i==204||i==485||i==590||i==663||i==692||i==1290||i==1380)Use();
   if(i==212)Go(867,1730);
   if(i==600){mobile=true;Go(961,1646);}
   if(i==742)Go(573,1650);
   if(i==834||i==870)Strike();
   if(i==914)Go(768,524);
   if(i==1190)Go(610,480);
   Drive(1f/24,V.zero);AdvanceUse(1f/24);
   V p=hero-Base,marker=SnapPoint(MapPoint(hero))*ratio+border;
   log.AppendLine(System.FormattableString.Invariant($"{i},{p.x:F2},{p.y:F2},{Ground(hero)},{travel},{Near()},{talk},{struck},{mobile},{chapter},{marker.x},{marker.y}"));
   if(i<144||(i>=275&&i<395)||(i>=465&&i<561)||(i>=600&&i<720)||(i>=1020&&i<1116)||(i>=1296&&i<1440)){
    yield return Save("../tmp/Frame"+saved.ToString("D3"));saved++;
   }
  }
  File.WriteAllText(folder+"Samples.csv",log.ToString());Application.Quit();
 }
}
