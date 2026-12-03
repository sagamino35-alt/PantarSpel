using UnityEngine;

public class V3CanvasManagerReciver_Script : MonoBehaviour
{
    [SerializeField] GameObject CanvasManager;
    [SerializeField] V3CanvasManager_Script V3CanvasManager_Script;

    private void Start()
    {
        CanvasManager = GameObject.Find("CanvasManager");
        V3CanvasManager_Script = V3CanvasManager_Script.GetComponent<V3CanvasManager_Script>();

    }
    public void OpenP1()
    {
        V3CanvasManager_Script.OpenP1();
    }

    public void OpenP2()
    {
        V3CanvasManager_Script.OpenP2();
    }

    public void OpenP3()
    {
        V3CanvasManager_Script.OpenP3();
    }
}
