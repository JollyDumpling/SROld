using System.Collections;
using System.Collections.Generic;
using Lowscope.Saving;
using UnityEngine;

public class LeverHandleScript : MonoBehaviour, ISaveable
{
    public struct SaveData
	{
        public bool LeverFound;
	}

    public bool LeverFound;

    public LeverScript LS;

    // Start is called before the first frame update
    void Start()
    {
        if(LeverFound == false)
        {
            gameObject.SetActive(true);
        }
        else
        {
            LS.LeverFound = true;
            gameObject.SetActive(false);
        }
    }
        
    public void PickupHandle()
    {
        LS.LeverFound = true;
        LeverFound = true;
        gameObject.SetActive(false);
    }

    public void OnLoad(string data)
    {
       SaveData saveData = JsonUtility.FromJson<SaveData>(data);
       LeverFound = saveData.LeverFound;
    }

    public string OnSave()
    {
        return JsonUtility.ToJson(new SaveData() 
        { 
            LeverFound = this.LeverFound,
        });
    }

    public bool OnSaveCondition()
    {
        return true;
    }
}
