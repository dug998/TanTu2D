using System.IO;
using UnityEditor.Media;
using UnityEngine;
public static class CourtFilm{
 public static void Encode(){
  var attr=new VideoTrackAttributes{frameRate=new MediaRational(24),width=960,height=540,includeAlpha=false};
  using(var writer=new MediaEncoder(Path.GetFullPath("../BreezeQA/GioNui.mp4"),attr)){
   var t=new Texture2D(960,540,TextureFormat.RGB24,false);
   using(var rgba=new Unity.Collections.NativeArray<Color32>(960*540,Unity.Collections.Allocator.Persistent))for(int i=0;i<2304;i++){
    if(!t.LoadImage(File.ReadAllBytes("../tmp/bfilm/"+i.ToString("D4")+".jpg")))throw new System.Exception("Frame "+i);
    rgba.CopyFrom(t.GetPixels32());if(!writer.AddFrame(960,540,3840,TextureFormat.RGBA32,rgba.Reinterpret<byte>(4)))throw new System.Exception("Encode "+i);
   }
  }
 }
}
