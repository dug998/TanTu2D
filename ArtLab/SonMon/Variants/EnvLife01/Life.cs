using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public sealed partial class Village {
 bool life;
 int Wind(V p){
  if(!life)return Frame(p.x*.015f);
  V a=p-Base;
  float phase0=Repeat(a.x*.0131f+a.y*.0073f,1);
  float swing=Sin(time*(2.95f+.45f*phase0)+phase0*2*PI+.28f*Sin(time*1.3f-a.x*.002f));
  return swing>.53f?1:swing<-.53f?2:0;
 }
 void Ripple(V source,float seed,float radius){
  V a=Pos(Base+source);
  if(a.x< -110||a.x>1390||a.y< -50||a.y>770)return;
  for(int j=0;j<3;j++){
   float t=Repeat(time*.58f+seed+j/3f,1);
   float r=radius*(.45f+.55f*t);
   for(int k=0;k<18;k++){
    float u=-1+k*2f/17;
    float w=Sin(PI*t)*Max(0,Sin(2.3f*k+seed*11+t*3));
    if(w<=.05f)continue;
    float x=a.x+u*r*z,y=a.y+(.24f*r*Sqrt(Max(0,1-u*u))+t*6)*z;
    Box(Round(x),Round(y),Max(2,Round(z*r*.1f)),Max(1,Round(1.6f*z)),new Color(.84f,.98f,1,.68f*w));
   }
  }
 }
 void Pool(){
  Ripple(new V(203,1160),.13f,94);Ripple(new V(1353,1160),.48f,89);
  Ripple(new V(398,1175),.68f,47);Ripple(new V(1170,1171),.87f,46);
 }
 void Dummy(Item it,V p,float w,float h){
  Matrix4x4 old=GUI.matrix;
  if(life&&struck>=3&&D(it.p,At(struck))<1){
   float t=.84f-recovery;
   GUIUtility.RotateAroundPivot(Sign(it.p.x-hero.x)*8*Exp(-6*t)*Sin(25*t),p);
  }
  Draw("Wood",p.x-w/2,p.y-h,w,h);GUI.matrix=old;
 }
}
