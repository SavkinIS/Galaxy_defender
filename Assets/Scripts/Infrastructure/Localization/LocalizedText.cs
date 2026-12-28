using TMPro;
using UnityEngine;

namespace Galaxy.Infrastructure.Localization
{
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField] private TMP_Text _target;

        [SerializeField] private string _key;

        private void Awake()
        {
            if (_target == null)
                _target = GetComponent<TMP_Text>();
        }

        private void OnEnable()
        {
            LocalizationService.Changed += OnLanguageChanged;
            Refresh();
        }

        private void OnDisable()
        {
            LocalizationService.Changed -= OnLanguageChanged;
        }

        private void OnLanguageChanged(Language language) => Refresh();

        private void Refresh()
        {
            if (_target == null)
                return;

            _target.text = LocalizationService.Get(_key);
        }
    }
}
