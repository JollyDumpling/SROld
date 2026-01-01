using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractableGlowScript : MonoBehaviour
{
    public Color StartColor;
    public Color FlashColor;
    [Range(0,10)]
    public float FlashSpeed;

    public bool DelayFinished;

    Renderer Renderer;

    public bool StopGlow;

    public void Awake()
    {
        DelayFinished = false;
        Renderer = GetComponent<Renderer>();
    }

    public void Stop()
    {
        Renderer.material.color = Color.white;
        StopGlow = true;
    }

    void Start()
    {
        StartCoroutine("GlowDelay");
    }

    void Update()
    {
        if(DelayFinished == true)
        {
            Renderer.material.color = Color.Lerp(StartColor, FlashColor, Mathf.PingPong(Time.time * FlashSpeed, 1));
        }
    }

    public IEnumerator GlowDelay()
	{	
        WaitForSeconds delay = new WaitForSeconds(Random.Range(0.1f,2.25f));
        yield return delay;
        DelayFinished = true;        
	}
}
