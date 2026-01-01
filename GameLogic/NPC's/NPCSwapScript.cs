using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;

public class NPCSwapScript : MonoBehaviour, ISaveable
{   
    [System.Serializable]
    public struct SaveData
    {
        public bool Triggered;
        public bool Activated;
    }

    public GameObject NPC1;
    public GameObject NPC2;
    public GameObject DumpArea;
    public GameObject NextTrigger;
    public GameObject[] ObjectsToTurnOff;
    public GameObject[] ObjectsToTurnOn;

    public bool Triggered;
    public bool TriggerNext;
    public bool Activated;
    public bool TriggersObject;

    void Start()
    {
        if (Activated == false)
        {
            StartCoroutine("TurnOffNPCOnStartAfterDelay");
            ///gameObject.SetActive(false);
        }
        if (Triggered == true)
        {
            StartCoroutine("DeleteNPC");
            NPC1.transform.position = DumpArea.transform.position;
            NPC2.gameObject.transform.GetChild(0).gameObject.SetActive(true);
        }
    }

    public void SwapNPcs()
    {
        if (TriggerNext == true)
        {
            NextTrigger.SetActive(true);
        }
        foreach(GameObject GO in ObjectsToTurnOff)
        {
            if (TriggersObject == true)
            {
                GO.transform.gameObject.SetActive (false);
                GO.transform.gameObject.GetComponent<ObjectActivationScript>().Activated = false;
            }
        }
        foreach(GameObject GO in ObjectsToTurnOn)
        {
            if (TriggersObject == true)
            {
                GO.transform.gameObject.SetActive (true);
                GO.transform.gameObject.GetComponent<ObjectActivationScript>().Activated = true;
            }
        }
        NPC1.gameObject.transform.GetChild(0).GetComponent<DialogueManager>().Activated = false;
        NPC2.gameObject.transform.GetChild(0).GetComponent<DialogueManager>().Activated = true;
        Triggered = true;
        StartCoroutine("DeleteNPC");
        NPC1.transform.position = DumpArea.transform.position;
        NPC2.gameObject.transform.GetChild(0).gameObject.SetActive(true);
    }

    public IEnumerator TurnOffNPCOnStartAfterDelay()
	{	
        WaitForSeconds delay = new WaitForSeconds(.25f);
        yield return delay;
        gameObject.SetActive(false);
	}

    public IEnumerator DeleteNPC()
	{	
        WaitForSeconds delay = new WaitForSeconds(5f);
        yield return delay;
        NPC1.gameObject.transform.GetChild(0).GetComponent<DialogueManager>().Activated = false;
        NPC1.gameObject.transform.GetChild(0).gameObject.SetActive(false);
        gameObject.SetActive(false);
        StopCoroutine("DeleteNPC");
	}

    public void OnLoad(string data)
    {
       SaveData saveData = JsonUtility.FromJson<SaveData>(data);
       Triggered = saveData.Triggered;
       Activated = saveData.Activated;
    }

    public string OnSave()
    {
        return JsonUtility.ToJson(new SaveData() 
        { 
            Triggered= this.Triggered,
            Activated= this.Activated,
        });
    }

    public bool OnSaveCondition()
    {
        return true;
    }
}
