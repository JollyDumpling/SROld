using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;

public class ObjectActivationScript : MonoBehaviour, ISaveable
{
    [System.Serializable]
    public struct SaveData
    {
        public bool Activated;
    }

    public bool Activated;

    public void Start()
    {
        if (Activated == false)
        {
            gameObject.SetActive(false);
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
