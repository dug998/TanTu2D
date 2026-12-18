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
  var log=new System.Text.StringBuilder("mobile,case,pass,travel,talk,hit,stage\n");
  for(int m=0;m<2;m++){
   bool phone=m==1;
   void StartAt(float x,float y){chapter=0;Stage(0,1,phone);Place(Base.x+x,Base.y+y);}
   void Check(string id,bool ok){log.AppendLine($"{phone},{id},{ok},{travel},{talk},{struck},{chapter}");}
   void Tap(float x,float y){V d=V.zero;ActionAt(new V(x,y),ref d,true);}
   void Talk(){if(phone)Tap(642,656);else Use();}
   StartAt(610,480);
   for(int n=0;n<100;n++)Talk();
   Check("repeat100",talk==-1&&chapter==1&&!travel);
   Talk();Tap(658,572);Check("dialogueBody",talk==0&&!travel);
   yield return Save("Dialogue"+m);
   StartAt(768,524);Tap(195,78);Check("hint",!travel);
   StartAt(768,524);Tap(1197,121);Check("compass",!travel);
   StartAt(768,524);Tap(-1,520);Tap(1280,90);Tap(100,721);Check("outside",!travel);
   StartAt(768,524);for(int j=0;j<20;j++)Tap(1196,38);
   Check("toggle20",mobile==phone&&!travel);
   StartAt(610,480);Talk();Tap(1196,38);Tap(1196,38);Check("toggleWhileTalking",talk==0&&mobile==phone&&!travel);
   Route(Base+spots[4]);for(int j=0;j<90;j++){Drive(1/60f,V.zero);AdvanceUse(1/60f);}
   Check("leave",talk<0&&Ground(hero));
   StartAt(961,1646);
   void Hit(){if(phone)Tap(1196,636);else Strike();}
   Hit();AdvanceUse(.22f);for(int n=0;n<50;n++)Hit();
   Check("repeatHit50",struck==5&&recovery<.64f&&recovery>.6f&&!travel);
   AdvanceUse(.8f);Check("recover",struck<0&&recovery==0);
   Hit();Check("again",struck==5);
   StartAt(768,524);Route(Base+spots[4]);Drive(.02f,V.left);
   Check("cancelRoute",!travel&&Ground(hero));
   StartAt(768,524);full=true;Use();Check("mapUse",talk==-1&&!travel);
   Strike();Check("mapHit",swipe==0);
   Check("mapEscape",ClosePanel()&&!full);
   StartAt(610,480);Talk();Check("talkEscape",ClosePanel()&&talk<0);
   StartAt(768,524);
   if(phone){
    V d=V.zero;ActionAt(new V(147,615),ref d,true);ActionAt(new V(1196,636),ref d,true);
    Check("moveAndHit",d.x>.8f&&swipe>0&&!travel);
    Tap(1060,646);Check("dodge",blink>0&&!travel);
   }
  }
  File.WriteAllText(folder+"Input.csv",log.ToString());Application.Quit();
 }
}
