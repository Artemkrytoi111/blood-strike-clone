// Страховка проекта: при открытии в редакторе проверяет, что активен
// Input System (код игрока использует Keyboard/Mouse из нового API),
// и добавляет сцену ApexArena в Build Settings, если её там нет.
using UnityEditor;
using UnityEngine;

namespace BloodStrikeClone.Editor
{
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        static ProjectSetup()
        {
            if (PlayerSettings.activeInputHandler != PlayerSettings.ActiveInputHandler.InputSystem)
            {
                PlayerSettings.activeInputHandler = PlayerSettings.ActiveInputHandler.InputSystem;
                Debug.Log("[ProjectSetup] Active Input Handler set to Input System.");
            }

            EnsureSceneInBuildSettings("Assets/Scenes/ApexArena.unity");
        }

        private static void EnsureSceneInBuildSettings(string scenePath)
        {
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (scene.path == scenePath)
                {
                    return;
                }
            }

            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes)
            {
                new EditorBuildSettingsScene(scenePath, true),
            };
            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log($"[ProjectSetup] Scene added to Build Settings: {scenePath}");
        }
    }
}
