using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;

public class GatewayScript : MonoBehaviour, ISaveable
{   
    [System.Serializable]
    public struct SaveData
    {
        public bool Open;
        public bool Closed;
    }

    public AudioSource OpenSound;
    public AudioSource CloseSound;

    public Animator GatewayAnims;

    public bool Open;
    public bool Closed;
    public bool keepAnimatorStateOnDisable;

    void Start()
    {   
        OpenSound.mute = true;
		CloseSound.mute = true;
        
        StartCoroutine("Timer");

        if (Open == true)
        {
            GatewayAnims.Play("GateWayOpen");
            OpenSound.Play();
        }
        else if (Closed == true)
        {
            GatewayAnims.Play("GateWayClose");
            CloseSound.Play();
        }
    }

    public void Interact()
    {
        if (Open == true)
        {
            GatewayAnims.Play("GateWayClose");
            CloseSound.Play();
            Open = false;
            Closed = true;
        }
        else if (Closed == true)
        {
            GatewayAnims.Play("GateWayOpen");
            OpenSound.Play();
            Open = true;
            Closed = false;
        }
    }

    public IEnumerator Timer()
	{	
		WaitForSeconds delay = new WaitForSeconds(1f);
		yield return delay;
		OpenSound.mute = false;
		CloseSound.mute = false;
	}

    public void OnLoad(string data)
    {
       SaveData saveData = JsonUtility.FromJson<SaveData>(data);
       Open = saveData.Open;
       Closed = saveData.Closed;
    }

    public string OnSave()
    {
        return JsonUtility.ToJson(new SaveData() 
        { 
            Open = this.Open,
            Closed = this.Closed,
        });
    }

    public bool OnSaveCondition()
    {
        return true;
    }
}
