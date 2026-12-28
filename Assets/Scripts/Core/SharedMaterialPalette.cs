using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SharedMaterialPalette
{
    private const int MaxMaterials = 10;

    private const float ColorTolerance = 0.001f;

    private const string ColorNameInfix = "_Color_";

    private static readonly List<Entry> Entries = new List<Entry>(MaxMaterials);

    private static Material _prototype;

    public static void Reset()
    {
        for (int i = 0; i < Entries.Count; i++)
        {
            Material material = Entries[i].Material;

            if (material == null)
                continue;

            if (Application.isPlaying)
                Object.Destroy(material);
            else
                Object.DestroyImmediate(material);
        }

        Entries.Clear();
        _prototype = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Reset();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Subscribe()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    public static Material GetMaterial(Material prototype, Color color)
    {
        if (_prototype == null)
            _prototype = prototype;

        if (_prototype == null)
            return null;

        int nearestIndex = -1;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < Entries.Count; i++)
        {
            Entry entry = Entries[i];
            float distance = Distance(entry.Color, color);

            if (distance <= ColorTolerance)
                return entry.Material;

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestIndex = i;
            }
        }

        if (Entries.Count >= MaxMaterials)
            return nearestIndex >= 0 ? Entries[nearestIndex].Material : _prototype;

        var material = new Material(_prototype)
        {
            name = $"{_prototype.name}{ColorNameInfix}{Entries.Count}",
            enableInstancing = true
        };
        material.color = color;

        Entries.Add(new Entry
        {
            Color = color,
            Material = material
        });

        return material;
    }

    private static void OnSceneUnloaded(Scene scene)
    {
        Reset();
    }

    private static float Distance(Color a, Color b)
    {
        float dr = a.r - b.r;
        float dg = a.g - b.g;
        float db = a.b - b.b;
        return dr * dr + dg * dg + db * db;
    }

    private sealed class Entry
    {
        public Color Color;

        public Material Material;
    }
}
