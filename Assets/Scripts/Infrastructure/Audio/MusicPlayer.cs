using System;
using UnityEngine;
using Object = UnityEngine.Object;
using VContainer.Unity;

namespace Galaxy.Infrastructure.Audio
{
    public sealed class MusicPlayer : IMusicPlayer, IStartable, IDisposable
    {
        private const string RootName = "[Audio] Music";

        private const string LogPrefix = "[MusicPlayer]";

        private readonly IAudioService _audio;

        private readonly AudioClip _clip;

        private Transform _root;

        private AudioSource _source;

        private bool _disposed;

        public MusicPlayer(IAudioService audio, AudioClip clip)
        {
            _audio = audio;
            _clip = clip;
        }

        public bool IsPlaying => _source != null && _source.isPlaying;

        public void Start()
        {
            if (_disposed)
                return;

            if (_clip == null)
            {
                Debug.LogWarning($"{LogPrefix} Background music clip is not assigned");
                return;
            }

            EnsureSource();

            _source.clip = _clip;
            _source.volume = _audio != null ? Mathf.Clamp01(_audio.MusicVolume) : 1f;

            if (_audio != null)
                _audio.MusicVolumeChanged += OnMusicVolumeChanged;

            _source.Play();
        }

        public void Play()
        {
            if (_source == null || _clip == null || _disposed)
                return;

            if (!_source.isPlaying)
                _source.Play();
        }

        public void Stop()
        {
            if (_source != null)
                _source.Stop();
        }

        public void Dispose()
        {
            _disposed = true;

            if (_audio != null)
                _audio.MusicVolumeChanged -= OnMusicVolumeChanged;

            if (_root != null)
                Object.Destroy(_root.gameObject);

            _root = null;
            _source = null;
        }

        private void OnMusicVolumeChanged(float volume)
        {
            if (_source != null)
                _source.volume = Mathf.Clamp01(volume);
        }

        private void EnsureSource()
        {
            if (_source != null || _disposed)
                return;

            var rootObject = new GameObject(RootName);
            _root = rootObject.transform;
            Object.DontDestroyOnLoad(rootObject);

            _source = rootObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.loop = true;
            _source.spatialBlend = 0f;
            _source.ignoreListenerPause = true;
        }
    }
}
