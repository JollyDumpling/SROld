using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;

public class BreakableScript : MonoBehaviour, ISaveable
{   
    public struct SaveData
	{
		public bool Broken;
	}

    public ParticleSystem BreakParticles;

    public GameObject Door;
    public GameObject BlockerParent;
    public GameObject BrokenBoard;

    public AudioSource BreakSound;

    public bool Broken;
    public bool DoorPlanks;
    public bool Blocker;

    void Start()
    {
        if (Broken == false)
        {
            gameObject.SetActive(true);
        }
        else
        if(Blocker == true && Broken == true)
        {
            BlockerParent.GetComponent<BlockerParent>().NumberOfBoardsActive -= 1;
        }

    }
    
	public IEnumerator Break()
	{		
		WaitForSeconds delay = new WaitForSeconds(.3f);
		yield return delay;
        if (DoorPlanks == true)
        {
            Door.GetComponent<DoorScript>().Planks.Remove(gameObject);
        }
        BreakSound.Play();
        Broken = true;
        BrokenBoard.SetActive(true);
        gameObject.SetActive(false);
        BreakParticles.Play();
        if(Blocker == true)
        {
        BlockerParent.GetComponent<BlockerParent>().NumberOfBoardsActive -= 1;
        }
		StopCoroutine("Break");
	}

    public void OnLoad(string data)
    {
       SaveData saveData = JsonUtility.FromJson<SaveData>(data);
       Broken = saveData.Broken;
    }

    public string OnSave()
    {
        return JsonUtility.ToJson(new SaveData() 
        { 
            Broken = this.Broken,
        });
    }

    public bool OnSaveCondition()
    {
        return true;
    }
}
