using System.Collections;
using UnityEngine;

public class SpikeTrapScript : MonoBehaviour
{
    public bool IsTriggerable;
    public bool StaticAnimated;
    public bool Animating;
    public bool NoSound;

    public GameObject[] SpikeArray; // Array of spike GameObjects

    public float TriggerDelay;
    public float Cooldown;
    public float MaxRange;

    public AudioSource SpikeSound;

    public GameObject Player;

    private int currentIndex = 0;

    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");

        if (IsTriggerable == false && StaticAnimated == true)
        {
            StartCoroutine("AutoAnimateSpikes");
        }
    }

    public IEnumerator PlayerTriggerSpikes()
    {
        Animating = true;
        gameObject.GetComponent<Animator>().SetBool("Triggered", true);
        if (Vector3.Distance(Player.transform.position, transform.position) < MaxRange && NoSound == false)
        {
            SpikeSound.Play();
        }
        WaitForSeconds delay = new WaitForSeconds(1f);
        yield return delay;
        gameObject.GetComponent<Animator>().SetBool("Triggered", false);
        Animating = false;
    }

    public IEnumerator AutoAnimateSpikes()
    {
        WaitForSeconds spikeDelay = new WaitForSeconds(TriggerDelay);

        while (true) // Infinite loop for continuous sequence
        {
            foreach (GameObject spike in SpikeArray)
            {
                if (IsTriggerable == false && StaticAnimated == true)
                {
                    yield return spikeDelay;
                    Animating = true;
                    spike.GetComponent<Animator>().SetBool("Triggered", true);
                    if (Vector3.Distance(Player.transform.position, transform.position) < MaxRange && NoSound == false)
                    {
                        SpikeSound.Play();
                    }
                    yield return new WaitForSeconds(spike.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).length);
                    spike.GetComponent<Animator>().SetBool("Triggered", false);
                    Animating = false;
                }
                else if (IsTriggerable == false && StaticAnimated == false)
                {
                    Animating = true;
                    
                    spike.GetComponent<Animator>().SetBool("Triggered", true);
                    if (Vector3.Distance(Player.transform.position, transform.position) < MaxRange && NoSound == false)
                    {
                        SpikeSound.Play();
                    }
                    yield return new WaitForSeconds(1f);
                    spike.GetComponent<Animator>().SetBool("Triggered", false);
                    Animating = false;
                }

                yield return null; // Optional delay between spikes
            }

            yield return new WaitForSeconds(Cooldown); // Cooldown between sequences
        }
    }
}
