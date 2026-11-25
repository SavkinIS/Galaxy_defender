using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer.Unity;
using Random = UnityEngine.Random;

namespace Galaxy.Infrastructure.Parallax
{
    public sealed class ParallaxSystem : IParallaxSystem, IStartable, IDisposable
    {
        private const float DefaultSpeed = 1f;

        private readonly ParallaxViewHolder _globalHolder;
        private readonly ParallaxSettingSO _setting;
        private readonly string _lobbySceneName;

        private int _currentIndex = -1;
        private bool _levelWon;
        private bool _sequenceFinished;

        public ParallaxSystem(ParallaxViewHolder viewHolder, ParallaxSettingSO setting)
        {
            _globalHolder = viewHolder;
            _setting = setting;
            _lobbySceneName = BuildSettings.GetSceneName(SceneId.Lobby);
        }

        public void Start()
        {
            if (_globalHolder != null)
                _globalHolder.SetSpeedMultiplier(LobbySpeed);
            else
                Log.Error("[ParallaxSystem] ParallaxViewHolder was not injected, the global background is disabled");

            SceneManager.sceneLoaded += OnSceneLoaded;

            if (SceneManager.GetActiveScene().name == _lobbySceneName)
                EnterLobby();
            else
                ExitLobby();
        }

        public void MarkLevelWon()
        {
            _levelWon = true;
        }

        public void ShowNext()
        {
            Show(PickNextIndex());
        }

        public void Dispose()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private float LobbySpeed => _setting != null ? _setting.ParallaxSpeed : DefaultSpeed;

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == _lobbySceneName)
                EnterLobby();
            else
                ExitLobby();
        }

        private void EnterLobby()
        {
            RestoreGlobal();
            ApplyPendingChange();
        }
        
        private void ExitLobby()
        {
            if (_globalHolder == null)
                return;

            _globalHolder.HideAll();
            _globalHolder.SetVisible(false);
        }

        private void RestoreGlobal()
        {
            if (_globalHolder == null)
                return;

            _globalHolder.SetVisible(true);
            EnsureCameraController();
            _globalHolder.SetMotionSource(ParallaxMotionSource.Camera);

            if (_globalHolder.ActiveIndex < 0 && _currentIndex >= 0)
                Show(_currentIndex);
        }

        private void ApplyPendingChange()
        {
            if (_currentIndex < 0)
            {
                _levelWon = false;
                Show(PickNextIndex());
                return;
            }

            if (!_levelWon)
                return;

            _levelWon = false;
            Show(PickNextIndex());
        }

        private int PickNextIndex()
        {
            int count = _globalHolder != null ? _globalHolder.Count : 0;
            if (count == 0)
                return -1;

            if (_currentIndex < 0 || !_globalHolder.IsValidIndex(_currentIndex))
                return 0;

            if (!_sequenceFinished)
            {
                int next = _currentIndex + 1;
                if (next < count)
                    return next;

                if (_setting != null && !_setting.RandomAfterLast)
                    return 0;

                _sequenceFinished = true;
            }

            if (count == 1)
                return 0;

            int candidate = Random.Range(0, count - 1);
            return candidate >= _currentIndex ? candidate + 1 : candidate;
        }

        private void Show(int index)
        {
            if (_globalHolder == null || _globalHolder.Count == 0)
                return;

            if (!_globalHolder.IsValidIndex(index))
                index = 0;

            _globalHolder.Show(index);
            _currentIndex = index;
        }

        private static void EnsureCameraController()
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null)
                return;

            if (mainCamera.GetComponent<ParallaxMouseCamera>() == null)
                mainCamera.gameObject.AddComponent<ParallaxMouseCamera>();
        }
    }
}
