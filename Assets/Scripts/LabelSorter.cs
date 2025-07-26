using System.Linq;
using UnityEngine;

public class LabelSorter : MonoBehaviour
{
    void Update()
    {
        Transform cam = Camera.main.transform;

        var sorted = transform.Cast<Transform>()
            .OrderByDescending(t => Vector3.SqrMagnitude(cam.position - t.position))
            .ToList();

        for (int i = 0; i < sorted.Count; i++)
        {
            sorted[i].SetSiblingIndex(i);
        }
    }
}
