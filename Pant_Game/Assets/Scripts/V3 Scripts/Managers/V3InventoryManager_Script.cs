using TMPro;
using UnityEngine;

public class V3InventoryManager_Script : MonoBehaviour
{
    public int totalInventorySlots;
    public int trashInInventory;

    [SerializeField] V3ShopManager_Script ShopManager_Script;


    public TextMeshProUGUI CollectedTrashFG_txt;
    public TextMeshProUGUI TrashLeftRG_txt;



    public int redBottleCount = 0;
    public int greenBottleCount = 0;
    public int blueBottleCount = 0;
    public int orangeBottleCount = 0;
    public int yellowBottleCount = 0;

    private void Start()
    {
        trashInInventory = 0;


    }

    public void BagUpgrade1()
    {
        //Says to shop_script to execute code
        if (ShopManager_Script.bagUpgrade1 == true)
        {
            totalInventorySlots += 15;
        }
    }

    public void AddTrashToInv()
    {
        //Says to collect_script to execute code
        trashInInventory++;
    }

    void Update()
    {
        CollectedTrashFG_txt.text = "Burkar samlade: " + trashInInventory.ToString();
    }

    

}
