namespace Galaxy.Infrastructure.Audio
{
    public interface ISfxPlayer
    {
        void Play(SfxId id, float volumeScale = 1f);
    }
}
