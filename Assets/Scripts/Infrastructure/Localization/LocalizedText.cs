using TMPro;
using UnityEngine;
using VContainer;

namespace Galaxy.Infrastructure.Localization
{
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField] private TMP_Text _target;
        [SerializeField] private string _key;

        private ILocalizationService _localization;

        [Inject]
        public void Construct(ILocalizationService localization)
        {
            _localization = localization;

            if (_localization != null)
                _localization.Changed += OnLanguageChanged;

            Refresh();
        }

        private void OnDestroy()
        {
            if (_localization != null)
                _localization.Changed -= OnLanguageChanged;
        }

        private void OnLanguageChanged(Language language) => Refresh();

        private void Refresh()
        {
            if (_target == null || _localization == null)
                return;

            _target.text = _localization.Get(_key);
        }
    }
}
