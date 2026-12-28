using UnityEngine;
using VContainer;

public sealed class SaveOnExitHandler : MonoBehaviour
{
    private const string QuitReason = "quit";

    private const string PauseReason = "pause";

    private const string FocusLostReason = "focus lost";

    private const string LogPrefix = "[SaveOnExit]";

    private ISaveService _saveService;

    private void OnApplicationQuit()
    {
        Save(QuitReason);
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            Save(PauseReason);
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            Save(FocusLostReason);
    }

    [Inject]
    public void Construct(ISaveService saveService)
    {
        _saveService = saveService;
    }

    private void Save(string reason)
    {
        if (_saveService == null)
        {
            Log.Error($"{LogPrefix} Save skipped ({reason}): ISaveService is not injected");
            return;
        }

        Log.Info($"{LogPrefix} Save before {reason}");
        _saveService.Save();
    }
}
