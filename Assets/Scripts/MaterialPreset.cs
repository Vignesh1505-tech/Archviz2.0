using UnityEngine;

[System.Serializable]
public class MaterialPreset
{
    [Tooltip("Name shown in the UI (optional)")]
    public string name;
    [Tooltip("One material per sub-mesh on the target Renderer")]
    public Material[] materials;
}