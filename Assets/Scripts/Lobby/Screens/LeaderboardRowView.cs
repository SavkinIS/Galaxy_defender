using Galaxy.Infrastructure.Leaderboards;
using Galaxy.Infrastructure.Localization;
using TMPro;
using UnityEngine;
using YG;

namespace Galaxy.Lobby.Screens
{
    public class LeaderboardRowView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _rankText;

        [SerializeField] private TMP_Text _nameText;

        [SerializeField] private TMP_Text _levelsText;

        [SerializeField] private ImageLoadYG _photoLoader;

        [SerializeField] private GameObject _defaultAvatar;

        public void Bind(LeaderboardEntry entry)
        {
            if (_rankText != null)
                _rankText.text = entry.Rank.ToString();

            if (_nameText != null)
                _nameText.text = entry.IsAnonymous
                    ? LocalizationService.Get(LocalizationKeys.Leaderboard.Anonymous)
                    : entry.Name;

            if (_levelsText != null)
                _levelsText.text = LocalizationService.Format(
                    LocalizationKeys.Leaderboard.LevelsFormat, entry.CompletedLevels);

            bool hasPhoto = !string.IsNullOrEmpty(entry.PhotoUrl);

            if (_defaultAvatar != null)
                _defaultAvatar.SetActive(!hasPhoto);

            if (_photoLoader == null)
                return;

            if (hasPhoto)
                _photoLoader.Load(entry.PhotoUrl);
            else
                _photoLoader.ClearTexture();
        }
    }
}
