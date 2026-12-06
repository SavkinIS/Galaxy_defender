using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Core.Effects
{
    [DisallowMultipleComponent]
    public sealed class ShipDisappearEffect : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _flash;

        private void Awake()
        {
            _flash.gameObject.SetActive(false);
        }

        public void Play(Color color)
        {
            if (_flash == null)
                return;
            
            _flash.gameObject.SetActive(true);
            
            var main = _flash.main;
            main.scalingMode = ParticleSystemScalingMode.Local;
            main.startColor = color;
            _flash.Clear(true);
            _flash.Play(true);
            
        }

    }
}
