using UnityEngine;

public class V3RecycleSpawner_Script : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] GameObject BottlePrefab;
    [SerializeField] private GameObject spawnPoint;
    public int trashAmountOS = 0;
    [SerializeField] int clickCount = 0;
    [SerializeField] InventoryManager_Script inventoryManager;

    void Start()
    {

    }



    public void SetClickCount()
    {
        clickCount = inventoryManager.trashInInventory;
    }


    private void OnMouseDown()
    {
        clickCount--;
        if (clickCount >= 0)
        {
            Debug.Log("Spawner clicked and there is trash in bag");
            Instantiate<GameObject>(BottlePrefab, spawnPoint.transform.position, Quaternion.identity);

        }
        else
        {
            Debug.Log("No trash");
        }

        if (trashAmountOS == 0)
        {
            trashAmountOS++;
            Debug.Log("Spawner clicked");
            Instantiate<GameObject>(BottlePrefab, spawnPoint.transform.position, Quaternion.identity);
        }
        else
        {
            Debug.Log("¨Too many trash on screen");
        }




    }
}
