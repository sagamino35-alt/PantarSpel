using UnityEngine;

public class V3ShopManagerReciver_Script : MonoBehaviour
{
    [SerializeField] V3ShopManager_Script ShopManager_S;
    [SerializeField] GameObject ShopManager;
    void Start()
    {
        ShopManager = GameObject.Find("ShopManager");
        ShopManager_S = ShopManager.GetComponent<V3ShopManager_Script>();
    }

    // Update is called once per frame
    public void BagUpgradeButton()
    {
        ShopManager_S.BagUpgradeButton();
    }

    public void HandUpgradeButton()
    {
        ShopManager_S.HandUpgradeButton();
    }

    public void FoodButton()
    {
        ShopManager_S.FoodButton();
    }
}
