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
  if(!full){Compass();Direction();Prompt();}Box(527,16,226,33,ink);Label(life?"F6    /    ON":"F6    /    OFF",527,18,226,17);GUI.EndGroup();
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
  var log=new System.Text.StringBuilder("i,phone,on,section,tick,treeL,treeR,recovery,heroX,heroY\n");
  for(int i=0;i<768;i++){
   int tick=i%192,section=tick<96?0:tick<156?1:2;
   life=i/192%2==1;
   if(tick==0||tick==96||tick==156){
    chapter=0;Stage(section==0?2:section==1?4:0,1,i>=384);
    if(section==1){chapter=2;Place(Base.x+961,Base.y+1646);}
   }
   if(tick==104||tick==133)Strike();
   Drive(1/24f,V.zero);AdvanceUse(1/24f);
   log.AppendLine(System.FormattableString.Invariant($"{i},{mobile},{life},{section},{tick},{Wind(Base+new V(308,925))},{Wind(Base+new V(1229,940))},{recovery},{hero.x},{hero.y}"));
   yield return Save("../tmp/Frame"+i.ToString("D3"));
  }
  File.WriteAllText(folder+"Life.csv",log.ToString());Application.Quit();
 }
}
