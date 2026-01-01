using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MFPP;
using Lowscope.Saving;

public class PortalScript : MonoBehaviour, ISaveable
{
	[System.Serializable]
    public struct SaveData
    {
        public bool Activated;
    }

    public Transform TeleportTarget;

    public Player Player;

	public GameManager GameManager;

	public GameObject TeleportArea;
	public GameObject Portal;
	public GameObject PortalTrigger;

	public ParticleSystem[] Particles;
	public ParticleSystem TeleportParticles;

	public Animator PortalAnimations;

	public AudioSource TeleportSound;

	public bool Activated;

	void Start()
	{
		if (Activated == true)
		{
			StartCoroutine("ActivatePortal");
		}
	}
	public IEnumerator ActivatePortal()
	{	
		WaitForSeconds delay = new WaitForSeconds(2f);
		Portal.SetActive(true);
		PortalTrigger.SetActive(true);
		Activated = true;
		foreach (ParticleSystem PS in Particles)
		{
			PS.Play();
		}

		yield return delay;

		StopCoroutine("ActivatePortal");
	}

    public IEnumerator Teleport()
	{	
		WaitForSeconds delay = new WaitForSeconds(.5f);
		TeleportParticles.Play();
		TeleportSound.Play();
		GameManager.DisablePlayerControl();

		Player.gameObject.transform.position = TeleportTarget.transform.position;
		Player.TargetLookAngles = new Vector2(TeleportTarget.gameObject.GetComponent<SpawnGizmo>().SpawnerFacingDirection, 0);
        Player.LookAngles = new Vector2(TeleportTarget.gameObject.GetComponent<SpawnGizmo>().SpawnerFacingDirection, 0);
        transform.localEulerAngles = new Vector3(TeleportTarget.gameObject.GetComponent<SpawnGizmo>().SpawnerFacingDirection, 0, 0);
		TeleportParticles.Play();
		yield return delay;

		GameManager.AllowPlayerControl();
		StopCoroutine("Teleport");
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
