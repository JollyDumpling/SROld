using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;

public class DoorScript : MonoBehaviour, ISaveable {

	[System.Serializable]
	public struct SaveData
	{
		public bool Locked;
		public bool PlayerHasKey;
		public bool DoorClosed;
		public bool OpenForwards;
		public bool OpenBackwards;
		public bool DoorOpenFront;
		public bool DoorOpenBack;
		public bool Boarded;

		public int KeysNeeded;
	}

	public Animator DoorAnims;
	public Animator UnlockFront;
	public Animator UnlockBack;

	public bool Locked;
	public bool PermaLocked;
	public bool Boarded;
	
	public bool DoorClosed;
	public bool PlayerHasKey;
	public bool NeedsKey;

	public int KeysNeeded;

	public bool DoorMoving;

	public bool OpenForwards;
	public bool OpenBackwards;
	public bool DoorOpenFront;
	public bool DoorOpenBack;
	public bool DoubleDoor;

	public bool keepAnimatorStateOnDisable;

	public GameObject[] Front;
	public GameObject[] Back;

	public GameObject Key;

	public List<GameObject> Planks = new List<GameObject>();

	public DoorScript _DoorScript;
	
	public AudioSource CloseDoor;
	public AudioSource OpenDoor;
	public AudioSource CheckDoor;
	public AudioSource UnlockDoor;

	void Start()
	{
		OpenDoor.mute = true;
		CloseDoor.mute = true;

		StartCoroutine("Timer");
		SetDoorStatesOnLoad();
	}

	void SetDoorStatesOnLoad()
	{
		if (DoorOpenBack == true)
		{
			StartCoroutine("OpenDoorBackwards");
		}
		if (DoorOpenFront == true)
		{
			StartCoroutine("OpenDoorForwards");
		}
	}
	
	void Update()
	{
		if (KeysNeeded == 0)
		{
			PlayerHasKey = true;
		}
		if (Planks.Count == 0)
		{
			Boarded = false;
		}
		if (OpenForwards == true)
		{
			foreach (GameObject front in Front)
			{
				front.SetActive(false);
			}
			
			foreach (GameObject back in Back)
			{
				back.SetActive(true);
			}
		}	

		if (OpenBackwards == true)
		{
			foreach (GameObject front in Front)
			{
				front.SetActive(true);
			}

			foreach (GameObject back in Back)
			{
				back.SetActive(false);
			}
		}	
	}

	public void PickUpKey()
	{
		KeysNeeded = KeysNeeded - 1;
	}

	public void Unlock()
	{
		UnlockDoor.Play();
		if (OpenForwards == true)
		{
			UnlockFront.SetBool("Unlocked", true);
		}
		if (OpenBackwards == true)
		{
			UnlockBack.SetBool("Unlocked", true);
		}
		if (DoubleDoor == true)
		{
			if (_DoorScript.OpenForwards == true)
			{
				_DoorScript.UnlockFront.SetBool("Unlocked", true);
			}
			if (_DoorScript.OpenBackwards == true)
			{
				_DoorScript.UnlockBack.SetBool("Unlocked", true);
			}
			_DoorScript.Locked = false;
		}

		Locked = false;
	}

	public void Interact()
	{
		if (Locked == true && DoorMoving == false )
		{
			StartCoroutine("TryDoor");
		}

		if (Boarded == true)
		{
			StartCoroutine("TryDoor");
		}
		
		if (DoorMoving == false && Locked == false)
		{
			if (OpenForwards == true && DoorOpenBack == false && DoorClosed == true)
			{
				StartCoroutine("OpenDoorForwards");
			}

			if (DoorOpenFront == true && DoorClosed == false)
			{
				StartCoroutine("CloseDoorForwards");
			}

			if (OpenBackwards == true && DoorOpenBack == false && DoorClosed == true)
			{
				StartCoroutine("OpenDoorBackwards");
			}

			if (DoorOpenBack == true && DoorClosed == false)
			{
				StartCoroutine("CloseDoorBackwards");
			}
			
		}
	}

	public IEnumerator Timer()
	{	
		WaitForSeconds delay = new WaitForSeconds(1f);
		yield return delay;
		OpenDoor.mute = false;
		CloseDoor.mute = false;
	}

	public IEnumerator OpenDoorForwards()
	{	
		DoorMoving = true;
		if (DoubleDoor == false)
		{
			DoorAnims.Play("OpenDoorForwards");
		}
		else
		{
			_DoorScript.DoorMoving = true;
			DoorAnims.Play("DoubleOpenDoorForwards");
		}
		if (!OpenDoor.isPlaying || !OpenDoor.isPlaying && !_DoorScript.OpenDoor.isPlaying) 
		{
			OpenDoor.Play();
		}
		WaitForSeconds delay = new WaitForSeconds(.5f);
		yield return delay;

		if(DoubleDoor == true)
		{
			_DoorScript.DoorOpenBack = false;
			_DoorScript.DoorOpenFront = true;
			_DoorScript.DoorClosed = false;
			_DoorScript.DoorMoving = false;

		}

		DoorOpenBack = false;
		DoorOpenFront = true;
		DoorClosed = false;
		DoorMoving = false;
	}
	
	public IEnumerator CloseDoorForwards()
	{	
		if (!CloseDoor.isPlaying || !CloseDoor.isPlaying && !_DoorScript.CloseDoor.isPlaying) 
		{
			CloseDoor.Play();
		}
		DoorMoving = true;
		if (DoubleDoor == false)
		{
			DoorAnims.Play("CloseDoorForwards");
		}
		else
		{
			_DoorScript.DoorMoving = true;
			DoorAnims.Play("DoubleCloseDoorForwards");
		}
		WaitForSeconds delay = new WaitForSeconds(.5f);
		yield return delay;

		if(DoubleDoor == true)
		{
			_DoorScript.DoorOpenBack = false;
			_DoorScript.DoorOpenFront = false;
			_DoorScript.DoorClosed = true;
			_DoorScript.DoorMoving = false;
		}

		DoorOpenBack = false;
		DoorOpenFront = false;
		DoorClosed = true;
		DoorMoving = false;
	}

	public IEnumerator OpenDoorBackwards()
	{	
		DoorMoving = true;
		if (DoubleDoor == false)
		{
			DoorAnims.Play("OpenDoorBackwards");
		}
		else
		{
			_DoorScript.DoorMoving = true;
			DoorAnims.Play("DoubleOpenDoorBackwards");
		}
		if (!OpenDoor.isPlaying || !OpenDoor.isPlaying && !_DoorScript.OpenDoor.isPlaying) 
		{
			OpenDoor.Play();
		}
		WaitForSeconds delay = new WaitForSeconds(.5f);
		yield return delay;

		if(DoubleDoor == true)
		{
			_DoorScript.DoorOpenBack = true;
			_DoorScript.DoorOpenFront = false;
			_DoorScript.DoorClosed = false;
			_DoorScript.DoorMoving = false;
		}

		DoorOpenBack = true;
		DoorOpenFront = false;
		DoorClosed = false;
		DoorMoving = false;
	}
	
	public IEnumerator CloseDoorBackwards()
	{	
		if (!CloseDoor.isPlaying || !CloseDoor.isPlaying && !_DoorScript.CloseDoor.isPlaying) 
		{
			CloseDoor.Play();
		}
		DoorMoving = true;
		if (DoubleDoor == false)
		{
			DoorAnims.Play("CloseDoorBackwards");
		}
		else
		{
			_DoorScript.DoorMoving = true;
			DoorAnims.Play("DoubleCloseDoorBackwards");
		}
		WaitForSeconds delay = new WaitForSeconds(.5f);
		yield return delay;
		if(DoubleDoor == true)
		{
			_DoorScript.DoorOpenBack = false;
			_DoorScript.DoorOpenFront = false;
			_DoorScript.DoorClosed = true;
			_DoorScript.DoorMoving = false;
		}

		DoorOpenBack = false;
		DoorOpenFront = false;
		DoorClosed = true;
		DoorMoving = false;
	}

	public IEnumerator TryDoor()
	{	
		CheckDoor.Play();
		DoorMoving = true;
		if (DoubleDoor == false)
		{
			DoorAnims.Play("DoorLocked");
		}
		else
		{
			_DoorScript.DoorMoving = true;
			DoorAnims.Play("DoubleDoorLocked");
		}
		WaitForSeconds delay = new WaitForSeconds(.5f);
		yield return delay;
		if (DoubleDoor == true)
		{
			_DoorScript.DoorMoving = false;
		}
		DoorMoving = false;
	}

	public void OnLoad(string data)
    {
       SaveData saveData = JsonUtility.FromJson<SaveData>(data);
       Locked = saveData.Locked;
       PlayerHasKey = saveData.PlayerHasKey;
	   DoorClosed = saveData.DoorClosed;
	   OpenForwards = saveData.OpenForwards;
	   OpenBackwards = saveData.OpenBackwards;
	   DoorOpenFront = saveData.DoorOpenFront;
	   DoorOpenBack = saveData.DoorOpenBack;
	   Boarded = saveData.Boarded;
	   KeysNeeded = saveData.KeysNeeded;
    }

    public string OnSave()
    {
        return JsonUtility.ToJson(new SaveData() 
        { 
            Locked = this.Locked,
            PlayerHasKey = this.PlayerHasKey,
			DoorClosed = this.DoorClosed,
			OpenForwards = this.OpenForwards,
			OpenBackwards = this.OpenBackwards,
			DoorOpenFront = this.DoorOpenFront,
			DoorOpenBack = this.DoorOpenBack,
			Boarded = this.Boarded,
			KeysNeeded = this.KeysNeeded,
        });
    }

    public bool OnSaveCondition()
    {
        return true;
    }
}
