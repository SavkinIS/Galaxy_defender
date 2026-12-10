using Galaxy.Data.Infrastructure;

namespace Galaxy.Infrastructure.Tutorial
{
    public sealed class TutorialProgress : ITutorialProgress
    {
        private readonly ISaveService _saveService;

        public TutorialProgress(ISaveService saveService)
        {
            _saveService = saveService;
        }

        private SaveData Data => _saveService.GetSaveData();

        public int CurrentStep => Data.TutorialStep;

        public bool IsCompleted(TutorialBlock block)
        {
            return (Data.TutorialMask & (int)block) == (int)block;
        }

        public void MarkCompleted(TutorialBlock block)
        {
            if (IsCompleted(block))
                return;

            Data.TutorialMask |= (int)block;
            _saveService.Save();
        }

        public void SetStep(int step)
        {
            if (Data.TutorialStep == step)
                return;

            Data.TutorialStep = step;
            _saveService.Save();
        }

        public bool IsBoosterGranted(BoosterType type)
        {
            return (Data.GrantedBoosters & BoosterBit(type)) != 0;
        }

        public void MarkBoosterGranted(BoosterType type)
        {
            var bit = BoosterBit(type);

            if ((Data.GrantedBoosters & bit) != 0)
                return;

            Data.GrantedBoosters |= bit;
            _saveService.Save();
        }

        private static int BoosterBit(BoosterType type)
        {
            return 1 << (int)type;
        }
    }
}
