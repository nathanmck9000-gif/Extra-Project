#if UNITY_EDITOR

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class CustomEditorSceneAdditions
{
    static CustomEditorSceneAdditions()
    {
        EditorSceneManager.sceneOpened += OnSceneOpened;
    }

    private static void OnSceneOpened(UnityEngine.SceneManagement.Scene scene, OpenSceneMode mode)
    {
        if (scene.path.Contains("/Initiator/") || scene.path.Contains("/UI/"))
            return;

        var mainCameraPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PersistentObjects/MainCamera.prefab");
        var mainCameraInstance = (GameObject)PrefabUtility.InstantiatePrefab(mainCameraPrefab);
        mainCameraInstance.hideFlags = HideFlags.DontSave;

        var eventSystemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PersistentObjects/EventSystem.prefab");
        var eventSystemInstance = (GameObject)PrefabUtility.InstantiatePrefab(eventSystemPrefab);
        eventSystemInstance.hideFlags = HideFlags.DontSave;
    }
}

#endif