//Author: Wade lawler
//Last Modified: 10/29/26
//Last Modified: 10/06/2026 (Jorge Lopez-Sotelo)
using UnityEngine;

public class Shell : MonoBehaviour
{
    [SerializeField] GameObject explosionPF;  //Drop PF_Explosion on here from VFX
    [SerializeField] GameObject shellExplosion; // VFX for shell exploding
    [SerializeField] GameObject damagePopupPrefab; // for Ui

    public float Bulletspeed = 10f;
    public float lifetime = 10f;
    public float damage = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        // Move the object forward relative to its own current rotation every frame
        transform.Translate(Vector3.up * Bulletspeed * Time.deltaTime);
    }

    // This handles the despawning when hitting something
    private void OnCollisionEnter(Collision collision)
    {
        //if collide with player, ignore


        if (collision.gameObject.CompareTag("Player") || collision.transform.root.CompareTag("Player"))
        {
           // Debug.Log("Found player, ignored collision");
            return;

        }
        else if (collision.gameObject.CompareTag("EnemyShell") || collision.transform.root.CompareTag("EnemyShell"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
            return;
        }
        else if (collision.gameObject.CompareTag("Terrain") || collision.transform.root.CompareTag("Terrain"))
        {
          //  Debug.Log("hit terrain, ignoring collision");
            return;
        }
        // 1. Check if the object we ran into has the "Enemy" tag or its parent
        else if (collision.gameObject.CompareTag("Enemy") || collision.transform.root.CompareTag("Enemy"))
        {
            Enemy_Health enemy = collision.gameObject.GetComponent<Enemy_Health>();

            if (enemy != null)
            {
                enemy.takeDamage(damage);
              //  Debug.Log("Found and dealt damage to enemy");

                //for damage Ui
                Vector3 spawnPos = enemy.transform.position + Vector3.up * 2.5f;
                GameObject popup = Instantiate(damagePopupPrefab, spawnPos, Quaternion.identity);

                // Pass the damage number to the text script
                DamageTextEffect effectScript = popup.GetComponent<DamageTextEffect>();
                if (effectScript != null)
                {
                    // Pass the damage number AND the enemy transform so it tracks
                    effectScript.SetupPopup(damage, enemy.transform);
                }
            }

            
            if (explosionPF != null)
                Instantiate(explosionPF, collision.transform.root.position, Quaternion.identity);
           if (shellExplosion != null)
                Instantiate(shellExplosion, collision.transform.root.position, Quaternion.identity);
            Destroy(gameObject);
            return;
        }


        else
        {
          //  Debug.Log("Collided with something else, destroying self");
            Destroy(gameObject);
            // Destroy this shell immediately on impact
            //Destroy(gameObject);
        }
    }
}
