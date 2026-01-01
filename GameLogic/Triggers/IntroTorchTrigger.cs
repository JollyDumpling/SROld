using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntroTorchTrigger : MonoBehaviour
{   
    public GameObject[] TorchSet1;
    public GameObject[] TorchSet2;
    public GameObject[] TorchSet3;
    public GameObject[] TorchSet4;
    public GameObject[] TorchSet5;

    public bool WillExtinguish;
    public bool WillAlight;
    public bool Triggered;

    public IEnumerator Alight()
	{	
		WaitForSeconds delay = new WaitForSeconds(.5f);
		yield return delay;
        foreach (GameObject GO1 in TorchSet1)
		{
			GO1.gameObject.GetComponent<TorchScript>().Alight();
		}
        yield return delay;
        foreach (GameObject GO2 in TorchSet2)
		{
			GO2.gameObject.GetComponent<TorchScript>().Alight();
		}
        yield return delay;
        foreach (GameObject GO3 in TorchSet3)
		{
			GO3.gameObject.GetComponent<TorchScript>().Alight();
		}
        yield return delay;
        foreach (GameObject GO4 in TorchSet4)
		{
			GO4.gameObject.GetComponent<TorchScript>().Alight();
		}
        yield return delay;
        foreach (GameObject GO5 in TorchSet5)
		{
			GO5.gameObject.GetComponent<TorchScript>().Alight();
		}
        yield return delay;
	}

    public IEnumerator Extinguish()
	{	
		WaitForSeconds delay = new WaitForSeconds(.85f);
		yield return delay;
        foreach (GameObject GO5 in TorchSet5)
		{
			GO5.gameObject.GetComponent<TorchScript>().Extinguish();
		}
        yield return delay;
        foreach (GameObject GO4 in TorchSet4)
		{
			GO4.gameObject.GetComponent<TorchScript>().Extinguish();
		}
        yield return delay;
        foreach (GameObject GO3 in TorchSet3)
		{
			GO3.gameObject.GetComponent<TorchScript>().Extinguish();
		}
        yield return delay;
        foreach (GameObject GO2 in TorchSet2)
		{
			GO2.gameObject.GetComponent<TorchScript>().Extinguish();
		}
        yield return delay;
        foreach (GameObject GO1 in TorchSet1)
		{
			GO1.gameObject.GetComponent<TorchScript>().Extinguish();
		}
        yield return delay;
	}
}
