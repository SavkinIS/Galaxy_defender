using System;

public static class BuildSettings
{
    private const string BootSceneName = "Boot";

    private const string LobbySceneName = "Lobby";

    private const string GameSceneName = "Game";

    public static string GetSceneName(SceneId sceneId)
    {
        return sceneId switch
        {
            SceneId.Boot => BootSceneName,
            SceneId.Lobby => LobbySceneName,
            SceneId.Game => GameSceneName,
            _ => throw new ArgumentOutOfRangeException(nameof(sceneId), sceneId, null)
        };
    }
}