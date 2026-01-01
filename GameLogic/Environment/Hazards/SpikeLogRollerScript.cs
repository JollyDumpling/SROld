using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpikeLogRollerScript : MonoBehaviour
{

    public Transform StartPoint;
    public Transform EndPoint;

    public float TravelTime;

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.Lerp(StartPoint.transform.position, EndPoint.transform.position, Mathf.PingPong(Time.time, TravelTime));
    }
}
