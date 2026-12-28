namespace Galaxy.Infrastructure.Audio
{
    public interface IMusicPlayer
    {
        bool IsPlaying { get; }

        void Play();

        void Stop();
    }
}
