using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;

public class LocationTriggerScript : MonoBehaviour
{
    [System.Serializable]
    public struct SaveData
    {
        public bool Activated;
    }

    public string LocationName;
    public string AreaName;
    public string LocationNameAlternate;

    public bool IsOneTimeUse;

    public GameObject NormalTriggers;

    public bool Activated;

    // Start is called before the first frame update
    void Start()
    {
        if (IsOneTimeUse == true)
        {
            if (Activated == true)
            {
                NormalTriggers.SetActive(true);
                gameObject.SetActive(false);
            }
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
