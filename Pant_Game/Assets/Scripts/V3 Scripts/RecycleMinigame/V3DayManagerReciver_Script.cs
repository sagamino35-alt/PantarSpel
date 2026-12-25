using UnityEngine;

public class V3DayManagerReciver_Script : MonoBehaviour
{
    [SerializeField] V3DayManager_Script DayManager;
    void Start()
    {
        DayManager = FindAnyObjectByType<V3DayManager_Script>();
    }

    // Update is called once per frame
    public void ResetDayButton()
    {
        DayManager.ResetDay();
    }
}
