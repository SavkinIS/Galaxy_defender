using System;
using System.Collections.Generic;
using UnityEngine;
using YG;
using YG.Utils.LB;

namespace Galaxy.Infrastructure.Leaderboards
{
    public sealed class YandexLeaderboardService : ILeaderboardService, IDisposable
    {
        private const string PhotoSize = "small";

        private const string LeaderboardName = "Leaderboard";

        private const string PlaceholderAvatarPath = "/avatar/0/";

        private const string UrlSchemePrefix = "http";

        public YandexLeaderboardService()
        {
            YG2.onGetLeaderboard += HandleLeaderboard;
        }

        public event Action<IReadOnlyList<LeaderboardEntry>> EntriesReceived;

        public void RequestTop(int topCount, int aroundCount)
        {
            YG2.GetLeaderboard(LeaderboardName, Mathf.Max(1, topCount),
                Mathf.Max(0, aroundCount), PhotoSize);
        }

        public void SubmitCompletedLevels(int completedLevels)
        {
            YG2.SetLeaderboard(LeaderboardName, Mathf.Max(0, completedLevels));
        }

        public void Dispose()
        {
            YG2.onGetLeaderboard -= HandleLeaderboard;
        }

        private static IReadOnlyList<LeaderboardEntry> BuildEntries(LBData data)
        {
            var entries = new List<LeaderboardEntry>();

            if (data.entries == InfoYG.NO_DATA || data.players == null)
                return entries;

            string currentPlayerId = YG2.player != null ? YG2.player.id : null;

            for (int i = 0; i < data.players.Length; i++)
            {
                LBPlayerData player = data.players[i];

                if (player == null)
                    continue;

                bool isAnonymous = string.IsNullOrEmpty(player.name) || player.name == InfoYG.ANONYMOUS;
                bool isCurrent = !string.IsNullOrEmpty(currentPlayerId) && player.uniqueID == currentPlayerId;

                entries.Add(new LeaderboardEntry(
                    player.rank > 0 ? player.rank : i + 1,
                    player.name,
                    Mathf.Max(0, player.score),
                    ResolvePhotoUrl(player.photo, isAnonymous),
                    isAnonymous,
                    isCurrent));
            }

            return entries;
        }

        private static string ResolvePhotoUrl(string photo, bool isAnonymous)
        {
            if (isAnonymous || string.IsNullOrEmpty(photo))
                return null;

            if (photo == InfoYG.ANONYMOUS || photo == InfoYG.NO_DATA)
                return null;

            if (photo.Contains(PlaceholderAvatarPath))
                return null;

            if (!photo.StartsWith(UrlSchemePrefix, StringComparison.OrdinalIgnoreCase))
                return null;

            return photo;
        }

        private void HandleLeaderboard(LBData data)
        {
            if (data == null || data.technoName != LeaderboardName)
                return;

            EntriesReceived?.Invoke(BuildEntries(data));
        }
    }
}
