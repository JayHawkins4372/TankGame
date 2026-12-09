using UnityEngine;
using System.Collections;

public class VFX_Lifetime : MonoBehaviour
{

    public int lifetime = 10;

    void Start()
    {
        StartCoroutine(Countdown());
    }


    private IEnumerator Countdown()
    {
        while (lifetime > 0)
        {
            yield return new WaitForSeconds(1f);
            lifetime--;
        }

        Destroy(gameObject);
    }
}
