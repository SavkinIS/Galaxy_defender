using System.Collections.Generic;

namespace Galaxy.Infrastructure.Tutorial
{
    public static class TutorialStepCatalog
    {
        private static readonly Dictionary<TutorialBlock, TutorialStep[]> Steps =
            new Dictionary<TutorialBlock, TutorialStep[]>
            {
                [TutorialBlock.Core] = new[]
                {
                    Info(TutorialBlock.Core, 0, "tutorial.core.intro",
                        "Корабли стоят на парковке. Их нужно отправить в бой."),

                    Info(TutorialBlock.Core, 1, "tutorial.core.tap_ship",
                        "Нажми на корабль, у которого свободен путь к краю.",
                        TutorialTargetId.Ship),

                    Info(TutorialBlock.Core, 2, "tutorial.core.exit",
                        "Отправить можно только корабль, у которого путь к краю свободен.",
                        TutorialTargetId.Ship),

                    Info(TutorialBlock.Core, 3, "tutorial.core.target",
                        "Корабль стреляет в ближайший к краю блок своего цвета."),

                    Info(TutorialBlock.Core, 4, "tutorial.core.blocked",
                        "Если ближайший блок другого цвета — стрелять нельзя. Сначала убери передний."),

                    Info(TutorialBlock.Core, 5, "tutorial.core.slots",
                        "Одновременно в бою не больше пяти кораблей.",
                        TutorialTargetId.BattleSlots),

                    Info(TutorialBlock.Core, 6, "tutorial.core.win",
                        "Уничтожь все блоки, чтобы победить."),

                    Info(TutorialBlock.Core, 7, "tutorial.core.send",
                        "Отправь корабль в бой.",
                        TutorialTargetId.Ship)
                },

                [TutorialBlock.WaitingZones] = new[]
                {
                    Info(TutorialBlock.WaitingZones, 0, "tutorial.waiting.appear",
                        "Корабль без цели ждёт в зоне ожидания.",
                        TutorialTargetId.WaitingZones),

                    Info(TutorialBlock.WaitingZones, 1, "tutorial.waiting.limit",
                        "Зоны ожидания ограничены. Если мест нет — поражение.",
                        TutorialTargetId.WaitingZones),

                    Info(TutorialBlock.WaitingZones, 2, "tutorial.waiting.unlock",
                        "Закрытую зону можно открыть за рекламу.",
                        TutorialTargetId.WaitingZones)
                },

                [TutorialBlock.DeleteColor] = new[]
                {
                    Info(TutorialBlock.DeleteColor, 0, "tutorial.booster.delete_color",
                        "Выбери цвет — исчезнут все блоки этого цвета и корабли этого цвета.",
                        TutorialTargetId.BoosterPanel)
                },

                [TutorialBlock.ExtraSlot] = new[]
                {
                    Info(TutorialBlock.ExtraSlot, 0, "tutorial.booster.extra_slot",
                        "Больше мест в бою: стреляют одновременно больше кораблей.",
                        TutorialTargetId.BoosterPanel)
                },

                [TutorialBlock.Escape] = new[]
                {
                    Info(TutorialBlock.Escape, 0, "tutorial.booster.escape",
                        "Отправь корабль в бой, даже если выход закрыт или мест нет.",
                        TutorialTargetId.BoosterPanel)
                },

                [TutorialBlock.Volley] = new[]
                {
                    Info(TutorialBlock.Volley, 0, "tutorial.booster.volley",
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
