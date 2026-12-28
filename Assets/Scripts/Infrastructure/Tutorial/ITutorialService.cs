using System;

namespace Galaxy.Infrastructure.Tutorial
{
    public interface ITutorialService
    {
        event Action<TutorialStep> StepChanged;

        event Action<TutorialBlock> BlockCompleted;

        bool IsActive { get; }

        TutorialBlock ActiveBlock { get; }

        TutorialStep CurrentStep { get; }

        bool TryStartBlock(TutorialBlock block);

        void Next();

        void ReportAction(TutorialAction action);

        void Cancel();
    }
}
