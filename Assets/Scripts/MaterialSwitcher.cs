using UnityEngine;
using System.Collections.Generic;

public class MaterialSwitcher : MonoBehaviour
{
    [Header("Configure each target + its presets here")]
    public List<RendererPresets> entries = new List<RendererPresets>();

    void Awake()
    {
        // For each entry, cache the original materials and ensure presets[0] == original
        foreach (var e in entries)
        {
            if (e.target == null) continue;

            e.original = e.target.sharedMaterials;

            // If no presets or slot 0 doesn’t match submesh count, insert the original
            if (e.presets.Count == 0 || e.presets[0].materials.Length != e.original.Length)
            {
                e.presets.Insert(0, new MaterialPreset
                {
                    name = "Original",
                    materials = e.original
                });
            }
        }
    }

    /// <summary>
    /// Swap in preset #presetIndex for target #entryIndex.
    /// </summary>
    public void SetPreset(int entryIndex, int presetIndex)
    {
        if (entryIndex < 0 || entryIndex >= entries.Count) return;
        var e = entries[entryIndex];
        if (e.target == null || e.presets == null) return;
        if (presetIndex < 0 || presetIndex >= e.presets.Count) return;

        e.target.materials = e.presets[presetIndex].materials;
    }

    // Convenience overloads for UI buttons:
    // e.g. drop your MultiMaterialManager into a button,
    // select MultiMaterialManager → SetWallPreset(index)
    public void SetWallA(int i) => SetPreset(FindEntry("Wall A"), i);
    public void SetWallB(int i) => SetPreset(FindEntry("Wall B"), i);
    public void SetWallC(int i) => SetPreset(FindEntry("Wall C"), i);
    public void SetSofaPreset(int i) => SetPreset(FindEntry("Sofa"), i);
    public void SetCupboardA(int i) => SetPreset(FindEntry("Cupboard A"), i);
    public void SetCupboardB(int i) => SetPreset(FindEntry("Cupboard B"), i);

    // Helper: find the first entry whose label contains the keyword
    int FindEntry(string keyword)
    {
        for (int i = 0; i < entries.Count; i++)
            if (!string.IsNullOrEmpty(entries[i].label) &&
                entries[i].label.ToLower().Contains(keyword.ToLower()))
                return i;
        return -1;
    }
}
