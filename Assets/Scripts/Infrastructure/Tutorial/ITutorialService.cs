using System;

namespace Galaxy.Infrastructure.Tutorial
{
    public interface ITutorialService
    {
        bool IsActive { get; }

        TutorialBlock ActiveBlock { get; }

        TutorialStep CurrentStep { get; }

        event Action<TutorialStep> StepChanged;

        event Action<TutorialBlock> BlockCompleted;
        
        bool TryStartBlock(TutorialBlock block);

        void Next();

        void ReportAction(TutorialAction action);

        void Cancel();
    }
}
