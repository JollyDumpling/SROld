using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;


public class InteractableScript: MonoBehaviour, ISaveable
{
    [System.Serializable]
    public struct SaveData
    {
        public bool Activated;
        public bool Locked;
        public bool PlayerHasKey;
        public bool LeverDefault;
        public bool LeverPulled;
        public bool CanInteract;
    }

    public AudioSource UnlockSound;
    public AudioSource StoneScrape;
    public AudioSource TorchLeverTurn;
    public AudioSource LeverPull;
    public AudioSource LeverRelease;
    public AudioSource WheelTurnSound;

    public Animator TorchLeverAnims;
    public Animator LockBrickAnims;
    public Animator LeverAnims;
    public Animator[] KeyAnims;
    public Animator LockSkullAnims;
    public Animator WheelAnims;
    public Animator RamAnims;

    public bool Activated;
    public bool Torch;
    public bool Brick;
    public bool Locked;
    public bool Wheel;
    public bool Ram;
    public bool CanInteract;
    public bool LockedGate;
    public bool Lever;
    public bool TriggersBridge;
    public bool TriggersGateWay;
    public bool PlayerHasKey;
    public bool keepAnimatorStateOnDisable;
    public bool LeverOneTimeUse;
    public bool LeverDefault;
    public bool LeverPulled;
    public bool LeverOnCooldown;
    public bool SwapsNPCs;
    public bool TriggersObject;
    public bool TriggerNext;


    public GameObject ObjectToTrigger;
    public GameObject[] BridgesToTrigger;
    public GameObject[] GatesToTrigger;
    public GameObject[] ObjectsToTurnOff;
    public GameObject[] ObjectsToTurnOn;
    public GameObject[] Ropes;
    public GameObject NPC1;
    public GameObject NPC2;
    public GameObject DumpArea;
    public GameObject NextTrigger;
    public GameObject GateKey;
    public GameObject LeverToUnlock;

    public InteractableGlowScript IGS;

    public ParticleSystem FlameParticle;

    public Light Flame;

    public string KeyName;

    public void Interact()
    {
        if (Torch == true)
        {
            ActivateLever();
        }
        if (Brick == true)
        {
            ActivateLockBrick();
        }
        if (Lever == true && LeverOnCooldown == false)
        {
            PullLever();
        }
        if (Wheel == true && Activated == false)
        {
            PullLever();
            ActivateWheel();
        }
        if (Ram == true && Activated == false)
        {
            Debug.Log("Release");
            ActivateRam();
        }
        if (LockedGate == true && Locked == false && Activated == false && PlayerHasKey == true)
        {
            StartCoroutine("GateUnlock");
        }
    }
    void Start()
    {
        if (LockedGate == true)
        {
            KeyName = GateKey.GetComponent<KeyScript>().KeyName;
            UnlockSound.mute = true;
        }

        if (Brick == true)
        {
            UnlockSound.mute = true;
            StoneScrape.mute = true;
        }

        if (Torch == true)
        {
            TorchLeverTurn.mute = true;
        }
        
        if (Lever == true)
        {
            LeverPull.mute = true;
            LeverRelease.mute = true;
        }
        
        StartCoroutine("Timer");

        if (Activated == true)
        {
            if (Torch == true)
            {
                FlameParticle.Play();
                Flame.enabled = true;
                TorchLeverAnims.Play("TorchLeverTurn");
            }
            if (Brick == true)
            {
                LockBrickAnims.Play("ActivateLockBrick");
            }

            if (Lever == true)
            {
                if (LeverOneTimeUse == true)
                {
                    IGS.enabled = false;
                    Activated = true;
                }
                if (LeverOneTimeUse == false)
                {
                    StartCoroutine("LeverCooldown");
                }
                if(LeverDefault == true && LeverOnCooldown == false)
                {
                    LeverAnims.SetTrigger("LeverPull");
                    LeverPulled = false;
                    LeverPulled = true;
                    StartCoroutine("LeverCooldown");
                    LeverPull.Play();
                }
                if(LeverPulled == true && LeverOnCooldown == false)
                {   
                    LeverAnims.SetTrigger("LeverRelease");
                    LeverPulled = false;
                    LeverDefault = true;
                    StartCoroutine("LeverCooldown");
                    LeverRelease.Play();
                }
                
                if (TriggersBridge == true)
                {
                    foreach(GameObject GO in BridgesToTrigger)
                    {
                        GO.GetComponent<RisingBridgeScript>().StartCoroutine("Animate");
                    }
                }
                if (SwapsNPCs == true)
                {
                    StartCoroutine("SwapNPCs");
                }
                if (TriggersObject == true)
                {
                    StartCoroutine("SwapObjects");
                }
            }
        }
    }

    public void Unlock()
    {
        if (Locked == true)
        {
            UnlockSound.Play();
            Locked = false;
            ActivateLockBrick();
        }
    }

    public void ActivateLever()
    {
        if (Locked == false && Activated == false)
        {
            Activated = true;
            ObjectToTrigger.gameObject.GetComponent<SecretDoorScript>().ActivatedTriggers++;
            ObjectToTrigger.gameObject.GetComponent<SecretDoorScript>().Try();
            TorchLeverTurn.Play();
            TorchLeverAnims.Play("TorchLeverTurn");
        }
    }

    public void ActivateWheel()
    {
        {
            Activated = true;
            //activate ropes
            //WheelTurnSound.Play();
            WheelAnims.Play("WheelSpin");
            RamAnims.Play("WoodRam1_Raise");
            foreach(GameObject R in Ropes)
                    {
                        R.GetComponent<DynamicRope>().StartAnimatingTexture(5f);
                    }
            LeverToUnlock.GetComponent<InteractableScript>().Locked = false;
        }
    }
    
    public void ActivateRam()
    {
        {
            Activated = true;
            CanInteract = false;
            //activate ropes
            //WheelTurnSound.Play();
            RamAnims.Play("WoodRam1_Release");
        }
    }
    public void PullLever()
    {
        if (Activated == false)
        {
            if (LeverOneTimeUse == true)
            {
                IGS.enabled = false;
                Activated = true;
            }
            if (LeverOneTimeUse == false)
            {
                StartCoroutine("LeverCooldown");
            }
            if(LeverDefault == true && LeverOnCooldown == false)
            {
                LeverAnims.SetTrigger("LeverPull");
                LeverPulled = false;
                LeverPulled = true;
                StartCoroutine("LeverCooldown");
                LeverPull.Play();
            }
            if(LeverPulled == true && LeverOnCooldown == false)
            {   
                LeverAnims.SetTrigger("LeverRelease");
                LeverPulled = false;
                LeverDefault = true;
                StartCoroutine("LeverCooldown");
                LeverRelease.Play();
            }
            
            if (TriggersBridge == true)
            {
                foreach(GameObject GO in BridgesToTrigger)
                {
                    GO.GetComponent<RisingBridgeScript>().StartCoroutine("Animate");
                }
            }
            if (TriggersGateWay == true)
            {
                foreach(GameObject GO in GatesToTrigger)
                {
                    GO.GetComponent<GatewayScript>().Interact();
                }
            }
            if (SwapsNPCs == true)
            {
                StartCoroutine("SwapNPCs");
            }
            if (TriggersObject == true)
            {
                StartCoroutine("SwapObjects");
            }
            //Sound.Play;
        }
    }
    public void SwapObjects()
    {
        if (TriggerNext == true)
        {
            NextTrigger.SetActive(true);
        }
        foreach(GameObject GO in ObjectsToTurnOff)
        {
            if (TriggersObject == true)
            {
                GO.transform.gameObject.SetActive (false);
                GO.transform.gameObject.GetComponent<ObjectActivationScript>().Activated = false;
            }
        }
        foreach(GameObject GO in ObjectsToTurnOn)
        {
            if (TriggersObject == true)
            {
                GO.transform.gameObject.SetActive (true);
                GO.transform.gameObject.GetComponent<ObjectActivationScript>().Activated = true;
            }
        }
    }

    public void SwapNPCs()
    {
        foreach(GameObject GO in ObjectsToTurnOff)
        {
            if (TriggersObject == true)
            {
                GO.transform.gameObject.SetActive (false);
                GO.transform.gameObject.GetComponent<ObjectActivationScript>().Activated = false;
            }
        }
        foreach(GameObject GO in ObjectsToTurnOn)
        {
            if (TriggersObject == true)
            {
                GO.transform.gameObject.SetActive (true);
                GO.transform.gameObject.GetComponent<ObjectActivationScript>().Activated = true;
            }
        }
        NPC1.gameObject.transform.GetChild(0).GetComponent<DialogueManager>().Activated = false;
        NPC2.gameObject.transform.GetChild(0).GetComponent<DialogueManager>().Activated = true;
        StartCoroutine("DeleteNPC");
        NPC1.transform.position = DumpArea.transform.position;
        NPC2.gameObject.transform.GetChild(0).gameObject.SetActive(true);
    }

    
	public IEnumerator Timer()
	{	
		WaitForSeconds delay = new WaitForSeconds(1f);
		yield return delay;
        if (LockedGate == true)
        {
            UnlockSound.mute = true;
        }

        if (Brick == true)
        {
            UnlockSound.mute = true;
            StoneScrape.mute = true;
        }

        if (Torch == true)
        {
            TorchLeverTurn.mute = true;
        }
        
        if (Lever == true)
        {
            LeverPull.mute = true;
            LeverRelease.mute = true;
        }
	}

    public IEnumerator LeverCooldown()
	{	
        LeverOnCooldown = true;
		WaitForSeconds delay = new WaitForSeconds(3f);
		yield return delay;
        LeverOnCooldown = false;
		
	}

    public void ActivateLockBrick()
    {
        if (Locked == true)
        {
            LockBrickAnims.Play("TryLockBrick");
        }

        if (Locked == false && Activated == false)
        {
            Activated = true;
            ObjectToTrigger.gameObject.GetComponent<SecretDoorScript>().ActivatedTriggers++;
            ObjectToTrigger.gameObject.GetComponent<SecretDoorScript>().Try();
            StoneScrape.Play();
            LockBrickAnims.Play("ActivateLockBrick");
        }
    }

    public IEnumerator TurnOffNPCOnStartAfterDelay()
	{	
        WaitForSeconds delay = new WaitForSeconds(.25f);
        yield return delay;
        gameObject.SetActive(false);
	}

    public IEnumerator GateUnlock()
	{	
        WaitForSeconds delay = new WaitForSeconds(.25f);
        WaitForSeconds delay2 = new WaitForSeconds(2f);
        Activated = true;
        Locked = false;
        CanInteract = false;
        foreach (Animator Animators in KeyAnims)
        {
            Animators.Play("KeyUnlock");
            UnlockSound.Play();
        }
        yield return delay;
        LockSkullAnims.Play("SkullGateUnlock");
        yield return delay2;
        foreach(GameObject GO in GatesToTrigger)
        {
            GO.GetComponent<GatewayScript>().Interact();
        }
	}

    public IEnumerator DeleteNPC()
	{	
        WaitForSeconds delay = new WaitForSeconds(5f);
        yield return delay;
        NPC1.gameObject.transform.GetChild(0).GetComponent<DialogueManager>().Activated = false;
        NPC1.gameObject.transform.GetChild(0).gameObject.SetActive(false);
        gameObject.SetActive(false);
        StopCoroutine("DeleteNPC");
	}

    public void OnLoad(string data)
    {
       SaveData saveData = JsonUtility.FromJson<SaveData>(data);
       Activated = saveData.Activated;
       Locked = saveData.Locked;
       PlayerHasKey = saveData.PlayerHasKey;
       CanInteract = saveData.CanInteract;
    }

    public string OnSave()
    {
        return JsonUtility.ToJson(new SaveData() 
        { 
            Activated = this.Activated,
            Locked = this.Locked,
            PlayerHasKey = this.PlayerHasKey,
            CanInteract = this.CanInteract
        });
    }

    public bool OnSaveCondition()
    {
        return true;
    }
}
