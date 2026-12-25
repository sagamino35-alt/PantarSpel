using UnityEngine;
using UnityEngine.UI;

public class V3ShopManager_Script : MonoBehaviour
{
    public bool bagUpgrade1;
    public bool bagUpgrade2;

    public bool handUpgrade1;
    public bool handUpgrade2;







    [SerializeField] V3MoneyManager_Script MoneyManager_Script;
    [SerializeField] V3InventoryManager_Script InventoryManager_Script;
    [SerializeField] V3EnergyManager_Script EnergyManager_Script;
    [SerializeField] V3PointerManager_Script PointerManager_Script;


    [SerializeField] int bag1Cost = 10;
    [SerializeField] int hand1Cost = 10;

    [SerializeField] int foodCost = 10;


    [SerializeField] Button bagUpgrade;
    [SerializeField] Button handUpgrade;
    [SerializeField] Button food;

    private void Start()
    {
        bagUpgrade1 = false;
        bagUpgrade2 = false;
    }

    public void BagUpgradeButton()
    {
        if (MoneyManager_Script.moneyAmount >= bag1Cost)
        {
            Debug.Log("You clicked the bag upgrade button!");
            bagUpgrade1 = true;

            InventoryManager_Script.BagUpgrade1();

            MoneyManager_Script.moneyAmount -= bag1Cost;
        }
        else
        {
            Debug.Log("you are too poor to buy bag1");
        }


    }
    public void HandUpgradeButton()
    {
        if (MoneyManager_Script.moneyAmount >= hand1Cost)
        {
            Debug.Log("You clicked the hand upgrade button");
            handUpgrade1 = true;


            EnergyManager_Script.HandUpgrade1();

            MoneyManager_Script.moneyAmount -= hand1Cost;

            PointerManager_Script.ChangeToP2();


        }
        else
        {
            Debug.Log("you are too poor to buy hand1");
        }
    }

    public void FoodButton()
    {
        if (MoneyManager_Script.moneyAmount >= foodCost)
        {
            MoneyManager_Script.moneyAmount -= foodCost;
            EnergyManager_Script.AddFood();
        }
        else
        {
            Debug.Log("you are too poor to buy food");
        }
    }
}
