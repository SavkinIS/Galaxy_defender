using System;

namespace Galaxy.Infrastructure.Tutorial
{
    [Flags]
    public enum TutorialBlock
    {
        None = 0,
        Core = 1 << 0,
        WaitingZones = 1 << 1,
        // 1 << 2 
        DeleteColor = 1 << 3,
        ExtraSlot = 1 << 4,
        Escape = 1 << 5,
        Volley = 1 << 6,

        AllBoosters = DeleteColor | ExtraSlot | Escape | Volley,

        All = Core | WaitingZones | DeleteColor | ExtraSlot | Escape | Volley
    }
}
