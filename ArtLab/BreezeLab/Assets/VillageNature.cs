using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public sealed partial class Village {
 Material[] landMaterials;
 int[][] relief;
 readonly List<Transform> banks=new List<Transform>();
 static int WindLayer(string k){
  if(k=="Willow")return 3;
  if(k=="Oak"||k=="Pine"||k=="Cherry")return 2;
  if(k=="Herb"||k=="Reeds"||k=="Bush"||k=="Azalea")return 4;
  if(k=="Flag")return 5;
  if(k=="Bamboo")return 6;
  if(k=="Cascade")return 1;
  return k.StartsWith("Land",System.StringComparison.Ordinal)?0:-1;
 }
 void InitWeather(){
  var shader=Resources.Load<Shader>("StreamAndWind");
  landMaterials=new Material[8];
  for(int i=0;i<8;i++){
   var m=landMaterials[i]=new Material(shader);
   m.SetFloat("_Layer",i==7?1.7f:i);
   m.SetTexture("_Mask",art["WaterMask"]);
  }
  landMaterials[7].mainTexture=art["Bluff"];
  var lines=Resources.Load<TextAsset>("Banks").text.Trim().Split('\n');
  relief=new int[lines.Length][];
  for(int j=0;j<lines.Length;j++)relief[j]=System.Array.ConvertAll(lines[j].Split(','),int.Parse);
 }
 // Only foliage is subdivided. The lower vertices of the trunk stay fixed.
 static void Crown(UnityEngine.Sprite sprite,int n){
  var points=new V[(n+1)*(n+1)];var index=new ushort[n*n*6];
  int k=0;
  for(int y=0;y<=n;y++)for(int x=0;x<=n;x++){
   int a=y*(n+1)+x;
   points[a]=new V(x*sprite.rect.width/n,y*sprite.rect.height/n);
   if(x==n||y==n)continue;
   index[k++]=(ushort)a;index[k++]=(ushort)(a+n+1);index[k++]=(ushort)(a+1);
   index[k++]=(ushort)(a+1);index[k++]=(ushort)(a+n+1);index[k++]=(ushort)(a+n+2);
  }
  sprite.OverrideGeometry(points,index);
 }
 void CliffSection(int x,int foot,int w,int height,int sorting,bool flip){
  var go=new GameObject("Bank");
  int n=CeilToInt(w/9f);
  var mesh=new Mesh();var points=new Vector3[2*n+2];var uv=new V[points.Length];
  var color=new Color[points.Length];var tri=new int[n*6];
  int[] heights=relief[foot<1300?0:1];int q=0;
  float amber=.95f+.055f*Sin(x*4.37f);
  for(int j=0;j<=n;j++){
   float u=j/(float)n;
   int sx=RoundToInt(x+(u-.5f)*w);
   float sy=foot+heights[Clamp(sx,0,W-1)];
   float drop=height+8*Sin(sx*.018f)+4*Sin(sx*.037f);
   int a=j*2;
   points[a]=new Vector3(sx,-sy,0);
   points[a+1]=new Vector3(sx,drop-sy,0);
   float s=flip?1-u:u;
   uv[a]=new V(s,0);uv[a+1]=new V(s,1);
   color[a]=new Color(.81f*amber,.84f,.87f);
   color[a+1]=new Color(amber,1,.97f);
   if(j==n)continue;
   tri[q++]=a;tri[q++]=a+1;tri[q++]=a+2;
   tri[q++]=a+2;tri[q++]=a+1;tri[q++]=a+3;
   if(j%6==0)ShadowAt(sx,sy-1,158,50,6,.38f);
  }
  mesh.vertices=points;mesh.uv=uv;mesh.triangles=tri;mesh.colors=color;mesh.RecalculateBounds();
  go.AddComponent<MeshFilter>().sharedMesh=mesh;
  var mr=go.AddComponent<MeshRenderer>();mr.sharedMaterial=landMaterials[7];mr.sortingOrder=sorting;
  banks.Add(go.transform);
 }
 void Resident(Prop p,ref V a,float dt){
  float seed=a.x*.033f;
  bool elder=p.kind=="Elder";float span=elder?19:p.kind=="Student"?38:24;
  float period=elder?14.3f:9.8f+1.8f*Sin(seed);
  bool nearby=D(hero,a)<127&&alt<12;
  p.pace=MoveTowards(p.pace,nearby?0:1,dt*5);
  p.localTime+=dt*p.pace;
  float t=Repeat(p.localTime+seed,period);
  float dur=elder?2.34f:1.78f;
  float back=period*.56f;
  float leg=t<back?t:t-back;
  float walk=SmoothStep(-span,span,leg/dur);
  float stride=leg>=dur?0:p.pace*Sin(PI*leg/dur);
  float direction=t<back?1:-1;
  float along=walk*direction;
  a.x+=along;a.y+=along*.12f*Cos(seed);
  float step=leg*PI*(elder?2.45f:3.26f);
  bool glance=leg>dur+.67f&&leg<dur+1.65f;
  if(p.pace<.05f)direction=Abs(hero.x-a.x)>14?(hero.x>a.x?1:-1):(p.image.flipX?-1:1);
  else if(glance&&p.kind!="Student")direction=-direction;
  p.image.flipX=direction<0;
  p.image.sortingOrder=RoundToInt(a.y*3);
  float breathing=(1-stride)*(.45f+.48f*Sin(time*2.2f+seed));
  float rise=Abs(Sin(step))*1.72f*stride;
  Pose(p.image,a.x,a.y-rise,p.width,p.height+breathing);
  p.image.transform.localEulerAngles=new Vector3(0,0,stride*1.85f*Cos(step)+(glance&&p.pace>.95f?.6f:0));
  p.shadow.transform.position=new Vector3(a.x,-a.y,0);
 }
}
