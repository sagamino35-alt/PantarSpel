using TMPro;
using UnityEngine;

public class V3TrashLeft_Script : MonoBehaviour
{
    [SerializeField] int pant;
    [SerializeField] TextMeshProUGUI PointsText;
    [SerializeField] V3InventoryManager_Script InventoryManager_S;


    void Start()
    {

        pant = InventoryManager_S.trashInInventory;
    }
    void Update()
    {
        pant = InventoryManager_S.trashInInventory;
        PointsText.text = "Burkar kvar att panta: " + pant.ToString();
    }

    public void SubScore()
    {
        pant--;

    }

    
}
