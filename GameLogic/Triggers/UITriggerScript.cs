using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UITriggerScript : MonoBehaviour
{

    public bool UIONTrigger;

    public void Trigger()
    {
        gameObject.SetActive(false);
    }

}
