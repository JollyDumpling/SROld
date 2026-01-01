using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioPlayerScript : MonoBehaviour
{
    public AudioSource SoundEffect;
    public float Delay;
    public float PitchMax;
    public float PitchMin;
    public float StartDelay;
    public float MaxRange;
    public float MaxVolume;

    public bool NoSound;
    public bool HasStartDelay;

    public GameObject Player;


    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");

        if (HasStartDelay == false)
        {
            StartCoroutine("PlaySoundAfterDelay");
        }
        if (HasStartDelay == true)
        {
            StartCoroutine("StartDelayTimer");
        }
    }

    public IEnumerator PlaySoundAfterDelay()
	{	
            SoundEffect.pitch = Random.Range(PitchMin, PitchMax);
            WaitForSeconds delay = new WaitForSeconds(Delay);

            if (Vector3.Distance(Player.transform.position, transform.position) < MaxRange & NoSound == false)
            {
                SoundEffect.Play();		
            }
            yield return delay;
            StartCoroutine("PlaySoundAfterDelay");
	}

    public IEnumerator StartDelayTimer()
	{	
		WaitForSeconds delay = new WaitForSeconds(StartDelay);
		yield return delay;
        StartCoroutine("PlaySoundAfterDelay");
	}
}
