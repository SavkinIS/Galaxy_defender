using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Core.Effects
{
    /// <summary>
    /// Reuses short-lived effect objects instead of creating and destroying them per shot.
    /// </summary>
    public sealed class EffectPool : IDisposable
    {
        private readonly Transform _parent;
        private readonly Func<GameObject> _factory;
        private readonly Stack<PooledEffect> _idle = new();
        private readonly List<PooledEffect> _created = new();
        private bool _disposed;

        public EffectPool(Transform parent, Func<GameObject> factory)
        {
            _parent = parent;
            _factory = factory;
        }

        public PooledEffect Rent(Vector3 position)
        {
            if (_disposed)
                return null;

            var effect = _idle.Count > 0 ? _idle.Pop() : Create();

            if (effect == null)
                return null;

            effect.transform.position = position;
            effect.PrepareForReuse();

            return effect;
        }

        public void Return(PooledEffect effect)
        {
            if (effect == null)
                return;

            if (_disposed)
            {
                Object.Destroy(effect.gameObject);
                return;
            }

            effect.gameObject.SetActive(false);
            _idle.Push(effect);
        }

        public void Dispose()
        {
            _disposed = true;
            _idle.Clear();

            for (var index = 0; index < _created.Count; index++)
            {
                if (_created[index] != null)
                    Object.Destroy(_created[index].gameObject);
            }

            _created.Clear();
        }

        private PooledEffect Create()
        {
            var instance = _factory?.Invoke();

            if (instance == null)
                return null;

            instance.transform.SetParent(_parent, false);

            if (!instance.TryGetComponent(out PooledEffect effect))
                effect = instance.AddComponent<PooledEffect>();

            effect.Bind(this);
            _created.Add(effect);

            return effect;
        }
    }
}
