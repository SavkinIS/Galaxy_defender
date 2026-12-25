using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SharedMaterialPalette
{
    private const int MaxMaterialsPerPrototype = 10;
    private const string AdditionColor = "_Color";

    private sealed class Entry
    {
        public Material Prototype;
        public Color Color;
        public Material Material;
    }

    private static readonly List<Entry> Entries = new List<Entry>(MaxMaterialsPerPrototype);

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

    private static void OnSceneUnloaded(Scene scene)
    {
        Reset();
    }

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
    }

    public static Material GetMaterial(Material prototype, Color color)
    {
        if (prototype == null)
            return null;

        int countForPrototype = 0;
        int nearestIndex = -1;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < Entries.Count; i++)
        {
            Entry entry = Entries[i];

            if (entry.Prototype != prototype)
                continue;

            if (entry.Color == color)
                return entry.Material;

            countForPrototype++;

            float distance = Distance(entry.Color, color);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestIndex = i;
            }
        }

        if (countForPrototype >= MaxMaterialsPerPrototype)
            return nearestIndex >= 0 ? Entries[nearestIndex].Material : prototype;

        var material = new Material(prototype)
        {
            name = $"{prototype.name}{AdditionColor}",
            enableInstancing = true
        };
        material.color = color;

        Entries.Add(new Entry
        {
            Prototype = prototype,
            Color = color,
            Material = material
        });

        return material;
    }

    private static float Distance(Color a, Color b)
    {
        float dr = a.r - b.r;
        float dg = a.g - b.g;
        float db = a.b - b.b;
        return dr * dr + dg * dg + db * db;
    }
}
