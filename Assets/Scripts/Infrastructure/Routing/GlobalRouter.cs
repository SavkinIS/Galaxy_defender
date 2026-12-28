using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Galaxy.Infrastructure.Routing
{
    public class GlobalRouter : MonoBehaviour, IGlobalRouter
    {
        private const float LoadingDelaySeconds = 1f;

        private bool _loadingInProcess;

        private bool _isSuccess;

        public event Action OnSceneStartLoading;

        public event Action<bool> OnSceneLoaded;

        public event Action<float> OnSceneProgressChanged;

        public void ChangeScene(SceneId sceneToLoad)
        {
            if (_loadingInProcess)
                return;

            StartCoroutine(ChangeSceneRoutine(sceneToLoad));
        }

        private static IEnumerator WaitUnscaled(float seconds)
        {
            float elapsed = 0f;

            while (elapsed < seconds)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        private IEnumerator ChangeSceneRoutine(SceneId sceneToLoad)
        {
            _loadingInProcess = true;
            _isSuccess = false;

            OnSceneStartLoading?.Invoke();
            yield return WaitUnscaled(LoadingDelaySeconds);

            AsyncOperation operation = null;

            try
            {
                string sceneName = BuildSettings.GetSceneName(sceneToLoad);
                operation = SceneManager.LoadSceneAsync(sceneName);

                if (operation == null)
                {
                    throw new NullReferenceException($"Cannot load scene '{sceneToLoad}'");
                }
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                operation = null;
            }

            if (operation != null)
            {
                while (!operation.isDone)
                {
                    OnSceneProgressChanged?.Invoke(operation.progress);
                    yield return null;
                }

                _isSuccess = true;
                yield return WaitUnscaled(LoadingDelaySeconds);
            }

            _loadingInProcess = false;
            OnSceneLoaded?.Invoke(_isSuccess);
            _isSuccess = false;
        }
    }
}
