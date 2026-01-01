using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;

public class EffectTrigger : MonoBehaviour, ISaveable
{
    [System.Serializable]
    public struct SaveData
    {
        public bool Activated;
    }

    public bool Activated;
    public bool Used;
    public bool OneTimeUse;
    public bool SoundEffect;
    public bool ScreenEffect;

    public ParticleSystem[] ParticlesToTrigger;

    public AudioSource SoundToPlay;

    public void Trigger()
    {
        if (Used == false)
        {
            foreach (ParticleSystem PTT in ParticlesToTrigger)
			{
				PTT.Play();
			}
            if (SoundEffect == true)
            {
                Used = true;
                SoundToPlay.Play();
                if (OneTimeUse == true)
                {
                    StartCoroutine("TurnOffAfterDelay");
                }
            }
            if (ScreenEffect == true)
            {
                Used = true;
                Camera.main.GetComponent<ScreenShake>().StartCoroutine("ShakeScreen");
                if (OneTimeUse == true)
                {
                    StartCoroutine("TurnOffAfterDelay");
                }
            }
        }
    }

    public void Start()
    {
        if (OneTimeUse && Activated == true)
        {
            gameObject.SetActive(false);
        }
    }

    public IEnumerator TurnOffAfterDelay()
	{	
        WaitForSeconds delay = new WaitForSeconds(4f);
        yield return delay;
        Activated = true;
        gameObject.SetActive(false);
	}
    
    public void OnLoad(string data)
    {
       SaveData saveData = JsonUtility.FromJson<SaveData>(data);
       Activated = saveData.Activated;
    }

    public string OnSave()
    {
        return JsonUtility.ToJson(new SaveData() 
        { 
            Activated = this.Activated,
        });
    }

    public bool OnSaveCondition()
    {
        return true;
    }
}
