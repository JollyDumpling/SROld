using System.Collections;
using System.Collections.Generic;
using Mono.Simd;
using UnityEngine;

public class SaveBookScript : MonoBehaviour
{

    public AudioSource SaveBookSounds;

    public float CooldownTimer;
    public bool Cooldown;

    public Animator BookAnims;

    public Collider Collider;

    public IEnumerator UseSaveBook()
	{	
        Collider.enabled = false;
        Cooldown = true;
		WaitForSeconds delay = new WaitForSeconds(CooldownTimer);
        SaveBookSounds.Play();
        BookAnims.SetTrigger("UseBook");
        yield return delay;
        Cooldown = false;
        Collider.enabled = true;
	}

}
