using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer.Unity;
using Random = UnityEngine.Random;

namespace Galaxy.Infrastructure.Parallax
{
    /// <summary>
    /// Owns the parallax background selection. Created once in the root scope, it works with the
    /// single <see cref="ParallaxViewHolder"/> instance that survives scene changes and only
    /// switches the background when the player won and returned to the Lobby.
    /// </summary>
    public sealed class ParallaxSystem : IParallaxSystem, IStartable, IDisposable
    {
        private const float DefaultSpeed = 1f;

        private readonly ParallaxViewHolder _viewHolder;
        private readonly ParallaxSettingSO _setting;
        private readonly string _lobbySceneName;
        private readonly string _gameSceneName;

        private int _currentIndex = -1;
        private bool _levelWon;
        private bool _sequenceFinished;

        public ParallaxSystem(ParallaxViewHolder viewHolder, ParallaxSettingSO setting)
        {
            _viewHolder = viewHolder;
            _setting = setting;
            _lobbySceneName = BuildSettings.GetSceneName(SceneId.Lobby);
            _gameSceneName = BuildSettings.GetSceneName(SceneId.Game);
        }

        public void Start()
        {
            if (_viewHolder == null)
            {
                Log.Error("[ParallaxSystem] ParallaxViewHolder was not injected, parallax is disabled");
                return;
            }

            _viewHolder.SetSpeedMultiplier(_setting != null ? _setting.ParallaxSpeed : DefaultSpeed);
            SceneManager.sceneLoaded += OnSceneLoaded;

            string activeScene = SceneManager.GetActiveScene().name;
            if (activeScene == _lobbySceneName)
            {
                ApplyLobbyMotion();
                ApplyPendingChange();
            }
            else if (activeScene == _gameSceneName)
            {
                ApplyGameMotion();
            }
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

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == _lobbySceneName)
            {
                ApplyLobbyMotion();
                ApplyPendingChange();
                return;
            }

            if (scene.name == _gameSceneName)
                ApplyGameMotion();
        }

        /// <summary>The lobby follows the camera, so the effect reacts to mouse movement.</summary>
        private void ApplyLobbyMotion()
        {
            EnsureCameraController();
            _viewHolder.SetMotionSource(ParallaxMotionSource.Camera);
        }

        /// <summary>The game scene drives the background itself: no camera is required.</summary>
        private void ApplyGameMotion()
        {
            if (_setting != null)
                _viewHolder.SetAutoScroll(_setting.GameScrollDirection, _setting.GameScrollSpeed);

            ParallaxMotionSource source = _setting != null
                ? _setting.GameMotionSource
                : ParallaxMotionSource.AutoScroll;

            _viewHolder.SetMotionSource(source);

            // The scene may be started directly in the editor, before the lobby picked a background.
            if (_currentIndex < 0)
                Show(PickNextIndex());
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

        /// <summary>
        /// Walks through the backgrounds in order and, once the last one is reached,
        /// picks a random one that differs from the current background.
        /// </summary>
        private int PickNextIndex()
        {
            int count = _viewHolder.Count;
            if (count == 0)
                return -1;

            if (_currentIndex < 0)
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

            // Random over the "count - 1" variants that differ from the current one.
            int candidate = Random.Range(0, count - 1);
            return candidate >= _currentIndex ? candidate + 1 : candidate;
        }

        private void Show(int index)
        {
            if (index < 0)
                return;

            _viewHolder.Show(index);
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
