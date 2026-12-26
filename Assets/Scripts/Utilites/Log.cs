using UnityEngine;

public static class Log
{
    public static bool Enabled = true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ApplyBuildLogging()
    {
        if (Debug.isDebugBuild)
            return;

        Enabled = false;
        Debug.unityLogger.logEnabled = false;
    }

    public static void Info(string message)
    {
        if (Enabled)
            Debug.Log(message);
    }

    public static void Warn(string message)
    {
        if (Enabled)
            Debug.LogWarning(message);
    }

    public static void Error(string message)
    {
        if (Enabled)
            Debug.LogError(message);
    }
}
