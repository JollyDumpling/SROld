using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;

public class KeyScript : MonoBehaviour, ISaveable
{   
    [System.Serializable]
    public struct SaveData
    {
        public bool Activated;
    }

    public bool Activated;
    public bool NPCTrigger;
    public bool IsSkeletonKey;

    public GameObject[] Door;
    public GameObject[] SkullGateway;
    public GameObject NPCTriggerObject;

    public string KeyName;

    private GameObject DumpArea;
    
    public void Start()
    {
        DumpArea = GameObject.FindGameObjectWithTag("DumpArea");
        if (Activated == true)
        {
            gameObject.SetActive(true);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    public void KeyFunction()
    {
        if (IsSkeletonKey == false)
        {
            foreach ( GameObject door in Door)
            {
                door.GetComponent<DoorScript>().PickUpKey();
            }
        }
        if (IsSkeletonKey == true)
        {
            foreach ( GameObject SGW in SkullGateway)
            {
                SGW.GetComponent<InteractableScript>().PlayerHasKey = true;
            }
        }
        if (NPCTrigger == true)
        {
            NPCTriggerObject.SetActive(true);
        }
        Activated = false;
        gameObject.SetActive(false);
        gameObject.transform.position = DumpArea.gameObject.transform.position;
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
