using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FakeVerticalLayoutGroup : MonoBehaviour
{
    public Transform OriginObject;
    public List<Transform> OtherObjects;

    public Vector2 Step; // Positive Y = Downward

    public float SlideDuration = 0.3f;

    public Image ToggleImage;
    public Sprite On, Off;

    public CanvasGroup canvasGroup;

    void Start()
    {
        OtherObjects.RemoveAll(x => x.gameObject.activeInHierarchy == false);
        Step.y = Mathf.Abs(Step.y); // Ensure downward direction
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
            starts.Add(OtherObjects[i].position);
            Vector3 offset = (opening ? new Vector3(Step.x, Step.y, 0) * i : Vector3.zero);
            Vector3 target = OriginObject.position - offset; // OPEN DOWNWARD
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
                OtherObjects[i].position = Vector3.Lerp(starts[i], targets[i], t);
            }
            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, t);
            time += Time.deltaTime;
            yield return null;
        }

        for (int i = 0; i < OtherObjects.Count; i++)
        {
            OtherObjects[i].position = targets[i];
        }
        canvasGroup.alpha = endAlpha;
        canvasGroup.blocksRaycasts = opening;
    }

#if UNITY_EDITOR
    [UnityEngine.ContextMenu("flip")]
    public void c459066()
    {
        OtherObjects.Reverse();
    }
#endif
}
