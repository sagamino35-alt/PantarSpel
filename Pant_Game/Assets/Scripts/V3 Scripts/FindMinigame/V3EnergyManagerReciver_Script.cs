using UnityEngine;

public class V3EnergyManagerReciver_Script : MonoBehaviour
{
    [SerializeField] V3EnergyManager_Script EnergyManager;

    //Scriptet som ät knappen har i scenen. Den hittar energy manager och kallar på energy manager när du klickar knappen
    private void Start()
    {
        EnergyManager = FindAnyObjectByType<V3EnergyManager_Script>();
    }

    public void EatFood()
    {
        EnergyManager.EatFood();
    }
}
