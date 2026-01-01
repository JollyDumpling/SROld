using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDoorChecker : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    void OnTriggerEnter(Collider col)
    {
        if(col.gameObject.tag == "Door" && col.gameObject.GetComponent<DoorScript>().DoorClosed == true && col.gameObject.GetComponent<DoorScript>().Boarded == false && col.gameObject.GetComponent<DoorScript>().Locked == false )
        {
            col.gameObject.GetComponent<DoorScript>().Interact();
        }
    }
}
