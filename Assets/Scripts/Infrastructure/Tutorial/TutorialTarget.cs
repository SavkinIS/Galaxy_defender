using UnityEngine;

namespace Galaxy.Infrastructure.Tutorial
{
    public sealed class TutorialTarget : MonoBehaviour
    {
        [SerializeField] private TutorialTargetId _id = TutorialTargetId.None;

        private RectTransform _rect;

        private ITutorialTargetRegistry _registry;

        public TutorialTargetId Id => _id;

        private void Awake()
        {
            _rect = transform as RectTransform;
        }

        private void OnEnable()
        {
            if (_id == TutorialTargetId.None || _rect == null)
                return;

            _registry = TutorialTargetRegistry.Instance;

            if (_registry == null)
            {
                Log.Warn($"[TutorialTarget] Registry is not created yet, '{_id}' on '{name}' is skipped");
                return;
            }

            _registry.Register(_id, _rect);
        }

        private void OnDisable()
        {
            if (_registry == null || _rect == null)
                return;

            _registry.Unregister(_id, _rect);
            _registry = null;
        }
    }
}
