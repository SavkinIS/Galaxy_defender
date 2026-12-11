using Galaxy.Data.Infrastructure;

namespace Galaxy.Infrastructure.Tutorial
{
    public static class BoosterTutorialMap
    {
        public static TutorialBlock BlockFor(BoosterType type)
        {
            switch (type)
            {
                case BoosterType.DeleteColor:
                    return TutorialBlock.DeleteColor;

                case BoosterType.ExtraSlot:
                    return TutorialBlock.ExtraSlot;

                case BoosterType.EscapeSelected:
                    return TutorialBlock.Escape;

                case BoosterType.Volley:
                    return TutorialBlock.Volley;

                default:
                    return TutorialBlock.None;
            }
        }
    }
}
