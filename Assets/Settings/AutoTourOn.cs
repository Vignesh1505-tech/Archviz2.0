using System.Collections;
using UnityEngine;

public class AutoTourOn : MonoBehaviour
{
    public float AngleIncrement = 30f;
    public float RotateInterval = 1f;
    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= RotateInterval)
        {
            transform.Rotate(0, 0, AngleIncrement);
            timer = 0f;
        }
    }
}