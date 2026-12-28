using System;

namespace Galaxy.Infrastructure.Platform
{
    public interface IPlatformService
    {
        event Action Ready;

        bool IsReady { get; }

        string Language { get; }

        bool IsMobile { get; }

        void NotifyGameReady();
    }
}
