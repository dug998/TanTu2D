using System.IO;
using UnityEditor.Media;
using UnityEngine;
public static class CourtFilm{
 public static void Encode(){
  var attr=new VideoTrackAttributes{frameRate=new MediaRational(24),width=1280,height=720,includeAlpha=false};
  using(var writer=new MediaEncoder(Path.GetFullPath("../QA/Stream.mp4"),attr)){
   var t=new Texture2D(1280,720,TextureFormat.RGB24,false);
   using(var rgba=new Unity.Collections.NativeArray<Color32>(1280*720,Unity.Collections.Allocator.Persistent))for(int i=0;i<720;i++){
    if(!t.LoadImage(File.ReadAllBytes("../tmp/Frame"+i.ToString("D3")+".png")))throw new System.Exception("Frame "+i);
    rgba.CopyFrom(t.GetPixels32());if(!writer.AddFrame(1280,720,5120,TextureFormat.RGBA32,rgba.Reinterpret<byte>(4)))throw new System.Exception("Encode "+i);
   }
  }
 }
}
