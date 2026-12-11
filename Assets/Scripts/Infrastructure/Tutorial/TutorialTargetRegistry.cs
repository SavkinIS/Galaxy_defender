using System;
using System.Collections.Generic;
using UnityEngine;

namespace Galaxy.Infrastructure.Tutorial
{
    public sealed class TutorialTargetRegistry : ITutorialTargetRegistry
    {
        private readonly Dictionary<TutorialTargetId, List<RectTransform>> _targets =
            new Dictionary<TutorialTargetId, List<RectTransform>>();

        public static ITutorialTargetRegistry Instance { get; private set; }

        public TutorialTargetRegistry()
        {
            Instance = this;
        }

        public event Action Changed;

        public void Register(TutorialTargetId id, RectTransform target)
        {
            if (id == TutorialTargetId.None || target == null)
                return;

            if (!_targets.TryGetValue(id, out var list))
            {
                list = new List<RectTransform>();
                _targets[id] = list;
            }

            if (list.Contains(target))
                return;

            list.Add(target);
            Changed?.Invoke();
        }

        public void Unregister(TutorialTargetId id, RectTransform target)
        {
            if (id == TutorialTargetId.None || target == null)
                return;

            if (!_targets.TryGetValue(id, out var list) || !list.Remove(target))
                return;

            if (list.Count == 0)
                _targets.Remove(id);

            Changed?.Invoke();
        }

        public RectTransform Get(TutorialTargetId id)
        {
            if (id == TutorialTargetId.None || !_targets.TryGetValue(id, out var list))
                return null;

            for (var index = 0; index < list.Count; index++)
            {
                var target = list[index];

                if (target == null)
                {
                    list.RemoveAt(index);
                    index--;
                    continue;
                }

                if (target.gameObject.activeInHierarchy)
                    return target;
            }

            return null;
        }
    }
}
