namespace Galaxy.Infrastructure.Tutorial
{
    public sealed class TutorialStep
    {
        public TutorialStep(TutorialBlock block, int index, TutorialStepKind kind,
            string textKey, string fallback, TutorialTargetId target = TutorialTargetId.None,
            TutorialAction waitFor = TutorialAction.None, bool pausesGame = true)
        {
            Block = block;
            Index = index;
            Kind = kind;
            TextKey = textKey;
            Fallback = fallback;
            Target = target;
            WaitFor = waitFor;
            PausesGame = pausesGame;
        }

        public TutorialBlock Block { get; }

        public int Index { get; }

        public TutorialStepKind Kind { get; }

        public string TextKey { get; }

        public string Fallback { get; }

        public TutorialTargetId Target { get; }

        public TutorialAction WaitFor { get; }

        public bool PausesGame { get; }
    }
}
