using UnityEditor.SceneManagement;
using UnityEngine;
public static class StudioCheck{
 public static void Check(){
 StudioSetup.Init();
 EditorSceneManager.OpenScene("Assets/Studio.unity");
 var s=Object.FindFirstObjectByType<Studio>();
 s.SendMessage("Start");
 if(!GameObject.Find("LCD")||!GameObject.Find("Coffee")||!Camera.current&&GameObject.Find("View")==null)throw new System.Exception("Studio not initialized");
 Debug.Log("Studio room OK");
 }
}
