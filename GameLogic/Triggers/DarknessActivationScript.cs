using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DarknessActivationScript : MonoBehaviour
{
    public GameObject Target;
    void Start()
    {
        Target.gameObject.SetActive(true);
    }
}
