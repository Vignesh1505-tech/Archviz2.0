using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FakeVerticalLayoutGroup : MonoBehaviour
{
    public Transform OriginObject;
    public List<Transform> OtherObjects;

    public Vector2 Step; // Step.y should be positive for downward layout

    public float SlideDuration = 0.3f;

    public Image ToggleImage;
    public Sprite On, Off;

    public CanvasGroup canvasGroup;

    void Start()
    {
        OtherObjects.RemoveAll(x => x.gameObject.activeInHierarchy == false);
        Open();
    }

    public void Toggle(bool b)
    {
        ToggleImage.sprite = b ? On : Off;
        if (b) Open(); else Close();
    }

    public void Open()
    {
        StopAllCoroutines();
        StartCoroutine(SlideAll(true));
    }

    public void Close()
    {
        StopAllCoroutines();
        StartCoroutine(SlideAll(false));
    }

    IEnumerator SlideAll(bool opening)
    {
        List<Vector3> starts = new List<Vector3>();
        List<Vector3> targets = new List<Vector3>();

        for (int i = 0; i < OtherObjects.Count; i++)
        {
            Vector3 start = OtherObjects[i].localPosition;
            Vector3 target = opening
                ? new Vector3(0, -Step.y * (i + 1), 0) // downward from origin
                : Vector3.zero;

            starts.Add(start);
            targets.Add(target);
        }

        float startAlpha = canvasGroup.alpha;
        float endAlpha = opening ? 1f : 0f;

        float time = 0f;
        while (time < SlideDuration)
        {
            float t = time / SlideDuration;
            for (int i = 0; i < OtherObjects.Count; i++)
            {
                OtherObjects[i].localPosition = Vector3.Lerp(starts[i], targets[i], t);
            }

            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, t);
            time += Time.deltaTime;
            yield return null;
        }

        for (int i = 0; i < OtherObjects.Count; i++)
        {
            OtherObjects[i].localPosition = targets[i];
        }

        canvasGroup.alpha = endAlpha;
        canvasGroup.blocksRaycasts = opening;
    }

#if UNITY_EDITOR
    [UnityEngine.ContextMenu("flip")]
    public void FlipOrder()
    {
        OtherObjects.Reverse();
    }
#endif
}
