using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;
using MFPP;

public class Puzzle_MissingObjectScript : MonoBehaviour, ISaveable
{
    public struct SaveData
	{
        public bool ObjectFound;
        public bool ObjectPlaced;
        public bool Activated;
	}

    [Header("General")]
	[Space]
    public bool Activated;

    public Animator ParentAnims;

    public AudioSource ParentAnimateSound;
    public AudioSource TargetAudioSource;

    public string ObjectName;

    public Animator ObjectToTrigger_Completion;

    [Header("Parent")]
	[Space]
    public bool IsParent;
    public bool ObjectPlaced;

    [Header("Objects")]
	[Space]
    public bool IsObject;
    public bool ObjectFound;

    public GameObject MissingObjectPlaceHolder;
    public GameObject RealMissingObject;

    public Puzzle_MissingObjectScript _ParentScript;
    public InteractableGlowScript[] _GlowScripts;

    void Start()
    {
        if(Activated == true)
        {
            ParentAnims.SetTrigger("Activate");
            TriggerObject();
            foreach (InteractableGlowScript GS in _GlowScripts)
            {
                GS.Stop();
            }
        }
        if(ObjectFound == true)
        {
            RealMissingObject.SetActive(true);
        }
    }

    public void Interact()
    {
        if (IsParent == true && ObjectFound == true && ObjectPlaced == false)
        {
            MissingObjectPlaceHolder.SetActive(true);
            ObjectPlaced = true;
            ActivateObject();
        }
        if (IsObject == true)
        {
            gameObject.SetActive(false);
            _ParentScript.ObjectFound = true;
        }
    }

    public void ActivateObject()
    {
        if (Activated == false)
        {
            Activated = true;
            ParentAnimateSound.Play();
            foreach (InteractableGlowScript GS in _GlowScripts)
            {
                GS.Stop();
            }
            ParentAnims.SetTrigger("Activate");
            Invoke("TriggerObject", 1f);
        }
    }

    public void TriggerObject()
    {
        TargetAudioSource.Play();
        ObjectToTrigger_Completion.SetTrigger("Activate");
    }

    public void OnLoad(string data)
    {
       SaveData saveData = JsonUtility.FromJson<SaveData>(data);
       ObjectFound = saveData.ObjectFound;
       Activated= saveData.Activated;
       ObjectPlaced = saveData.ObjectPlaced;
    }

    public string OnSave()
    {
        return JsonUtility.ToJson(new SaveData() 
        { 
            ObjectFound = this.ObjectFound,
            Activated = this.Activated,
            ObjectPlaced = this.ObjectPlaced,
        });
    }

    public bool OnSaveCondition()
    {
        return true;
    }

}
