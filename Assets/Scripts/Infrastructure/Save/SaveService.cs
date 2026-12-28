using System;

public class SaveService  : ISaveService
{
   private const int TutorialCompletedMigrationVersion = 3;

   private const string LogPrefix = "[SaveService]";

   private readonly ISaveStorage _fileSaveStorage;

   private SaveData _saveData = new SaveData();

   public SaveService(ISaveStorage  fileSaveStorage)
   {
      _fileSaveStorage = fileSaveStorage;

      Load();
   }

   public SaveData GetSaveData()
   {
      return _saveData;
   }

   public void Load()
   {
      if (!_fileSaveStorage.TryRead(out var content) || string.IsNullOrEmpty(content))
      {
         CreateNew();
         return;
      }
      try
      {
         SaveData data = Newtonsoft.Json.JsonConvert.DeserializeObject<SaveData>(content);
         
         if (data == null)
         {
            CreateNew();
            return;
         }
         
         Migrate(data);
         _saveData = data;
      }
      catch (Exception e)
      {
         Log.Error($"{LogPrefix} Save file is broken, creating new: {e}");
         CreateNew();
      }
   }

   public void Save()
   {
      if (_saveData == null)
      {
         Log.Error($"{LogPrefix} Save skipped: save data is not loaded");
         return;
      }

      string json = Newtonsoft.Json.JsonConvert.SerializeObject(_saveData);
      if (!_fileSaveStorage.TryWrite(json))
         Log.Error($"{LogPrefix} Failed to write save file");
   }

   private void Migrate(SaveData data)
   {
      if (data.Version < TutorialCompletedMigrationVersion && data.TutorialCompleted)
         data.TutorialMask = (int)Galaxy.Infrastructure.Tutorial.TutorialBlock.All;

      if (data.Version < SaveData.CurrentVersion)
         data.Version = SaveData.CurrentVersion;
   }

   private void CreateNew()
   {
      _saveData = new SaveData();
      _saveData.FirstLaunchUtc = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
      Save();
   }
}