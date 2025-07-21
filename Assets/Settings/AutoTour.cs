using System.Collections;
using System.Linq;
using UnityEngine;

public class AutoTour : MonoBehaviour
{
    public Transform LastLocationChosen { get; set; }

    public int index = 0;
    public ButtonStyle[] AutoTourTargets;
    public bool isAutoTour = false;
    public NavigationManager navigationManager;

    void Awake()
    {
        StopAutoTour();
    }

    public void StartAutoTour()
    {
        if (isAutoTour)
        {
            StopAutoTour();
            return;
        }

        if (LastLocationChosen != null ) // && AutoTourTargets.Any(x => x.target == LastLocationChosen))
        {
            for (int i = 0; i < AutoTourTargets.Length; i++)
            {
                if (AutoTourTargets[i].target == LastLocationChosen)
                {
                    index = i;
                    break;
                }
            }
            // index = System.Array.IndexOf(AutoTourTargets, LastLocationChosen);
        }

        isAutoTour = true;
        navigationManager.GoToFirstPersonView();
        autoTourIndicator.gameObject.SetActive(true);
        
        AutoTourTargets[index].button.onClick.Invoke();
    }

    public AutoTourOn autoTourIndicator;
    public void StopAutoTour()
    {
        // navigationManager.GoToTopView();
        isAutoTour = false;
        autoTourIndicator.gameObject.SetActive(false);
        StopAllCoroutines();
    }

    public float IntervalDelay = 3f;

    public void OnReachDestination()
    {
        StartCoroutine(OnReachDestinationCoroutine());
    }

    IEnumerator OnReachDestinationCoroutine()
    {
        yield return new WaitForSecondsRealtime(IntervalDelay);

        index++;
        if (index == AutoTourTargets.Length - 1)
        {
            AutoTourTargets[index].button.onClick.Invoke();
            yield return new WaitForSecondsRealtime(6);
            index = 0;
            AutoTourTargets[index].button.onClick.Invoke();
            // StopAutoTour();
        }
        else
        {
            // navigationManager.GoTo(AutoTourTargets[index].target);
            AutoTourTargets[index].button.onClick.Invoke();
        }
    }
}
