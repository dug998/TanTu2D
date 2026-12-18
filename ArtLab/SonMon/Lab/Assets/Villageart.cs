using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public sealed partial class Village {
 readonly Dictionary<string,Texture2D> tex=new Dictionary<string,Texture2D>();
 Texture2D Load(string key){
  var t=new Texture2D(2,2);t.LoadImage(Resources.Load<TextAsset>(key).bytes);return t;
 }
 Texture2D Cut(Texture2D t,string id,int x,int y,int w,int h,int height,int wind=0){
  int width=RoundToInt(w*height/(float)h);
  var u=new Texture2D(width,height,TextureFormat.RGBA32,false);
  var src=t.GetPixels32();var dst=new Color32[width*height];
  for(int j=0;j<height;j++)for(int i=0;i<width;i++){
   int a=0,r=0,g=0,b=0,n=0;
   for(int v=j*h/height;v<(j+1)*h/height;v++)
   for(int k=i*w/width;k<(i+1)*w/width;k++){
    int q=k;
    if(wind!=0 && v>110){
     var leaf=src[(t.height-y-h+v)*t.width+x+k];
     if(leaf.g>leaf.r || k<184 || k>377)
      q-=RoundToInt(wind*(v-110)*.021f);
    }
    n++;if(q<0||q>=w)continue;
    var c=src[(t.height-y-h+v)*t.width+x+q];
    a+=c.a;r+=c.r*c.a;g+=c.g*c.a;b+=c.b*c.a;
   }
   if(a>n*62)dst[j*width+i]=new Color32((byte)(r/a),(byte)(g/a),(byte)(b/a),255);
  }
  if(id=="Tile"||id=="Lawn")for(int j=0;j<dst.Length;j++){
   Color col=dst[j];float l=col.grayscale;
   dst[j]=id=="Tile"?Color.Lerp(new Color(.77f,.7f,.62f),col,.52f):Color.Lerp(new Color(l,l,l),col,.73f);
  }
  u.SetPixels32(dst);u.filterMode=FilterMode.Point;u.wrapMode=TextureWrapMode.Clamp;u.Apply();
  tex[id]=u;
  if(qa)System.IO.File.WriteAllBytes(folder+id+".png",u.EncodeToPNG());
  return u;
 }
 void Art(){
  var t=Load("Master");
  Cut(t,"Hall",122,53,866,486,325);
  for(int i=-1;i<=1;i++)Cut(t,"Pine"+(1+i),1004,70,532,468,220,i);
  int[] edge={32,211,394,582,765,951,1135,1320,1512};
  for(int i=0;i<8;i++)Cut(t,"Hero"+i,edge[i],681,edge[i+1]-edge[i],256,64);
  t=Load("Kit");
  Cut(t,"Step",24,37,375,360,150);Cut(t,"Rail",421,130,412,189,52);
  Cut(t,"Wood",932,36,221,364,73);Cut(t,"Light",116,428,189,388,92);
  Cut(t,"Flag",505,411,239,419,142);Cut(t,"Gate",842,420,403,394,278);
  Cut(t,"Rock",847,885,396,287,156);
  Cut(t,"Tile",43,862,332,331,154);Cut(t,"Lawn",463,866,323,320,160);
  t=Load("Ridge");
  Cut(t,"Books",12,29,592,443,290);Cut(t,"Pavilion",613,28,386,452,254);
  Cut(t,"Mist",1010,33,522,439,310);Cut(t,"Edge",67,509,395,492,260);
  Cut(t,"Falls",540,513,414,480,260);Cut(t,"Lotus",1013,572,481,366,224);
  var shadow=new Texture2D(64,32,TextureFormat.RGBA32,false);
  for(int i=0;i<64;i++)for(int j=0;j<32;j++)shadow.SetPixel(i,j,new Color(.09f,.09f,.12f,.48f*Clamp01(3-3*(Pow((i-32)/32f,2)+Pow((j-16)/16f,2)))));
  shadow.Apply();tex["Shade"]=shadow;
  var disc=new Texture2D(100,100,TextureFormat.RGBA32,false);
  for(int i=0;i<100;i++)for(int j=0;j<100;j++){
   float d=Sqrt(Pow(i-50,2)+Pow(j-50,2));disc.SetPixel(i,j,d>49?Color.clear:d>46?new Color(.9f,.76f,.48f):new Color(.045f,.13f,.17f,.84f));
  }
  disc.Apply();tex["Disc"]=disc;
 }
}
