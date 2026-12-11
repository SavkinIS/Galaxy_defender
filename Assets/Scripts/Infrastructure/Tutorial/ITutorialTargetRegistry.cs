using System;
using UnityEngine;

namespace Galaxy.Infrastructure.Tutorial
{
    public interface ITutorialTargetRegistry
    {
        event Action Changed;

        void Register(TutorialTargetId id, RectTransform target);

        void Unregister(TutorialTargetId id, RectTransform target);

        RectTransform Get(TutorialTargetId id);
    }
}
