using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoneScript : MonoBehaviour
{
    public bool IsParent;
    public bool IsCorpse;

    public float radius = 5.0F;
    public float power = 10.0F;
    public float ChanceToDestroy;

    public AudioSource DeathSound;

    void Start()
    {
        if (IsCorpse == false)
        {
             if (IsParent == true)
            {
                DeathSound.Play();
            }
            else
            {
                Vector3 explosionPos = transform.position;
                Collider[] colliders = Physics.OverlapSphere(explosionPos, radius);
                foreach (Collider hit in colliders)
                {
                    Rigidbody rb = hit.GetComponent<Rigidbody>();

                    if (rb != null)
                        rb.AddExplosionForce(power, explosionPos, radius, 3.0F);
                }
            }
        }
        else 
        {
            if (Random.Range(0, 1f) < ChanceToDestroy)
            {
                gameObject.SetActive(false);
            }
            // else
            // {
            //     StartCoroutine("DisablePhysics");
            // }
        }
       
    }

    public IEnumerator DisablePhysics()
	{	
		WaitForSeconds delay = new WaitForSeconds(10f);	
		yield return delay;

        gameObject.GetComponent<Rigidbody>().useGravity = false;
        gameObject.GetComponent<Collider>().isTrigger = true;
	}
}
