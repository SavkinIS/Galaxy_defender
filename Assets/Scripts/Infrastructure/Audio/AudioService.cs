using System;
using UnityEngine;
using UnityEngine.Audio;

namespace Galaxy.Infrastructure.Audio
{
    public sealed class AudioService : IAudioService
    {
        private const float MinDecibels = -80f;

        private readonly ISaveService _saveService;
        private readonly AudioMixer _mixer;
        private readonly string _musicParameter;
        private readonly string _sfxParameter;

        public float MusicVolume { get; private set; }
        public float SfxVolume { get; private set; }

        public event Action<float> MusicVolumeChanged;
        public event Action<float> SfxVolumeChanged;

        public AudioService(ISaveService saveService, AudioMixer mixer = null,
            string musicParameter = "MusicVolume", string sfxParameter = "SfxVolume")
        {
            _saveService = saveService;
            _mixer = mixer;
            _musicParameter = musicParameter;
            _sfxParameter = sfxParameter;

            SaveData data = _saveService.GetSaveData();
            MusicVolume = Mathf.Clamp01(data.MusicVolume);
            SfxVolume = Mathf.Clamp01(data.SfxVolume);

            ApplyToMixer(_musicParameter, MusicVolume);
            ApplyToMixer(_sfxParameter, SfxVolume);
        }

        public void SetMusicVolume(float value)
        {
            float clamped = Mathf.Clamp01(value);

            if (Mathf.Approximately(clamped, MusicVolume))
                return;

            MusicVolume = clamped;
            _saveService.GetSaveData().MusicVolume = clamped;

            ApplyToMixer(_musicParameter, clamped);
            MusicVolumeChanged?.Invoke(clamped);
        }

        public void SetSfxVolume(float value)
        {
            float clamped = Mathf.Clamp01(value);

            if (Mathf.Approximately(clamped, SfxVolume))
                return;

            SfxVolume = clamped;
            _saveService.GetSaveData().SfxVolume = clamped;

            ApplyToMixer(_sfxParameter, clamped);
            SfxVolumeChanged?.Invoke(clamped);
        }

        public void Flush() => _saveService.Save();

        private void ApplyToMixer(string parameter, float linearVolume)
        {
            if (_mixer == null || string.IsNullOrEmpty(parameter))
                return;

            float decibels = linearVolume <= 0.0001f
                ? MinDecibels
                : Mathf.Log10(linearVolume) * 20f;

            _mixer.SetFloat(parameter, Mathf.Clamp(decibels, MinDecibels, 0f));
        }
    }
}
