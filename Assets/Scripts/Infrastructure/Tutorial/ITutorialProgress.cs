using Galaxy.Data.Infrastructure;

namespace Galaxy.Infrastructure.Tutorial
{
    public interface ITutorialProgress
    {
        int CurrentStep { get; }

        bool IsCompleted(TutorialBlock block);

        void MarkCompleted(TutorialBlock block);

        void SetStep(int step);

        bool IsBoosterGranted(BoosterType type);

        void MarkBoosterGranted(BoosterType type);
    }
}
