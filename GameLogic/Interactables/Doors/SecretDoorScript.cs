using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;

public class SecretDoorScript : MonoBehaviour, ISaveable
{   
    [System.Serializable]
    public struct SaveData
    {
        public bool Activated;
        public int ActivatedTriggers;
    }

    public GameObject[] _InteractableScript;
    
    public bool Activated;

    public Animator SDAnims;

    public int ActivatedTriggers;

    public AudioSource FloorScrape;

    void Start()
    {
        if (Activated == true)
        {
            SDAnims.Play("MoveFloor");
        }
    }

    // Update is called once per frame
    public void Try()
    {
        if (ActivatedTriggers == _InteractableScript.Length)
        {
            this.Activated = true;
            SDAnims.Play("MoveFloor");
            Debug.Log("PlaySound");
            FloorScrape.PlayDelayed(.2f);
        }
    }

    public void OnLoad(string data)
    {
       SaveData saveData = JsonUtility.FromJson<SaveData>(data);
       Activated = saveData.Activated;
       ActivatedTriggers = saveData.ActivatedTriggers;
    }

    public string OnSave()
    {
        return JsonUtility.ToJson(new SaveData() 
        { 
            Activated = this.Activated,
            ActivatedTriggers = this.ActivatedTriggers,
        });
    }

    public bool OnSaveCondition()
    {
        return true;
    }
}
