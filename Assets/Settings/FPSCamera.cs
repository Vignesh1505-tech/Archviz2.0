using UnityEngine;

public class FPSCamera : MonoBehaviour
{
    public Transform Target;
    public float positionLerpSpeed = 10f;
    public float rotationLerpSpeed = 10f;

    void LateUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, Target.position, Time.deltaTime * positionLerpSpeed);
        transform.rotation = Quaternion.Slerp(transform.rotation, Target.rotation, Time.deltaTime * rotationLerpSpeed);
    }
}

