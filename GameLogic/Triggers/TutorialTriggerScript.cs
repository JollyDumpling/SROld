using Lowscope.Saving;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;

public class TutorialTriggerScript : MonoBehaviour, ISaveable{

    [System.Serializable]
    public struct SaveData
    {
        public bool Activated;
    }
    
    public bool Activated;

    public GameObject TutorialSlide;
    public GameObject QuestionMark;

    public void Display()
    {
        QuestionMark.SetActive(false);
        TutorialSlide.SetActive(true);
    }

    void Start()
    {
        if (Activated == true)
        {
            QuestionMark.SetActive(false);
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
