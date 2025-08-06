using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RendererPresets
{
    [Tooltip("Label for this target (e.g. \"Wall\", \"Sofa\", \"Cupboard\")")]
    public string label;
    [Tooltip("The Renderer component on your target GameObject")]
    public Renderer target;
    [Tooltip("Preset #0 should be the ORIGINAL; it will be captured at runtime if left empty.")]
    public List<MaterialPreset> presets = new List<MaterialPreset>();

    [HideInInspector] public Material[] original;
}