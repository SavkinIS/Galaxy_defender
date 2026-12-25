namespace Galaxy.Infrastructure.Leaderboards
{
    public readonly struct LeaderboardEntry
    {
        public LeaderboardEntry(int rank, string name, int completedLevels,
            string photoUrl, bool isAnonymous, bool isCurrentPlayer)
        {
            Rank = rank;
            Name = name ?? string.Empty;
            CompletedLevels = completedLevels;
            PhotoUrl = photoUrl;
            IsAnonymous = isAnonymous;
            IsCurrentPlayer = isCurrentPlayer;
        }

        public int Rank { get; }

        public string Name { get; }

        public int CompletedLevels { get; }

        public string PhotoUrl { get; }

        public bool IsAnonymous { get; }

        public bool IsCurrentPlayer { get; }
    }
}
