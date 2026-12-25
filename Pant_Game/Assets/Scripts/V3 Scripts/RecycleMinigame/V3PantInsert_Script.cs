using System.Collections;
using UnityEngine;

public class V3PantInsert_Script : MonoBehaviour
{
    [SerializeField] private DragTest4 dragTest;
    [SerializeField] private V3RecycleSpawner_Script Spawner_S;
    [SerializeField] private V3InventoryManager_Script InventoryManager_S;


    private void Update()
    {
        dragTest = FindAnyObjectByType<DragTest4>();

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (dragTest.move == true)
        {
            StartCoroutine(WaitDetection(collision));
        }
           
    }

    IEnumerator WaitDetection(Collider2D collision)
    {
        yield return new WaitForSeconds(0.3f);
        if (dragTest.move == true)
        {
            if (collision.CompareTag("Bottle_Red"))
            {

                Debug.Log("Red bottle detected");

                StartCoroutine(WaitForDestroy(collision));

            }
        }
        else
        {
            Debug.Log("Moved out of insert");
        }
    }
    IEnumerator WaitForDestroy(Collider2D collision)
    {
        dragTest.InsertedBottle();
        yield return new WaitForSeconds(1f);
        Spawner_S.trashAmountOS = 0;
        Destroy(collision.gameObject);
    }

}
