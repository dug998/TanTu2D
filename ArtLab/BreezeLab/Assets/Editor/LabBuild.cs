using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;
public static class LabBuild {
 public static void Make(){
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var cam=new GameObject("Village").AddComponent<Camera>();
  cam.orthographic=true;
  cam.clearFlags=CameraClearFlags.SolidColor;
  cam.backgroundColor=Color.black;
  cam.gameObject.AddComponent<AudioListener>();
  cam.gameObject.AddComponent<Village>();
  new GameObject("Sprite Material").AddComponent<SpriteRenderer>();string path="Assets/Village.unity";
  EditorSceneManager.SaveScene(scene,path);
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
  PlayerSettings.companyName="TanTuArtLab";
  PlayerSettings.productName="Tán Tu • Làng tân thủ · Gió núi";
  PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
  PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
  PlayerSettings.resizableWindow=true;
  PlayerSettings.runInBackground=false;
  var dir=Path.GetFullPath("../Breeze");
  Directory.CreateDirectory(dir);
  var result=BuildPipeline.BuildPlayer(new[]{path},dir+"/TanTu.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(result.summary.result!=BuildResult.Succeeded)throw new System.Exception("Build failed");
 }
}
