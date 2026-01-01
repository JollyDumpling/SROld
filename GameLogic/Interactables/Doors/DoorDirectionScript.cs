using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorDirectionScript : MonoBehaviour {

	public GameObject[] Door;

	public void SetDirectionFront()
	{	
		foreach (GameObject door in Door)
		{
			door.GetComponent<DoorScript>().OpenBackwards = false;
			door.GetComponent<DoorScript>().OpenForwards = true;
		}
	}

	public void SetDirectionBack()
	{
		foreach (GameObject door in Door)
		{
			door.GetComponent<DoorScript>().OpenForwards = false;
			door.GetComponent<DoorScript>().OpenBackwards = true;
		}
	}

}
