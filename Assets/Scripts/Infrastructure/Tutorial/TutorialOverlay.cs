using System.Collections;
using Galaxy.Infrastructure.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Galaxy.Infrastructure.Tutorial
{
    public sealed class TutorialOverlay : MonoBehaviour
    {
        [Header("Root")]
        [SerializeField] private CanvasGroup _canvasGroup;

        [SerializeField] private GameObject _background;
        [SerializeField] private GameObject _nextRoot;
        [SerializeField] private Button _nextButton;
        [SerializeField] private GameObject _textHolder;

        [SerializeField] private TMP_Text _text;
        [SerializeField] private GameObject _arrow;

        [SerializeField] private float _arrowOffset = 150f;
       
        [SerializeField] private float _fadeDuration = 0.3f;

        [SerializeField] private float _hintDelay = 20f;
        [SerializeField] private float _hintPulseScale = 1.25f;

        private ITutorialService _tutorial;
        private ILocalizationService _localization;
        private ITutorialTargetRegistry _targets;

        private TutorialStep _currentStep;
        private float _stepTimer;
        private bool _hintStarted;
        private Coroutine _pulseCoroutine;
        private Coroutine _fadeCoroutine;

        [Inject]
        public void Construct(ITutorialService tutorial, ILocalizationService localization,
            ITutorialTargetRegistry targets)
        {
            _tutorial = tutorial;
            _localization = localization;
            _targets = targets;
        }

        private void Start()
        {
            if (_nextButton != null)
                _nextButton.onClick.AddListener(OnNext);

            if (_tutorial != null)
            {
                _tutorial.StepChanged += OnStepChanged;
                _tutorial.BlockCompleted += OnBlockCompleted;
            }

            if (_tutorial != null && _tutorial.IsActive)
                OnStepChanged(_tutorial.CurrentStep);
            else
                Hide();
        }

        private void OnDestroy()
        {
            if (_nextButton != null)
                _nextButton.onClick.RemoveListener(OnNext);

            if (_tutorial != null)
            {
                _tutorial.StepChanged -= OnStepChanged;
                _tutorial.BlockCompleted -= OnBlockCompleted;
            }
        }

        private void OnNext()
        {
            _tutorial?.Next();
        }

        private void Update()
        {
            FollowTarget();

            if (_hintStarted || _hintDelay <= 0f)
                return;

            if (_currentStep == null || _currentStep.Kind != TutorialStepKind.Action)
                return;

            _stepTimer += Time.unscaledDeltaTime;

            if (_stepTimer < _hintDelay)
                return;

            _hintStarted = true;

            StopPulse();
            _pulseCoroutine = StartCoroutine(PulseArrow());
        }

        /// <summary>
        /// Стрелка каждый кадр держится за целью: корабли едут по парковке,
        /// а панели магазина пересобираются.
        /// </summary>
        private void FollowTarget()
        {
            if (_currentStep == null || _arrow == null)
                return;

            PlaceArrow(_currentStep.Target);
        }

        private void ResetHint(TutorialStep step)
        {
            _currentStep = step;
            _stepTimer = 0f;
            _hintStarted = false;

            StopPulse();
        }

        private void StopPulse()
        {
            if (_pulseCoroutine == null)
                return;

            StopCoroutine(_pulseCoroutine);
            _pulseCoroutine = null;

            if (_arrow != null)
                _arrow.transform.localScale = Vector3.one;
        }

        /// <summary>
        /// Игрок долго не делает шаг: подсвечиваем стрелку. Время неигровое,
        /// поэтому пульсация работает и при остановленной игре.
        /// </summary>
        private IEnumerator PulseArrow()
        {
            if (_arrow == null)
                yield break;

            var baseScale = _arrow.transform.localScale;
            const int pulses = 4;
            const float pulseDuration = 0.45f;

            for (var pulse = 0; pulse < pulses; pulse++)
            {
                var elapsed = 0f;

                while (elapsed < pulseDuration)
                {
                    elapsed += Time.unscaledDeltaTime;

                    var wave = Mathf.Sin(Mathf.Clamp01(elapsed / pulseDuration) * Mathf.PI);
                    _arrow.transform.localScale = baseScale * (1f + (_hintPulseScale - 1f) * wave);

                    yield return null;
                }

                _arrow.transform.localScale = baseScale;

                yield return new WaitForSecondsRealtime(0.25f);
            }

            _pulseCoroutine = null;
        }

        private void OnStepChanged(TutorialStep step)
        {
            if (step == null)
            {
                Hide();
                return;
            }

            ResetHint(step);

            var isInfo = step.Kind == TutorialStepKind.Info;

            if (TextHolder != null)
                TextHolder.SetActive(false);

            if (_nextRoot != null)
                _nextRoot.SetActive(false);

            if (_nextButton != null)
                _nextButton.gameObject.SetActive(false);

            if (_text != null)
                _text.text = Resolve(step);

            if (_background != null)
                _background.SetActive(isInfo);

            PlaceArrow(step.Target);

            Show(isInfo);
        }

        private void OnBlockCompleted(TutorialBlock block)
        {
            Hide();
        }

        /// <summary>
        /// Контейнер текста: назначенный в инспекторе, а если поле пустое — сам TMP-объект.
        /// Так подсказка скрывается и без отдельной привязки в префабе.
        /// </summary>
        private GameObject TextHolder =>
            _textHolder != null ? _textHolder : (_text != null ? _text.gameObject : null);

        private string Resolve(TutorialStep step)
        {
            if (_localization == null || string.IsNullOrEmpty(step.TextKey))
                return step.Fallback;

            var text = _localization.Get(step.TextKey);

            return string.IsNullOrEmpty(text) || text == step.TextKey
                ? step.Fallback
                : text;
        }

        private void PlaceArrow(TutorialTargetId id)
        {
            if (_arrow == null)
                return;

            var target = _targets != null ? _targets.Get(id) : null;

            if (target == null)
            {
                if (_arrow.activeSelf)
                    _arrow.SetActive(false);

                return;
            }

            if (!_arrow.activeSelf)
                _arrow.SetActive(true);

            _arrow.transform.position = target.position + Vector3.up * _arrowOffset;
        }

        private void Show(bool blockRaycasts)
        {
            if (_canvasGroup == null)
                return;

            _canvasGroup.blocksRaycasts = blockRaycasts;
            _canvasGroup.interactable = blockRaycasts;

            StopFade();

            if (_fadeDuration <= 0f)
            {
                _canvasGroup.alpha = 1f;
                RevealPopup();
                return;
            }

            _fadeCoroutine = StartCoroutine(FadeIn(_currentStep));
        }

        /// <summary>
        /// Затемнение проявляется первым, окно с текстом — только после его завершения.
        /// </summary>
        private IEnumerator FadeIn(TutorialStep step)
        {
            _canvasGroup.alpha = 0f;

            var elapsed = 0f;

            while (elapsed < _fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                _canvasGroup.alpha = Mathf.Clamp01(elapsed / _fadeDuration);

                if (_currentStep != step)
                {
                    _fadeCoroutine = null;
                    yield break;
                }

                yield return null;
            }

            _canvasGroup.alpha = 1f;
            _fadeCoroutine = null;

            if (_currentStep != step)
                yield break;

            RevealPopup();
        }

        /// <summary>
        /// Включает окно шага. Для шагов-действий остаётся только стрелка.
        /// </summary>
        private void RevealPopup()
        {
            if (_currentStep == null || _currentStep.Kind != TutorialStepKind.Info)
                return;

            if (TextHolder != null)
                TextHolder.SetActive(true);

            if (_nextRoot != null)
                _nextRoot.SetActive(true);

            if (_nextButton != null)
                _nextButton.gameObject.SetActive(true);
        }

        private void StopFade()
        {
            if (_fadeCoroutine == null)
                return;

            StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = null;
        }

        private void Hide()
        {
            _currentStep = null;
            _stepTimer = 0f;
            _hintStarted = false;
            StopPulse();
            StopFade();

            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 0f;
                _canvasGroup.blocksRaycasts = false;
                _canvasGroup.interactable = false;
            }

            if (TextHolder != null)
                TextHolder.SetActive(false);

            if (_nextRoot != null)
                _nextRoot.SetActive(false);

            if (_nextButton != null)
                _nextButton.gameObject.SetActive(false);

            if (_arrow != null)
                _arrow.SetActive(false);
        }
    }
}
