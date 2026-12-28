using Galaxy.Data.Levels;
using Galaxy.Infrastructure.Localization;
using TMPro;
using UnityEngine;
namespace Galaxy.Lobby.Screens
{
    public class DifficultyView : MonoBehaviour
    {
        private const string LabelAccentHeader = "Label accent";

        [SerializeField] private TMP_Text _label;

        [Header(LabelAccentHeader)]
        [SerializeField] private Color _normalColor;

        [SerializeField] private Color _hardColor;

        [SerializeField] private Color _veryHardColor;

        private LevelBand _band = LevelBand.Normal;

        private void OnEnable()
        {
            LocalizationService.Changed += OnLanguageChanged;

            if (LocalizationService.IsInitialized)
                RefreshLabel();
        }

        private void OnDisable()
        {
            LocalizationService.Changed -= OnLanguageChanged;
        }

        public void SetDifficulty( LevelBand band, string label)
        {
            _band = band;

            if (_label == null)
                return;

            _label.text = label;
            _label.color = ColorFor(band);
        }

        private static string DifficultyKey(LevelBand band)
        {
            switch (band)
            {
                case LevelBand.Hard:
                    return LocalizationKeys.Difficulty.Hard;
                case LevelBand.VeryHard:
                    return LocalizationKeys.Difficulty.VeryHard;
                default:
                    return LocalizationKeys.Difficulty.Normal;
            }
        }

        private void OnLanguageChanged(Language language)
        {
            if (LocalizationService.IsInitialized)
                RefreshLabel();
        }

        private void RefreshLabel()
        {
            if (_label == null)
                return;

            _label.text = LocalizationService.Get(DifficultyKey(_band));
        }

        private Color ColorFor(LevelBand band)
        {
            switch (band)
            {
                case LevelBand.Hard:
                    return _hardColor;
                case LevelBand.VeryHard:
                    return _veryHardColor;
                default:
                    return _normalColor;
            }
        }
    }
}
