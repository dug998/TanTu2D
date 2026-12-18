using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public sealed partial class Village {
 int chapter;
 void Visit(int k){
  if(chapter==0&&k==0)chapter=1;
  else if(chapter==1&&k==2)chapter=2;
  else if(chapter==2&&k>=3)chapter=3;
  else if(chapter==3&&k==0)chapter=4;
 }
 void Direction(){
  bool hall=hero.y-Base.y<895,south=hero.y-Base.y>=1510;
  int key=chapter==1?2:chapter==2?5:0;
  V dest=At(key);
  if(chapter==2){
   for(int i=3;i<training.Length+3;i++)if(D(hero,At(i))<D(hero,dest))dest=At(i);
  }
  string hint=chapter==4?"Đã hoàn thành một vòng sơn môn":
   chapter==2?(south?"Đến gần mộc nhân để luyện":"Theo cầu về phía nam"):
   chapter==1?(south?"Gặp Thanh Trúc ở bên phải sân":"Xuống thềm, qua cầu phía nam"):
   hall?(chapter==0?"Gặp Minh Tâm bên trái điện":"Báo tin cho Minh Tâm bên trái điện"):"Qua cầu phía bắc về Đại Điện";
  Color bg=new Color(.034f,.105f,.15f,.92f),gold=new Color(1,.8f,.36f);
  if(talk<0){
   Box(16,55,334,38,bg);Box(16,55,3,38,gold);Label(hint,20,60,326,17);
  }
  if(chapter==4)return;
  V tiny=SnapPoint(MapPoint(dest));if(D(tiny,MapPoint(hero))>8){
  Box(tiny.x-3,tiny.y-3,7,7,bg);Box(tiny.x-2,tiny.y-2,5,5,gold);}
  V p=Pos(dest)-new V(0,82*z+3*Sin(time*3));
  if(p.x<18||p.x>1262||p.y<48||p.y>687){
   if(!hall&&!south)return;
   if((chapter==1||chapter==2)!=south)return;
   p=new V(Clamp(p.x,36,1100),Clamp(p.y,115,490));
  }
  if(D(Pos(hero)-new V(0,64*z+22),p)<29)return;
  for(int i=-7;i<=7;i++){
   int a=7-Abs(i);
   Box(p.x-a-2,p.y+i,2*a+5,1,bg);Box(p.x-a,p.y+i,2*a+1,1,gold);
  }
 }
}
