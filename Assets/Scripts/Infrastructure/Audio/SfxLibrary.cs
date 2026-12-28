using System.Collections.Generic;
using UnityEngine;

namespace Galaxy.Infrastructure.Audio
{
    public sealed class SfxLibrary
    {
        private const string LogPrefix = "[SfxLibrary]";

        private const string ShotResourcePath = "Audio/Sfx_Shot";

        private const float ShotVolume = 0.55f;

        private const float ShotPitchJitter = 0.08f;

        private const string BlockDestroyResourcePath = "Audio/Sfx_Explosion";

        private const float BlockDestroyVolume = 0.75f;

        private const float BlockDestroyPitchJitter = 0.06f;

        private const string ShipBlockedResourcePath = "Audio/Sfx_ShipBlocked";

        private const float ShipBlockedVolume = 0.6f;

        private const float ShipBlockedPitchJitter = 0.04f;

        private const string ShipLeaveParkingResourcePath = "Audio/Sfx_ShipLeaveParking";

        private const float ShipLeaveParkingVolume = 0.65f;

        private const float ShipLeaveParkingPitchJitter = 0.06f;

        private readonly Dictionary<SfxId, SfxDefinition> _definitions =
            new Dictionary<SfxId, SfxDefinition>
            {
                {
                    SfxId.Shot,
                    new SfxDefinition(ShotResourcePath, ShotVolume, ShotPitchJitter)
                },
                {
                    SfxId.BlockDestroy,
                    new SfxDefinition(BlockDestroyResourcePath, BlockDestroyVolume,
                        BlockDestroyPitchJitter)
                },
                {
                    SfxId.ShipBlocked,
                    new SfxDefinition(ShipBlockedResourcePath, ShipBlockedVolume,
                        ShipBlockedPitchJitter)
                },
                {
                    SfxId.ShipLeaveParking,
                    new SfxDefinition(ShipLeaveParkingResourcePath, ShipLeaveParkingVolume,
                        ShipLeaveParkingPitchJitter)
                },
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
                Debug.LogWarning($"{LogPrefix} No clip registered for SfxId.{id}");
                return null;
            }

            var clip = Resources.Load<AudioClip>(definition.ResourcePath);

            if (clip == null)
            {
                Debug.LogWarning(
                    $"{LogPrefix} AudioClip 'Resources/{definition.ResourcePath}' is missing");
                return null;
            }

            _clips[id] = clip;
            return clip;
        }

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
    }
}
