using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public sealed partial class Village {
 int talk=-1,struck=-1;
 float recovery;
 static readonly Rect useArea=new Rect(548,626,184,64);
 V At(int k)=>Base+(k<3?guides[k]:training[k-3]);
 int Near(){
  int id=-1;float best=100;
  for(int k=0;k<3+training.Length;k++){
   float d=D(hero,At(k));if(d<best){id=k;best=d;}
  }
  return id;
 }
 void AdvanceUse(float dt){
  recovery=Max(0,recovery-dt);
  if(recovery==0)struck=-1;
  if(talk>=0&&Near()!=talk)talk=-1;
 }
 void Strike(){if(full)return;if(Near()>=3)Use();else swipe=.42f;}
 void Use(){
  int k=Near();
  if(k<0||full)return;
  if(k<3){talk=talk==k?-1:k;if(talk>=0)Visit(k);return;}
  if(recovery>0)return;
  Visit(k);struck=k;recovery=.84f;face=(At(k)-hero).normalized;swipe=.42f;
 }
 void Prompt(){
  int k=Near();
  Color gold=new Color(1,.79f,.39f),ink=new Color(.043f,.116f,.163f,.96f);
  if(struck>=0){
   V a=Pos(At(struck))-new V(0,44*z);
   float t=1-recovery/.84f;
   for(int i=0;i<10;i++){
    V b=a+new V(Cos(i*PI/5),Sin(i*PI/5))*(10+46*t);
    Box(b.x-3,b.y-3,6,6,new Color(1,.88f,.34f,1-t));
   }
   Box(a.x-50,a.y-81-18*t,100,29,ink);Label("Trúng đòn",a.x-50,a.y-81-18*t,100,16);
  }
  if(k<0)return;
  V p=Pos(At(k));Box(p.x-16,p.y+3,32,3,gold);
  if(talk>=0){
   Box(369,531,542,82,ink);Box(369,531,542,3,gold);
   Label(new[]{"Minh Tâm  ·  Tiếp dẫn","Vân Chi  ·  Thủ điện","Thanh Trúc  ·  Giáo đầu"}[talk],369,543,542,21);
   Label(chapter==4&&talk==0?"Đã luyện xong. Mừng đệ trở về sơn môn!":new[]{"Qua cầu phía nam để gặp giáo đầu Thanh Trúc.","Theo bậc đá giữa sân xuống cầu. Hẹn gặp lại!","Đến gần mộc nhân, nhấn E hoặc chạm Luyện."}[talk],369,574,542,18);
  }
  if(mobile&&k>=3)return;
  Box(548,626,184,64,ink);Box(548,626,4,64,gold);
  Label((mobile?"":"E   ")+(talk>=0?"Đóng":k<3?"Trò chuyện":recovery>0?"Hồi sức":"Luyện"),548,644,184,20);
 }
}
