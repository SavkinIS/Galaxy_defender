using UnityEngine;
using UnityEngine.SceneManagement;

namespace Galaxy.Bootstrap
{
    public static class BootSceneLoader
    {
        private const string BootSceneName = "Boot";

        private const string LogPrefix = "[BootSceneLoader]";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootSceneStarted()
        {
            Scene activeScene = SceneManager.GetActiveScene();

            if (activeScene.name == BootSceneName)
                return;

            Log.Info($"{LogPrefix} Scene '{activeScene.name}' was started directly, loading '{BootSceneName}'");
            SceneManager.LoadScene(BootSceneName);
        }
    }
}
