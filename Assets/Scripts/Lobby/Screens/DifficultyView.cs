using Galaxy.Data.Levels;
using TMPro;
using UnityEngine;
namespace Galaxy.Lobby.Screens
{
    public class DifficultyView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _label;

        [Header("Label accent")]
        [SerializeField] private Color _normalColor;
        [SerializeField] private Color _hardColor;
        [SerializeField] private Color _veryHardColor;

        public void SetDifficulty( LevelBand band, string label)
        {
            if (_label != null)
            {
                _label.text = label;
                _label.color = ColorFor(band);
            }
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
