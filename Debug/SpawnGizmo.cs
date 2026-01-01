using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnGizmo : MonoBehaviour
{
    public float SpawnerFacingDirection;
    
    public void Start()
    {
        SpawnerFacingDirection = transform.localEulerAngles.y;
    }
    // Update is called once per frame
    void Update()
    {
        Debug.DrawLine(gameObject.transform.position, gameObject.transform.forward * 5, Color.green);
    }

    void OnDrawGizmos() 
	{	
			Gizmos.color = Color.green; //Colors the gizmo red
			Gizmos.DrawLine(transform.position, transform.position + transform.forward * 3); //Draws a line gizmo and makes it draw to the front of the object and uses LineLength
	}
}
