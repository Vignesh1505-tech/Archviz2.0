// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.AI;
// using UnityEngine.EventSystems;

// public class NavigationManager : MonoBehaviour
// {
//     [Header("Cameras")]
//     public GameObject TopdownCamera;
//     public GameObject FirstPersonCamera;

//     [Header("Memory")]
//     public ButtonStyle LastClickedButton;

//     [Header("Components")]
//     public CameraLook cameraLook;
//     public NavMeshAgent navMeshAgent;

//     [Header("Room Waypoints")]
//     public Transform livingRoomTarget;
//     public Transform bedroomTarget;

//     public Transform enteranceTarget;
//     public Transform masterBedroomTarget;
//     public Transform balconyTarget;
//     public Transform kitchenTarget;

//     Transform activeTarget;
//     public PlayerMovement PlayerMovement;

//     public NavMeshAgent agent;

//     public void GoTo(Transform target)
//     {
//         if (target == null) return;

//         autoTour.LastLocationChosen = target;

//         GoToFirstPersonView();

//         activeTarget = target;

//         PlayerMovement.enabled = false;

//         cameraLook.transform.localRotation = Quaternion.identity;

//         agent.isStopped = false;
//         agent.SetDestination(target.position);
//     }

//     public BackgroundController backgroundController;
//     public GameObject CeilingHolder;
//     public void GoToTopView()
//     {
//         FirstPersonCamera.gameObject.SetActive(false);
//         TopdownCamera.gameObject.SetActive(true);
//         CeilingHolder.SetActive(false);
//         backgroundController.UseColor = true;
        
//     }

//     public void GoToFirstPersonView()
//     {
//         backgroundController.UseColor = false;
//         FirstPersonCamera.gameObject.SetActive(true);
//         TopdownCamera.gameObject.SetActive(false);
//         CeilingHolder.SetActive(true);
//     }

//     void Update()
//     {
//         float horizontal = Input.GetAxis("Horizontal");
//         float vertical = Input.GetAxis("Vertical");

//         if (horizontal != 0 || vertical != 0)
//         {
//             autoTour.StopAutoTour();
//             navMeshAgent.isStopped = true;
//             PlayerMovement.enabled = true;
//         }
        
//         if (activeTarget != null && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
//         {
//             if (!agent.hasPath || agent.velocity.sqrMagnitude == 0f)
//             {
//                 OnReachDestination();
//             }
//         }
//     }

//     public Transform A, B;
//     public AutoTour autoTour;
//     public void OnReachDestination()
//     {
//         Vector3 targetPos = activeTarget.GetChild(0).position;
//         Vector3 direction = targetPos - A.position;
//         direction.y = 0;
//         A.rotation = Quaternion.LookRotation(direction);

//         Debug.Log("On Reach Destination");
//         activeTarget = null;

//         if (autoTour.isAutoTour)
//         {
//             autoTour.OnReachDestination();
//         }
//     }
// }
using UnityEngine;
using UnityEngine.AI;

public class NavigationManager : MonoBehaviour
{
    [Header("Cameras")]
    public GameObject TopdownCamera;
    public GameObject FirstPersonCamera;

    [Header("Memory")]
    public ButtonStyle LastClickedButton;

    [Header("Components")]
    public CameraLook cameraLook;
    public NavMeshAgent navMeshAgent;
    public PlayerMovement PlayerMovement;
    public NavMeshAgent agent;
    public BackgroundController backgroundController;
    public GameObject CeilingHolder;

    [Header("Raycast Controller")]
    public RaycastMover raycastMover;

    [Header("Room Waypoints")]
    public Transform livingRoomTarget;
    public Transform bedroomTarget;
    public Transform enteranceTarget;
    public Transform masterBedroomTarget;
    public Transform balconyTarget;
    public Transform kitchenTarget;

    private Transform activeTarget;

    [Header("Auto Tour")]
    public AutoTour autoTour;
    public Transform A, B;

    public void GoTo(Transform target)
    {
        if (target == null) return;

        autoTour.LastLocationChosen = target;

        GoToFirstPersonView();

        activeTarget = target;

        PlayerMovement.enabled = false;
        cameraLook.transform.localRotation = Quaternion.identity;

        agent.isStopped = false;
        agent.SetDestination(target.position);
    }

<<<<<<< HEAD
=======
    public BackgroundController backgroundController;
    public GameObject CeilingHolder;
>>>>>>> 4d916eebd2b8f4e844eaaf065c4ab2d6f4b8f2e9
    public void GoToTopView()
    {
        FirstPersonCamera.SetActive(false);
        TopdownCamera.SetActive(true);
        CeilingHolder.SetActive(false);
        backgroundController.UseColor = true;
<<<<<<< HEAD

        if (raycastMover != null)
            raycastMover.isTopViewActive = true;
=======
>>>>>>> 4d916eebd2b8f4e844eaaf065c4ab2d6f4b8f2e9
    }

    public void GoToFirstPersonView()
    {
        backgroundController.UseColor = false;
<<<<<<< HEAD
        FirstPersonCamera.SetActive(true);
        TopdownCamera.SetActive(false);
=======
        FirstPersonCamera.gameObject.SetActive(true);
        TopdownCamera.gameObject.SetActive(false);
>>>>>>> 4d916eebd2b8f4e844eaaf065c4ab2d6f4b8f2e9
        CeilingHolder.SetActive(true);

        if (raycastMover != null)
            raycastMover.isTopViewActive = false;
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        if (horizontal != 0 || vertical != 0)
        {
            autoTour.StopAutoTour();
            navMeshAgent.isStopped = true;
            PlayerMovement.enabled = true;
        }

        if (activeTarget != null && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            if (!agent.hasPath || agent.velocity.sqrMagnitude == 0f)
            {
                OnReachDestination();
            }
        }
    }

    public void OnReachDestination()
    {
        Vector3 targetPos = activeTarget.GetChild(0).position;
        Vector3 direction = targetPos - A.position;
        direction.y = 0;
        A.rotation = Quaternion.LookRotation(direction);

        Debug.Log("On Reach Destination");
        activeTarget = null;

        if (autoTour.isAutoTour)
        {
            autoTour.OnReachDestination();
        }
    }
}
