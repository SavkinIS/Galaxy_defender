using System.Collections.Generic;
using UnityEngine;

namespace Galaxy.Infrastructure.Audio
{
    public sealed class SfxLibrary
    {
        private readonly struct SfxDefinition
        {
            public readonly string ResourcePath;
            public readonly float Volume;
            public readonly float PitchJitter;

            public SfxDefinition(string resourcePath, float volume, float pitchJitter)
            {
                ResourcePath = resourcePath;
                Volume = volume;
                PitchJitter = pitchJitter;
            }
        }

        private readonly Dictionary<SfxId, SfxDefinition> _definitions =
            new Dictionary<SfxId, SfxDefinition>
            {
                { SfxId.Shot, new SfxDefinition("Audio/Sfx_Shot", 0.55f, 0.08f) },
                { SfxId.BlockDestroy, new SfxDefinition("Audio/Sfx_Explosion", 0.75f, 0.06f) },
                { SfxId.ShipBlocked, new SfxDefinition("Audio/Sfx_ShipBlocked", 0.6f, 0.04f) },
                { SfxId.ShipLeaveParking, new SfxDefinition("Audio/Sfx_ShipLeaveParking", 0.65f, 0.06f) },
            };

        private readonly Dictionary<SfxId, AudioClip> _clips = new Dictionary<SfxId, AudioClip>();

        public float GetVolume(SfxId id) =>
            _definitions.TryGetValue(id, out var definition) ? definition.Volume : 0f;

        public float GetPitchJitter(SfxId id) =>
            _definitions.TryGetValue(id, out var definition) ? definition.PitchJitter : 0f;

        public AudioClip GetClip(SfxId id)
        {
            if (_clips.TryGetValue(id, out var cached))
                return cached;

            if (!_definitions.TryGetValue(id, out var definition))
            {
                Debug.LogWarning($"[SfxLibrary] No clip registered for SfxId.{id}");
                return null;
            }

            var clip = Resources.Load<AudioClip>(definition.ResourcePath);

            if (clip == null)
            {
                Debug.LogWarning(
                    $"[SfxLibrary] AudioClip 'Resources/{definition.ResourcePath}' is missing");
                return null;
            }

            _clips[id] = clip;
            return clip;
        }
    }
}
