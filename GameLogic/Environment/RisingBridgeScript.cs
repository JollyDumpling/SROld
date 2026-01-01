using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;

public class RisingBridgeScript : MonoBehaviour, ISaveable
{
    [System.Serializable]
    public struct SaveData
    {
        public bool Activated;
    }

    public bool Activated;
    public bool Animating;
    public bool Finished;

    public float AnimationDuration;

    public Vector3 TargetPosition;
    public Vector3 DefaultPosition;

    public AudioSource SoundEffect;
    
    void Start()
    {
        if (Activated == false)
        {
            StartCoroutine("SetInitialPosition");
        }
    }

    public IEnumerator SetInitialPosition()
	{	
        WaitForSeconds delay = new WaitForSeconds(.5f);
        yield return delay;
        gameObject.transform.localPosition = DefaultPosition;    
	}

    public IEnumerator Animate()
	{	
        Activated = true;
        Animating = true; 
        float ElapsedTime = 0;
        Debug.Log(TargetPosition);
        Vector3 StartingPosition = gameObject.transform.localPosition;
        SoundEffect.Play();
        while (ElapsedTime < AnimationDuration)
        {
            gameObject.transform.localPosition = Vector3.Lerp(StartingPosition, TargetPosition, (ElapsedTime / AnimationDuration));
            ElapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        gameObject.transform.localPosition = TargetPosition;
        Debug.Log(TargetPosition);
        Finished = true;
        Animating = false;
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
