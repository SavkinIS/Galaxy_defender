using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class WebGLBuildMenu
{
    private const string OutputPath = "Builds/WebGL";

    private const string YandexGamesTemplateName = "PROJECT:YandexGames";

    private const string LogPrefix = "[WebGLBuild]";

    private const int BytesPerMegabyte = 1024 * 1024;

    [MenuItem("Galaxy Defender/Собрать WebGL")]
    public static void BuildWebGL()
    {
        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL))
        {
            Debug.LogError(LogPrefix + " Не удалось переключиться на платформу WebGL.");
            return;
        }

        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.FullWithoutStacktrace;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.WebGL.threadsSupport = false;
        PlayerSettings.WebGL.template = YandexGamesTemplateName;
        PlayerSettings.runInBackground = false;

        var options = new BuildPlayerOptions
        {
            scenes = GetEnabledScenePaths(),
            locationPathName = OutputPath,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"{LogPrefix} Сборка завершилась с ошибкой: {report.summary.result}");
            return;
        }

        Debug.Log($"{LogPrefix} Сборка готова: {Path.GetFullPath(OutputPath)} ({report.summary.totalSize / BytesPerMegabyte} МБ)");
        EditorUtility.RevealInFinder(Path.GetFullPath(OutputPath));
    }

    private static string[] GetEnabledScenePaths()
    {
        var scenes = new List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled)
                scenes.Add(scene.path);
        }
        return scenes.ToArray();
    }
}
