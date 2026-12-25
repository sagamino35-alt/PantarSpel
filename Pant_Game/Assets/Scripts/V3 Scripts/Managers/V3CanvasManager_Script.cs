using UnityEngine;

public class V3CanvasManager_Script : MonoBehaviour
{
    [SerializeField] GameObject gameP1Find;
    [SerializeField] GameObject gameP2Recycle;
    [SerializeField] GameObject gameP3Shop;

    [SerializeField] V3RecycleSpawner_Script RecycleSpawner_S;
    [SerializeField] V3InventoryManager_Script InventoryManager_S;

    [SerializeField] V3TrashLeft_Script TrashLeft_txt;

    private void Start()
    {
        gameP1Find.SetActive(true);
        gameP2Recycle.SetActive(false);
        gameP3Shop.SetActive(false);

        HideCursor();
    }
    public void OpenP1()
    {
        Debug.Log("Clicked button, go to find");
        gameP1Find.SetActive(true);
        gameP2Recycle.SetActive(false);
        gameP3Shop.SetActive(false);

        HideCursor();
    }

    public void OpenP2()
    {
        Debug.Log("Clicked button, go to Recycle");
        gameP1Find.SetActive(false);
        gameP2Recycle.SetActive(true);
        gameP3Shop.SetActive(false);

        


        HideCursor();
    }

    public void OpenP3()
    {
        Debug.Log("Clicked button, go to Shop");
        gameP1Find.SetActive(false);
        gameP2Recycle.SetActive(false);
        gameP3Shop.SetActive(true);

        HideCursor();
    }


    private void HideCursor()
    {
        Cursor.visible = false;
    }
}
