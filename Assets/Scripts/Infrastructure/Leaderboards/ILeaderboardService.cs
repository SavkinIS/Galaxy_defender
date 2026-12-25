using System;
using System.Collections.Generic;

namespace Galaxy.Infrastructure.Leaderboards
{
    public interface ILeaderboardService
    {
        event Action<IReadOnlyList<LeaderboardEntry>> EntriesReceived;

        void RequestTop(int topCount, int aroundCount);

        void SubmitCompletedLevels(int completedLevels);
    }
}
