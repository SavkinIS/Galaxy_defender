using System.Collections.Generic;
using Galaxy.Infrastructure.Localization;

namespace Galaxy.Infrastructure.Tutorial
{
    public static class TutorialStepCatalog
    {
        private static readonly Dictionary<TutorialBlock, TutorialStep[]> Steps =
            new Dictionary<TutorialBlock, TutorialStep[]>
            {
                [TutorialBlock.Core] = new[]
                {
                    Info(TutorialBlock.Core, 0, LocalizationKeys.Tutorial.CoreIntro,
                        "Корабли стоят на парковке. Их нужно отправить в бой."),

                    Info(TutorialBlock.Core, 1, LocalizationKeys.Tutorial.CoreTapShip,
                        "Нажми на корабль, у которого свободен путь к краю.",
                        TutorialTargetId.Ship),

                    Info(TutorialBlock.Core, 2, LocalizationKeys.Tutorial.CoreExit,
                        "Отправить можно только корабль, у которого путь к краю свободен.",
                        TutorialTargetId.Ship),

                    Info(TutorialBlock.Core, 3, LocalizationKeys.Tutorial.CoreTarget,
                        "Корабль стреляет в ближайший к краю блок своего цвета."),

                    Info(TutorialBlock.Core, 4, LocalizationKeys.Tutorial.CoreBlocked,
                        "Если ближайший блок другого цвета — стрелять нельзя. Сначала убери передний."),

                    Info(TutorialBlock.Core, 5, LocalizationKeys.Tutorial.CoreSlots,
                        "Одновременно в бою не больше пяти кораблей.",
                        TutorialTargetId.BattleSlots),

                    Info(TutorialBlock.Core, 6, LocalizationKeys.Tutorial.CoreWin,
                        "Уничтожь все блоки, чтобы победить."),

                    Info(TutorialBlock.Core, 7, LocalizationKeys.Tutorial.CoreSend,
                        "Отправь корабль в бой.",
                        TutorialTargetId.Ship)
                },

                [TutorialBlock.WaitingZones] = new[]
                {
                    Info(TutorialBlock.WaitingZones, 0, LocalizationKeys.Tutorial.WaitingAppear,
                        "Корабль без цели ждёт в зоне ожидания.",
                        TutorialTargetId.WaitingZones),

                    Info(TutorialBlock.WaitingZones, 1, LocalizationKeys.Tutorial.WaitingLimit,
                        "Зоны ожидания ограничены. Если мест нет — поражение.",
                        TutorialTargetId.WaitingZones),

                    Info(TutorialBlock.WaitingZones, 2, LocalizationKeys.Tutorial.WaitingUnlock,
                        "Закрытую зону можно открыть за рекламу.",
                        TutorialTargetId.WaitingZones)
                },

                [TutorialBlock.DeleteColor] = new[]
                {
                    Info(TutorialBlock.DeleteColor, 0, LocalizationKeys.Tutorial.BoosterDeleteColor,
                        "Выбери цвет — исчезнут все блоки этого цвета и корабли этого цвета.",
                        TutorialTargetId.BoosterPanel)
                },

                [TutorialBlock.ExtraSlot] = new[]
                {
                    Info(TutorialBlock.ExtraSlot, 0, LocalizationKeys.Tutorial.BoosterExtraSlot,
                        "Больше мест в бою: стреляют одновременно больше кораблей.",
                        TutorialTargetId.BoosterPanel)
                },

                [TutorialBlock.Escape] = new[]
                {
                    Info(TutorialBlock.Escape, 0, LocalizationKeys.Tutorial.BoosterEscape,
                        "Отправь корабль в бой, даже если выход закрыт или мест нет.",
                        TutorialTargetId.BoosterPanel)
                },

                [TutorialBlock.Volley] = new[]
                {
                    Info(TutorialBlock.Volley, 0, LocalizationKeys.Tutorial.BoosterVolley,
                        "Все корабли из зон ожидания стреляют разом, даже по закрытым блокам.",
                        TutorialTargetId.BoosterPanel)
                }
            };

        private static readonly TutorialBlock[] Order =
        {
            TutorialBlock.Core,
            TutorialBlock.WaitingZones,
            TutorialBlock.DeleteColor,
            TutorialBlock.ExtraSlot,
            TutorialBlock.Escape,
            TutorialBlock.Volley
        };

        public static IReadOnlyList<TutorialStep> Get(TutorialBlock block)
        {
            return Steps.TryGetValue(block, out var steps)
                ? steps
                : (IReadOnlyList<TutorialStep>)System.Array.Empty<TutorialStep>();
        }

        public static int Count(TutorialBlock block) 
            => Get(block).Count;
        
        public static int GetOffset(TutorialBlock block)
        {
            var offset = 0;

            for (var i = 0; i < Order.Length; i++)
            {
                if (Order[i] == block)
                    return offset;

                offset += Count(Order[i]);
            }

            return offset;
        }

        private static TutorialStep Info(TutorialBlock block, int index, string key, string fallback,
            TutorialTargetId target = TutorialTargetId.None, bool pausesGame = true)
        {
            return new TutorialStep(block, index, TutorialStepKind.Info, key, fallback, target,
                TutorialAction.None, pausesGame);
        }

        private static TutorialStep Action(TutorialBlock block, int index, string key, string fallback,
            TutorialTargetId target, TutorialAction waitFor)
        {
            return new TutorialStep(block, index, TutorialStepKind.Action, key, fallback, target, waitFor);
        }
    }
}
