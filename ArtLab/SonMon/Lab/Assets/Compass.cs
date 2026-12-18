using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public sealed partial class Village {
 const float MiniScale=1f/16;
 static readonly Rect frameMap=new Rect(1114,79,158,168);
 static V MapPoint(V p)=>new V(1165,90)+(p-Base)*MiniScale;
 static V SnapPoint(V p)=>new V(Round(p.x),Round(p.y));
 void Compass(){
  Color night=new Color(.025f,.09f,.13f,.94f),gold=new Color(.98f,.78f,.4f);
  Box(frameMap.x,frameMap.y,frameMap.width,frameMap.height,night);
  GUI.color=new Color(.62f,.66f,.66f,1);
  Draw("Map",1165,90,96,144);GUI.color=Color.white;
  void Pin(V a,string name){
   V b=SnapPoint(MapPoint(Base+a));
   Label(name,1114,b.y-14,50,mobile?18:15);
   Box(b.x-4,b.y-4,9,9,night);Box(b.x-2,b.y-2,5,5,gold);
  }
  Pin(new V(768,340),"Điện");Pin(new V(768,1730),"Sân");
  V size=new V(640,360)*MiniScale/z;
  V left=SnapPoint(MapPoint(Center)-size),right=SnapPoint(MapPoint(Center)+size);
  float w=right.x-left.x,h=right.y-left.y;
  Box(left.x,left.y,w,1,gold);Box(left.x,right.y-1,w,1,gold);
  Box(left.x,left.y,1,h,gold);Box(right.x-1,left.y,1,h,gold);
  V at=SnapPoint(MapPoint(hero));
  void Dot(V a,int r,Color col){Box(Round(a.x)-r,Round(a.y)-r,2*r+1,2*r+1,col);}
  V unit=face.normalized;
  Color mint=new Color(.3f,1,.92f);
  Dot(at,5,night);
  for(int i=3;i<=10;i++)Dot(at+i*unit,2,night);
  for(int i=3;i<=10;i++)Dot(at+i*unit,1,mint);
  Dot(at,3,mint);Dot(at,1,night);
 }
}
