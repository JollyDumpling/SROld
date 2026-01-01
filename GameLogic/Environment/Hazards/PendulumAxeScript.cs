using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;

public class PendulumAxeScript : MonoBehaviour, ISaveable
{
    [System.Serializable]
    public struct SaveData
    {
        public bool Activated;
    }

    public bool Activated;

    public float AxeSwingDelay;

    public void Start()
    {
        if (Activated == true)
        {
            StartCoroutine("SwingAxeAfterDelay");
        }
    }
    
    public IEnumerator SwingAxeAfterDelay()
	{	
        WaitForSeconds delay = new WaitForSeconds(AxeSwingDelay);
        yield return delay;  
        gameObject.GetComponent<Animator>().Play("PendulumAxe_Swing");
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
