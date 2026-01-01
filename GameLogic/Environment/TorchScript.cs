using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TorchScript : MonoBehaviour
{   
    public AudioSource[] FlameAlight;
    public AudioSource[] FlameExtinguish;
    public ParticleSystem[] FlameParticle;
    public Light[] FlameLight;

    public bool PlayWhoosh;

    public void Alight()
    {
        StartCoroutine("TurnOnTorch");
    }

    public void Extinguish()
    {
        foreach(ParticleSystem PS in FlameParticle)
        {
            PS.Stop();
        }
        foreach(Light LT in FlameLight)
        {
            LT.enabled = false;
        }
        foreach(AudioSource AS in FlameAlight)
        {
            AS.Stop();
        }
    }

    public IEnumerator TurnOnTorch()
	{	
        WaitForSeconds delay = new WaitForSeconds(0f);
        yield return delay;    
        foreach(AudioSource AS in FlameAlight)
        {
            if(PlayWhoosh == true)
            {
                AS.Play();
            }
        }   
        foreach(ParticleSystem PS in FlameParticle)
        {
            PS.Play();
        }
        foreach(Light LT in FlameLight)
        {
            LT.enabled = true;
        }
	}
}
