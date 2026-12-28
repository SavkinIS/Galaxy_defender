using System.Collections.Generic;
using UnityEngine;

namespace Core.Effects
{
    public sealed class EffectPool : MonoBehaviour
    {
        private readonly Stack<PooledEffect> _idle = new();

        private readonly List<PooledEffect> _created = new();

        [SerializeField] private PooledEffect _prefab;

        [SerializeField] private int _prewarm = 8;

        private bool _initialized;

        private void Awake()
        {
            Initialize();
        }

        private void OnDestroy()
        {
            for (var index = 0; index < _created.Count; index++)
            {
                if (_created[index] != null)
                    Destroy(_created[index].gameObject);
            }

            _created.Clear();
            _idle.Clear();
            _initialized = false;
        }

        public void Initialize()
        {
            if (_initialized)
                return;

            _initialized = true;

            if (_prefab == null)
            {
                Log.Error($"[{nameof(EffectPool)}] '{name}' has no effect prefab assigned");
                return;
            }

            for (var index = 0; index < _prewarm; index++)
            {
                var effect = CreateInstance();

                if (effect == null)
                    return;

                _idle.Push(effect);
            }
        }

        public PooledEffect Rent(Vector3 position)
        {
            Initialize();

            var effect = Acquire();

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

            effect.gameObject.SetActive(false);

            if (this == null || !isActiveAndEnabled)
                return;

            _idle.Push(effect);
        }

        private PooledEffect Acquire()
        {
            while (_idle.Count > 0)
            {
                var idle = _idle.Pop();

                if (idle != null)
                    return idle;
            }

            return CreateInstance();
        }

        private PooledEffect CreateInstance()
        {
            if (_prefab == null)
                return null;

            var instance = Instantiate(_prefab, transform);
            instance.name = _prefab.name;
            instance.Bind(Return);
            instance.gameObject.SetActive(false);
            _created.Add(instance);

            return instance;
        }
    }
}
