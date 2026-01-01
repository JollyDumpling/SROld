using System.Collections;
using System.Collections.Generic;
using Lowscope.Saving;
using UnityEngine;

public class LeverScript : MonoBehaviour, ISaveable
{
    public struct SaveData
	{
        public bool LeverMissing;
        public bool LeverFound;
	}

    public bool LeverMissing;
    public bool LeverFound;
    public bool LeverObject;

    public GameObject Lever;

    public InteractableGlowScript IGS;

    public Collider MyCollider;

    // Start is called before the first frame update
    void Start()
    {
        if(LeverMissing == true)
        {
            IGS.enabled = true;

            MyCollider.enabled = true;
            Lever.SetActive(false);
        }    
        else
        {
            IGS.enabled = false;
            Lever.SetActive(true);
            MyCollider.enabled = false;
        }
    }
        
    public void AttachLever()
    {
        if (LeverFound == true)
        {
            IGS.enabled = false;
            LeverMissing = false;
            MyCollider.enabled = false;
            Lever.SetActive(true);
        }
    }

    public void OnLoad(string data)
    {
       SaveData saveData = JsonUtility.FromJson<SaveData>(data);
       LeverMissing = saveData.LeverMissing;
       LeverFound = saveData.LeverFound;
    }

    public string OnSave()
    {
        return JsonUtility.ToJson(new SaveData() 
        { 
            LeverMissing = this.LeverMissing,
            LeverFound = this.LeverFound,
        });
    }

    public bool OnSaveCondition()
    {
        return true;
    }
}
