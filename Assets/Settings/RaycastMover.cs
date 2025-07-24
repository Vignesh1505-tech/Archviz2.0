// using System.Collections;
// using System.Collections.Generic;
// using Unity.VisualScripting;
// using UnityEngine;
// using UnityEngine.AI;

// public class RaycastMover : MonoBehaviour
// {
//     public float MinimumDistance = 3; // if it's close to target, close the moveindicator 
//     public GameObject MoveIndicator;
//     public NavMeshAgent agent;
//     public PlayerMovement playerMovement;

//     public Vector3 IndicatorOffset;

//     // public void Click(Ray ray)
//     // {
//     //     RaycastHit hit;
//     //     if (Physics.Raycast(ray, out hit))
//     //     {
//     //         playerMovement.enabled = false;
//     //         agent.isStopped = false;
//     //         agent.SetDestination(hit.point);

//     //         MoveIndicator.transform.position = agent.destination + IndicatorOffset;
//     //         MoveIndicator.SetActive(true);
//     //         StartCoroutine(MoveCoroutine());
//     //     }
//     // }

//     // public void Click(Ray ray)
//     // {
//     //     RaycastHit hit;
//     //     if (Physics.Raycast(ray, out hit))
//     //     {
//     //         Vector3 targetPoint = hit.point;

//     //         // If the surface is not walkable (e.g., wall), try to find floor near it
//     //         if (!NavMesh.SamplePosition(hit.point, out NavMeshHit navHit, 1000f, NavMesh.AllAreas))
//     //         {
//     //             // Try a downward ray to find nearby floor
//     //             RaycastHit floorHit;
//     //             if (Physics.Raycast(hit.point + Vector3.up * 0.5f, Vector3.down, out floorHit, 5f))
//     //             {
//     //                 targetPoint = floorHit.point;
//     //             }
//     //             else
//     //             {
//     //                 return;
//     //             }
//     //         }

//     //         playerMovement.enabled = false;
//     //         agent.isStopped = false;
//     //         agent.SetDestination(targetPoint);

//     //         MoveIndicator.transform.position = agent.destination + IndicatorOffset;
//     //         MoveIndicator.SetActive(true);
//     //         StartCoroutine(MoveCoroutine());
//     //     }
//     // }

//     public void Click(Ray ray)
//     {
//         RaycastHit hit;
//         if (Physics.Raycast(ray, out hit))
//         {
//             Vector3 targetPoint;

//             float maxDistance = 3f;
//             if (NavMesh.SamplePosition(hit.point, out NavMeshHit navHit, maxDistance, NavMesh.AllAreas))
//             {
//                 targetPoint = navHit.position;
//             }
//             else
//             {
//                 return;
//             }

//             playerMovement.enabled = false;
//             agent.isStopped = false;
//             agent.SetDestination(targetPoint);

//             MoveIndicator.transform.position = agent.destination + IndicatorOffset;
//             MoveIndicator.SetActive(true);
//             StartCoroutine(MoveCoroutine());
//         }
//     }


//     IEnumerator MoveCoroutine()
//     {
//         while (Vector3.Distance(MoveIndicator.transform.position, transform.position) > MinimumDistance)
//         {
//             yield return null;
//         }
//         MoveIndicator.SetActive(false);
//         yield return null;
//     }

//     void Awake()
//     {
//         MoveIndicator.SetActive(false);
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

    //     void HandleClickOrTouch()
    //     {
    // #if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
    //         if (Input.GetMouseButtonDown(0))
    //         {
    //             Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
    //             Click(ray);
    //         }
    // #elif UNITY_ANDROID || UNITY_IOS
    //         if (Input.touchCount > 0)
    //         {
    //             Touch touch = Input.GetTouch(0);
    //             if (touch.phase == TouchPhase.Began)
    //             {
    //                 Ray ray = Camera.main.ScreenPointToRay(touch.position);
    //                 Click(ray);
    //             }
    //         }
    // #endif
    //     }

    void HandleClickOrTouch()
    {
    #if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject(-1))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            Click(ray);
        }
    #elif UNITY_ANDROID || UNITY_IOS
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began && !EventSystem.current.IsPointerOverGameObject(touch.fingerId))
            {
                Ray ray = Camera.main.ScreenPointToRay(touch.position);
                Click(ray);
            }
        }
    #endif
    }

    public void Click(Ray ray)
    {
        if (!Physics.Raycast(ray, out RaycastHit hit))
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
