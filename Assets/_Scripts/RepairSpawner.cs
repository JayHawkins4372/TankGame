using System.Collections;
using UnityEngine;

public class RepairSpawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private bool isRepairSpawned;
    public int respawnCooldown;
    public GameObject repairKit;
    private GameObject targetedKit;

    void Start()
    {
        SpawnRepairKit();
    }

    private void FixedUpdate()
    {
        if(targetedKit == null && isRepairSpawned == true)
        {
            isRepairSpawned = false;
            StartCoroutine(StartCooldown());
        }
    }

    private void SpawnRepairKit()
    {
        GameObject newObj = GameObject.Instantiate(repairKit, transform.position, transform.rotation);
        newObj.transform.parent = transform;
        targetedKit = newObj;
        isRepairSpawned = true;
    }

    IEnumerator StartCooldown()
    {
        yield return new WaitForSeconds(respawnCooldown);
        SpawnRepairKit();
    }
}
