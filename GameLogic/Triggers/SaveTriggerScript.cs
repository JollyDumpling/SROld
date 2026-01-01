using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;

public class SaveTriggerScript : MonoBehaviour, ISaveable
{
    [System.Serializable]
    public struct SaveData
    {
        public bool Activated;
    }

    public GameObject SpawnPointGO;
    public GameObject Trigger;

    public float CooldownDelay;

    public bool OnCooldown;
    public bool OneTimeUse;
    public bool IsSpawnPoint;
    public bool Activated;

    void Awake()
    {
        StartCoroutine("SaveTriggerCooldown");
        if (Activated == true)
        {
            Trigger.SetActive(false);
        }
    }

    public IEnumerator SaveTriggerCooldown()
	{	
        if (OneTimeUse == false)
        {
            Trigger.SetActive(false);
            OnCooldown = true;
            WaitForSeconds delay = new WaitForSeconds(CooldownDelay);	
            yield return delay;		
            OnCooldown = false;
            Trigger.SetActive(true);
            StopCoroutine("SaveTriggerCooldown");
        }
        else
        {
            Activated = true;
            Trigger.SetActive(false);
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
