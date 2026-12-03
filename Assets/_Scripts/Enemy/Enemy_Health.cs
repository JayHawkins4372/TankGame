//Author: Wade lawler
//Last Modified: 10/13/26
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Enemy_Health : MonoBehaviour
{
    public float maxHealth = 100;
    public float currentHealth;
    public GameObject[] pickupArray;
    Vector3 spawnPoint;

    //variables to manage damage flash
    public Object bodyObj;
    public Object leftTrackObj;
    public Object rightTrackObj;
    public Object turretObj;
    public Material bodyMat;
    public Material tracksMat;
    public Material turretMat;
    public Material damageMat;
    public float flashDuration;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void takeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        StartCoroutine(DoFlash());

        if (currentHealth <= 0)
        {
            TrySpawnPickup();
            Die();
        }
    }

    private void Die()
    {
        WaveManager manager = FindAnyObjectByType<WaveManager>();
        if (manager != null)
        {
            manager.EnemyKilled(); // Subtracts 1 from the live counter instantly
        }
        Destroy(gameObject);
    }
    private void TrySpawnPickup()
    {
        int chanceNumber;
        chanceNumber = Random.Range(1, 100);
        if(chanceNumber <= 35)
        {
            //Get random item from pickuplist and spawn it
            Vector3 spawnPoint = transform.position + (Vector3.up * 1);
            Instantiate(pickupArray[Random.Range(0, pickupArray.Length)], spawnPoint, transform.rotation);
        }
        else
        {
            return;
        }
    }

    //Damage Flash
    IEnumerator DoFlash()
    {
        bodyObj.GetComponent<MeshRenderer>().material = damageMat;
        leftTrackObj.GetComponent<MeshRenderer>().material = damageMat;
        rightTrackObj.GetComponent<MeshRenderer>().material = damageMat;
        turretObj.GetComponent<MeshRenderer>().material = damageMat;

        yield return new WaitForSeconds(flashDuration);

        bodyObj.GetComponent<MeshRenderer>().material = bodyMat;
        leftTrackObj.GetComponent<MeshRenderer>().material = tracksMat;
        rightTrackObj.GetComponent<MeshRenderer>().material = tracksMat;
        turretObj.GetComponent<MeshRenderer>().material = turretMat;
    }
}
