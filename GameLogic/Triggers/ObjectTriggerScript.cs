using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;

public class ObjectTriggerScript : MonoBehaviour, ISaveable
{
    [System.Serializable]
    public struct SaveData
    {
        public bool Activated;
    }

    public bool LockDoor;
    public bool UnlockDoor;
    public bool ActivateTrap;
    public bool TriggerObject;
    public bool Gateway;
    public bool Door;
    public bool Trap;
    public bool Activated;
    public bool OneTimeUse;
    public bool IntroBridge;
    public bool InitialIntroTrigger;
    public bool EndIntroSequence;
    public bool AnimatedBridge;
    public bool Portal;

    public GameObject AnimatedBridgeObject;
    public GameObject GatewayObject;
    public GameObject GameManager;
    public GameObject[] ObjectToTrigger;
    public GameObject[] TorchSet1;
    public GameObject[] TorchSet2;
    public GameObject[] TorchSet3;
    public GameObject NoneExplodedWall;
    public GameObject WallToExplode;
    public GameObject FirstRam;
    public GameObject SecondRam;

    public AudioSource IntroBridgeRise;

    public Animator[] GatewayAnims;
    public Animator IntroBridgeAnims;
    public Animator RamAnims;

    public void Trigger()
    {
        if (Gateway == true)
        {
            GatewayObject.GetComponent<GatewayScript>().Interact();
            if (OneTimeUse == true)
            {
                Activated = true;
                gameObject.SetActive(false);
            }
        }
        if (AnimatedBridge == true)
        {
            AnimatedBridgeObject.GetComponent<RisingBridgeScript>().StartCoroutine("Animate");
            if (OneTimeUse == true)
            {
                Activated = true;
                gameObject.SetActive(false);
            }
        }
        if (EndIntroSequence == true)
        {
            GameManager.GetComponent<GameManager>().StartCoroutine("EndIntroSequence");
            if (OneTimeUse == true)
            {
                Activated = true;
                gameObject.SetActive(false);
            }
        }
        if (InitialIntroTrigger == true)
        {
            StartCoroutine("InitialGameIntro");
        }
        if (Portal == true)
        {
            foreach (GameObject GO in ObjectToTrigger)
            {
                GO.gameObject.GetComponent<PortalScript>().StartCoroutine("ActivatePortal");
            }
        }
        if (Door == true)
        {
            foreach (GameObject GO in ObjectToTrigger)
            {
                GO.gameObject.GetComponent<DoorScript>().Interact();
            }
            if (OneTimeUse == true)
            {
                Activated = true;
                gameObject.SetActive(false);
            }
        }
        if (TriggerObject == true)
        {
            foreach (GameObject GO in ObjectToTrigger)
            {
                if (GO.gameObject.activeSelf == false)
                {
                    GO.SetActive(true);
                }
                else
                {
                    GO.SetActive(false);
                }
                
            }
            if (OneTimeUse == true)
            {
                Activated = true;
                gameObject.SetActive(false);
            }
        }

        if (IntroBridge == true)
        {
            IntroBridgeAnims.SetBool("Animate", true);
            IntroBridgeRise.PlayDelayed(.75f);
            if (OneTimeUse == true)
            {
                Activated = true;
                gameObject.SetActive(false);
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
    
    public IEnumerator InitialGameIntro()
	{	
        WaitForSeconds delay = new WaitForSeconds(1f);
        yield return delay;       
        foreach (GameObject GO1 in TorchSet1)
		{
			GO1.gameObject.GetComponent<TorchScript>().Alight();
		}
        yield return delay;
        foreach (GameObject GO1 in TorchSet2)
		{
			GO1.gameObject.GetComponent<TorchScript>().Alight();
		}
        yield return delay;
        foreach (GameObject GO3 in TorchSet3)
		{
			GO3.gameObject.GetComponent<TorchScript>().Alight();
		}
        yield return delay;
        yield return delay;
        yield return delay;
        yield return delay;
        yield return delay;
        yield return delay;
        if (OneTimeUse == true)
            {
                Activated = true;
                gameObject.SetActive(false);
            }
	}
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("EnvironmentalTrigger")) 
        {
            Debug.Log("SwapWall");
            NoneExplodedWall.SetActive(false);
            WallToExplode.SetActive(true);
            FirstRam.SetActive(false);
            SecondRam.SetActive(true);
            RamAnims.SetTrigger("Break");
        }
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
