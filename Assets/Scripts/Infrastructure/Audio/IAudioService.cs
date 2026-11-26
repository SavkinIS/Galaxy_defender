using System;

namespace Galaxy.Infrastructure.Audio
{
    public interface IAudioService
    {
        float MusicVolume { get; }
        float SfxVolume { get; }

        event Action<float> MusicVolumeChanged;
        event Action<float> SfxVolumeChanged;

        void SetMusicVolume(float value);
        void SetSfxVolume(float value);

        void Flush();
    }
}
