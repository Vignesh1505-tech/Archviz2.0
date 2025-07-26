using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(RectTransform))]
public class ButtonStyle : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Button button;
    public Transform target;
    public TextMeshProUGUI textMeshProUGUI;
    public NavigationManager navigationManager;

    public void GotoTarget()
    {
        if (navigationManager.LastClickedButton)
        {
            navigationManager.LastClickedButton.Off();
        }

        On();

        navigationManager.LastClickedButton = this;

        targetImage.color = OnColor;
        textMeshProUGUI.color = TextOnColor;
        navigationManager.GoTo(target);
    }
#if UNITY_EDITOR
    [UnityEngine.ContextMenu("get grphic")]
    public void c988853()
    {
        targetImage = GetComponent<Image>();
        button = GetComponent<Button>();
    }

    [UnityEngine.ContextMenu("Get textMeshProUGUI")]
    public void c749563()
    {
        textMeshProUGUI = GetComponentInChildren<TextMeshProUGUI>();
        Off();
    }
#endif

    public Image targetImage;
    public Color OnColor, OffColor;
    public Color TextOnColor, TextOffColor;

    public Vector2 OnEnter;
    public Vector2 Default;
    public float Duration = 0.1f;

    Coroutine sizeRoutine;
    RectTransform rect;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        button.onClick.AddListener(() => { GotoTarget(); });
        Off();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        On();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (navigationManager.LastClickedButton != this)
        {
            Off();
        }
    }

    void On()
    {
        StartSize(OnEnter);
    }

    void Off()
    {
        StartSize(Default);
        targetImage.color = OffColor;
        textMeshProUGUI.color = TextOffColor;
    }

    void StartSize(Vector2 target)
    {
        if (sizeRoutine != null) StopCoroutine(sizeRoutine);
        sizeRoutine = StartCoroutine(SizeTo(target));
    }

    IEnumerator SizeTo(Vector2 target)
    {
        Vector2 start = rect.sizeDelta;
        float time = 0f;
        while (time < Duration)
        {
            rect.sizeDelta = Vector2.Lerp(start, target, time / Duration);
            time += Time.deltaTime;
            yield return null;
        }
        rect.sizeDelta = target;
    }
}
