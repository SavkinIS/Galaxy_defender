using System;
using Galaxy.Infrastructure.Tutorial;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

public static class TutorialCheats
{
    private const string LogPrefix = "[TutorialCheat]";

    [MenuItem("Tools/Galaxy/Tutorial/Reset All", false, 300)]
    private static void ResetAll()
    {
        if (!TryLoad(out SaveData data, out ISaveStorage storage))
            return;

        data.TutorialMask = 0;
        data.TutorialStep = 0;
        data.GrantedBoosters = 0;
        data.TutorialCompleted = false;

        Write(data, storage);
        Debug.Log(LogPrefix + " Reset: mask=0, step=0, boosters=0");
    }

    [MenuItem("Tools/Galaxy/Tutorial/Complete All", false, 301)]
    private static void CompleteAll()
    {
        if (!TryLoad(out SaveData data, out ISaveStorage storage))
            return;

        data.TutorialMask = (int)TutorialBlock.All;
        data.TutorialStep = 0;

        Write(data, storage);
        Debug.Log($"{LogPrefix} Completed all blocks: mask={data.TutorialMask}");
    }

    [MenuItem("Tools/Galaxy/Tutorial/Show State", false, 302)]
    private static void ShowState()
    {
        if (!TryLoad(out SaveData data, out _))
            return;

        var mask = (TutorialBlock)data.TutorialMask;

        Debug.Log($"{LogPrefix} Mask={data.TutorialMask} ({mask}), " +
                  $"step={data.TutorialStep}, boosters={data.GrantedBoosters}");
    }

    private static void Write(SaveData data, ISaveStorage storage)
    {
        if (!storage.TryWrite(JsonConvert.SerializeObject(data)))
        {
            Debug.LogError(LogPrefix + " Failed to write save file");
            return;
        }

        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning(LogPrefix + " Play is running — " +
                             "the file will be overwritten from memory on exit");
        }
    }

    private static bool TryLoad(out SaveData data, out ISaveStorage storage)
    {
        storage = new FileSaveStorage();
        data = null;

        if (!storage.TryRead(out var content) || string.IsNullOrEmpty(content))
        {
            Debug.LogError(LogPrefix + " Save file not found. Run the game once");
            return false;
        }

        try
        {
            data = JsonConvert.DeserializeObject<SaveData>(content);
        }
        catch (Exception e)
        {
            Debug.LogError($"{LogPrefix} Save file is broken: {e}");
            return false;
        }

        if (data == null)
        {
            Debug.LogError(LogPrefix + " Save file is empty");
            return false;
        }

        return true;
    }
}
