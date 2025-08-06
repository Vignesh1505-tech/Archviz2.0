// using System.Collections;
// using UnityEngine;
// using UnityEngine.AI;
// using UnityEngine.EventSystems;

// public class RaycastMover : MonoBehaviour
// {
//     public float MinimumDistance = 3f;               // Hide indicator when player is close
//     public GameObject MoveIndicator;                 // Visual feedback object
//     public NavMeshAgent agent;                       // NavMesh movement
//     public PlayerMovement playerMovement;            // Manual controller to disable
//     public Vector3 IndicatorOffset;                  // Adjust indicator Y position

//     void Awake()
//     {
//         if (MoveIndicator != null)
//             MoveIndicator.SetActive(false);
//     }

//     void Start()
//     {
//         // Make sure agent is placed on valid NavMesh
//         if (!agent.isOnNavMesh)
//         {
//             if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 10f, NavMesh.AllAreas))
//             {
//                 agent.Warp(hit.position);
//             }
//             else
//             {
//                 Debug.LogWarning("NavMeshAgent is not on the NavMesh and cannot be warped.");
//             }
//         }
//     }

//     void Update()
//     {
//     #if UNITY_EDITOR || UNITY_STANDALONE
//         if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject(-1))
//         {
//             Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
//             Click(ray);
//         }
//     #elif UNITY_ANDROID || UNITY_IOS
//         if (Input.touchCount > 0)
//         {
//             Touch touch = Input.GetTouch(0);
//             if (touch.phase == TouchPhase.Ended && touch.deltaPosition.magnitude < 5f && !EventSystem.current.IsPointerOverGameObject(touch.fingerId))
//             {
//                 Ray ray = Camera.main.ScreenPointToRay(touch.position);
//                 Click(ray);
//             }
//         }
// #endif  
//     }

//     public void Click(Ray ray)
//     {
//         if (!Physics.Raycast(ray, out RaycastHit hit))
//             return;

//         // Snap to closest NavMesh point (within 10 units)
//         if (!NavMesh.SamplePosition(hit.point, out NavMeshHit navHit, 10f, NavMesh.AllAreas))
//             return;

//         Vector3 targetPoint = navHit.position;

//         if (!agent.isOnNavMesh)
//         {
//             Debug.LogWarning("NavMeshAgent is not on the NavMesh.");
//             return;
//         }

//         // Stop manual controller, move with NavMesh
//         if (playerMovement != null)
//             playerMovement.enabled = false;

//         agent.isStopped = false;
//         agent.SetDestination(targetPoint);

//         if (MoveIndicator != null)
//         {
//             MoveIndicator.transform.position = targetPoint + IndicatorOffset;
//             MoveIndicator.SetActive(true);
//         }

//         StartCoroutine(MoveCoroutine());
//     }

//     IEnumerator MoveCoroutine()
//     {
//         while (Vector3.Distance(transform.position, agent.destination) > MinimumDistance)
//         {
//             yield return null;
//         }

//         if (MoveIndicator != null)
//             MoveIndicator.SetActive(false);
//     }
// }
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

public class RaycastMover : MonoBehaviour
{
    public float MinimumDistance = 3f;               // Hide indicator when player is close
    public GameObject MoveIndicator;                 // Visual feedback object
    public NavMeshAgent agent;                       // NavMesh movement
    public PlayerMovement playerMovement;            // Manual controller to disable
    public Vector3 IndicatorOffset;                  // Adjust indicator Y position
    public LayerMask floorLayer;                     // Only allow floor clicks

    [Header("Tap-vs-Drag Settings (Mobile)")]
    [Tooltip("Max time (seconds) for a touch to count as a tap")]
    public float maxTapTime = 0.2f;
    [Tooltip("Max distance (pixels) for a touch to count as a tap")]
    public float maxTapDistance = 20f;

    private float touchStartTime;
    private Vector2 touchStartPos;

    void Awake()
    {
        if (MoveIndicator != null)
            MoveIndicator.SetActive(false);
    }

    void Start()
    {
        // Make sure agent is placed on valid NavMesh
        if (!agent.isOnNavMesh)
        {
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 10f, NavMesh.AllAreas))
            {
                agent.Warp(hit.position);
            }
            else
            {
                Debug.LogWarning("NavMeshAgent is not on the NavMesh and cannot be warped.");
            }
        }
    }

    void Update()
    {
        HandleClickOrTouch();
    }

    void HandleClickOrTouch()
    {
#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject(-1))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            Click(ray);
        }
#elif UNITY_ANDROID || UNITY_IOS || UNITY_WEBGL
        if (Input.touchCount == 1)
        {
            Touch t = Input.GetTouch(0);

            // ignore UI
            if (EventSystem.current.IsPointerOverGameObject(t.fingerId))
                return;

            if (t.phase == TouchPhase.Began)
            {
                // start timing & position
                touchStartTime = Time.time;
                touchStartPos  = t.position;
            }
            else if (t.phase == TouchPhase.Ended)
            {
                float dt    = Time.time - touchStartTime;
                float dist  = Vector2.Distance(t.position, touchStartPos);

                // only treat as a tap if it's quick and hasn’t moved far
                if (dt <= maxTapTime && dist <= maxTapDistance)
                {
                    Ray ray = Camera.main.ScreenPointToRay(t.position);
                    Click(ray);
                }
                // else it was a drag → do nothing here (cameraLook handles rotation)
            }
        }
#endif
    }

    public void Click(Ray ray)
    {
        // Raycast only hits floor layer
        if (!Physics.Raycast(ray, out RaycastHit hit, 100f, floorLayer))
            return;

        // Snap to closest NavMesh point (within 10 units)
        if (!NavMesh.SamplePosition(hit.point, out NavMeshHit navHit, 10f, NavMesh.AllAreas))
            return;

        Vector3 targetPoint = navHit.position;

        if (!agent.isOnNavMesh)
        {
            Debug.LogWarning("NavMeshAgent is not on the NavMesh.");
            return;
        }

        // Stop manual controller, move with NavMesh
        if (playerMovement != null)
            playerMovement.enabled = false;

        agent.isStopped = false;
        agent.SetDestination(targetPoint);

        if (MoveIndicator != null)
        {
            MoveIndicator.transform.position = targetPoint + IndicatorOffset;
            MoveIndicator.SetActive(true);
        }

        StartCoroutine(MoveCoroutine());
    }

    IEnumerator MoveCoroutine()
    {
        while (Vector3.Distance(transform.position, agent.destination) > MinimumDistance)
        {
            yield return null;
        }

        if (MoveIndicator != null)
            MoveIndicator.SetActive(false);
    }
}
