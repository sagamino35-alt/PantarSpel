using TMPro;
using UnityEngine;

public class V3MeterManager_Script : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI MoneyTxt;
    [SerializeField] TextMeshProUGUI FoodTxt;
    [SerializeField] TextMeshProUGUI EnergyTxt;

    [SerializeField] V3MoneyManager_Script MoneyManager;
    [SerializeField] V3EnergyManager_Script EnergyManager;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        MoneyTxt.text = ("Money: " + MoneyManager.moneyAmount.ToString());
        FoodTxt.text = ("Food: " + EnergyManager.foodAmount.ToString());
        EnergyTxt.text = ("Energy: " + EnergyManager.EnergyPoints.ToString());
    }
}
