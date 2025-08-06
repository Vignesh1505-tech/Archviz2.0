using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider))]
public class InteractableObject : MonoBehaviour
{
    [Header("Player & Trigger")]
    [Tooltip("Tag on your player so we know what to detect.")]
    public string playerTag = "Player";

    [Header("Icon & Panel (UI)")]
    [Tooltip("Drag in your ‘i’ icon GameObject (must have a Button component).")]
    public GameObject infoIcon;
    [Tooltip("Drag in the left-side color picker panel GameObject.")]
    public GameObject colorPickerPanel;

    [Header("Material Switching")]
    [Tooltip("The MaterialSwitcher on this same object.")]
    public MaterialSwitcher switcher;

    void Start()
    {
        // Hide both at start
        infoIcon.SetActive(false);
        colorPickerPanel.SetActive(false);

        // Wire up the icon button
        var btn = infoIcon.GetComponent<Button>();
        if (btn != null)
            btn.onClick.AddListener(OnIconClicked);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
            infoIcon.SetActive(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            infoIcon.SetActive(false);
            colorPickerPanel.SetActive(false);
        }
    }

    void OnIconClicked()
    {
        // Show the color picker so user can choose a material
        colorPickerPanel.SetActive(true);
    }
}
