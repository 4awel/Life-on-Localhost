using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
[InitializeOnLoad]
static class StudioSetup {
 static StudioSetup(){EditorApplication.delayCall+=Init;}
 public static void Init(){
 if(EditorApplication.isPlayingOrWillChangePlaymode || System.IO.File.Exists("Assets/Studio.unity"))return;
 var data=ScriptableObject.CreateInstance<UniversalRendererData>();
 AssetDatabase.CreateAsset(data,"Assets/Renderer.asset");
 var pipe=UniversalRenderPipelineAsset.Create(data);
 pipe.shadowDistance=30;
 pipe.msaaSampleCount=4;
 AssetDatabase.CreateAsset(pipe,"Assets/StudioURP.asset");
 GraphicsSettings.defaultRenderPipeline=pipe;
 QualitySettings.renderPipeline=pipe;
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 new GameObject("Life on Localhost").AddComponent<Studio>();
 EditorSceneManager.SaveScene(scene,"Assets/Studio.unity");
 EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Studio.unity",true)};
 AssetDatabase.SaveAssets();
 }
}
