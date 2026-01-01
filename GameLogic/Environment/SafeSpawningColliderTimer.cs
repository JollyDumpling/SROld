using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SafeSpawningColliderTimer : MonoBehaviour
{
    public float DelayTimer;

    public Collider Collider;

    void Start()
    {
        StartCoroutine("EnableTrigger");
    }

    public IEnumerator EnableTrigger()
	{	
        WaitForSeconds delay = new WaitForSeconds(DelayTimer);     

        yield return delay;  

        Collider.enabled = true;
	}
}
