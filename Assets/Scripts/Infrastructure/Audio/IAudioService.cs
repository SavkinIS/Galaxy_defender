using System;

namespace Galaxy.Infrastructure.Audio
{
    public interface IAudioService
    {
        event Action<float> MusicVolumeChanged;

        event Action<float> SfxVolumeChanged;

        float MusicVolume { get; }

        float SfxVolume { get; }

        void SetMusicVolume(float value);

        void SetSfxVolume(float value);

        void Flush();
    }
}
