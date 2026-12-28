using System;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Galaxy.Infrastructure.Audio
{
    public sealed class SfxPlayer : ISfxPlayer, IDisposable
    {
        private const int SourceCount = 6;

        private const float SilenceThreshold = 0.0001f;

        private const string RootName = "[Audio] Sfx";

        private const string SourceNameFormat = "Sfx{0}";

        private readonly IAudioService _audio;

        private readonly SfxLibrary _library;

        private readonly AudioSource[] _sources = new AudioSource[SourceCount];

        private Transform _root;

        private int _nextSource;

        private bool _disposed;

        public SfxPlayer(IAudioService audio, SfxLibrary library)
        {
            _audio = audio;
            _library = library;
        }

        public void Play(SfxId id, float volumeScale = 1f)
        {
            if (id == SfxId.None || _disposed)
                return;

            var sfxVolume = _audio != null ? Mathf.Clamp01(_audio.SfxVolume) : 1f;

            if (sfxVolume <= SilenceThreshold)
                return;

            var clip = _library.GetClip(id);

            if (clip == null)
                return;

            var source = TakeSource();
            var pitchJitter = _library.GetPitchJitter(id);

            source.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);

            var volume = Mathf.Clamp01(_library.GetVolume(id) * Mathf.Clamp01(volumeScale) * sfxVolume);
            source.PlayOneShot(clip, volume);
        }

        public void Dispose()
        {
            _disposed = true;

            if (_root != null)
                Object.Destroy(_root.gameObject);

            _root = null;
        }

        private AudioSource TakeSource()
        {
            EnsureSources();

            for (var index = 0; index < _sources.Length; index++)
            {
                var candidate = _sources[index];

                if (candidate != null && !candidate.isPlaying)
                    return candidate;
            }

            var fallback = _sources[_nextSource];
            _nextSource = (_nextSource + 1) % _sources.Length;
            return fallback;
        }

        private void EnsureSources()
        {
            if (_sources[0] != null || _disposed)
                return;

            var rootObject = new GameObject(RootName);
            _root = rootObject.transform;
            Object.DontDestroyOnLoad(rootObject);

            for (var index = 0; index < _sources.Length; index++)
            {
                var sourceObject = new GameObject(string.Format(SourceNameFormat, index + 1));
                sourceObject.transform.SetParent(_root, false);

                var source = sourceObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = false;
                source.spatialBlend = 0f;
                source.ignoreListenerPause = true;

                _sources[index] = source;
            }
        }
    }
}
