using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class StudioProbe
{
    public static void Check()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var marker = new GameObject("BridgeProbe");
        marker.transform.position = new Vector3(3, 4, 0);
        if (!scene.isLoaded || scene.rootCount != 1 || marker.transform.position.magnitude != 5)
            throw new System.InvalidOperationException("Scene smoke failed");
        File.WriteAllText(Path.Combine(Application.dataPath, "../probe.txt"),
            Application.unityVersion + " scene=1 magnitude=5");
    }
}
