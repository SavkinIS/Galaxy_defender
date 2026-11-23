namespace Galaxy.Infrastructure.Parallax
{
    /// <summary>
    /// Global parallax background. Lives in the root scope and survives scene changes.
    /// </summary>
    public interface IParallaxSystem
    {
        /// <summary>Level was won: the next background will be picked when the Lobby is loaded.</summary>
        void MarkLevelWon();

        /// <summary>Switches to the next background immediately.</summary>
        void ShowNext();
    }
}
