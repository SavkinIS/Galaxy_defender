using System;
using System.Collections.Generic;
using Galaxy.Data.Infrastructure;

[Serializable]
public class SaveData
{
    public const int CurrentVersion = 3;
    public int Version = CurrentVersion;
    public int Level = 1;
    public int SoftValue;
    public Dictionary<BoosterType, int> Boosters = new();
    public long FirstLaunchUtc;
    public long LastDailyRewardUtc;
    public int LastEnemyTypeIndex = -1;
    public int LastEnemyTypeIndexLevel;
    public bool TutorialCompleted;
    public float MusicVolume = 1f;
    public float SfxVolume = 1f;
    public string Language = "";

    // Tutorial progress
    public int TutorialMask;
    public int TutorialStep;
    public int GrantedBoosters;

    // Paid content
    public bool NoAds;
    public List<string> PurchasedProducts = new();
}
