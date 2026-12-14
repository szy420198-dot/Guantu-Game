#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace Guantu.Editor
{
    public static class GuantuSceneCreator
    {
        [MenuItem("Guantu/创建第一阶段启动场景")]
        public static void Create()
        {
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            new GameObject("GameManager").AddComponent<GameManager>();
            new GameObject("GameBootstrap").AddComponent<GameBootstrap>();
            var eventGO=new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
            EditorSceneManager.SaveScene(scene,"Assets/Scenes/Main.unity");
            var list=new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if(!list.Exists(s=>s.path=="Assets/Scenes/Main.unity")) list.Add(new EditorBuildSettingsScene("Assets/Scenes/Main.unity",true));
            EditorBuildSettings.scenes=list.ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("《官途》第一阶段场景已创建。");
        }
    }
}
#endif
