using Lowscope.Saving;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;
using MFPP;

public class DialogueManager : MonoBehaviour, ISaveable{

    [System.Serializable]
    public struct SaveData
    {
        public int DialogueIndex;

        public bool NameKnown;
        public bool SpecialNameKnown;
        public bool NeedsToGiveName;
        public bool DialogueExhausted;
        public bool Activated;
        public bool HasMetPlayer;
    }

    [System.Serializable]
    public class DialogueTriggers
    {
        public int DialogueTriggerIndexNumber;
        public bool GivesKey;
        public bool GivesSword;
        public bool GivesName;
        public bool TriggersObject;
        public bool TriggersDoor;
        public bool Emote;
        public bool TriggersKey;
        public bool TriggersInteractable;
        public bool CanChangeName;
        public bool TriggersTrigger;
        public bool ActivatesObject;
        public bool WillEmote;
    }
    [Header("Main NPC Details")]
    [Space]

    public string CharacterName;
    public string SpecialName;

    [Header("NPC Components")]
    [Space]

    public PlayerSystems PlayerSystems;
    
    public GameObject Player;
    public GameObject SpeechBox1;
    public GameObject SpeechBox2;
    public GameObject GameManager;

    public GameObject[] ObjectsToActivate;
    public GameObject[] Triggers;

    [Header("Main dialogue strings")]
    [Space]

    [TextArea(15, 20)]
    public string[] Dialogue;

    [Header("Exhausted dialogue strings")]
    [Space]

    [TextArea(15, 20)]
    public string[] ExhaustedDialogueOptions;

    public string ExhaustedLine;

    [Header("Interrupted dialogue strings")]
    [Space]

    [TextArea(15, 20)]
    public string InterruptedDialogue;
   
    [Header("NPC Base Setup")]
    [Space]

    public bool NameKnown;
    public bool SpecialNameKnown;
    public bool NeedsToGiveName;
    public bool CanChangeName;    
    [Space]
    public bool Activated;

    [Header("NPC Logic")]
    [Space]
    
    public bool ActivatesTrigger;
    public bool ActivatesObject;
    public bool WillEmote;
    public bool TriggersDoubleDoor;
    public bool TriggersKey;
    public bool TriggersDoor;
    public bool TriggersInteractable;
    public bool HasMetPlayer;
    [Space]
    public bool DialogueExhausted;
    [Space]

    [Header("Dialogue Logic")]
    [Space]

    static bool IsDialogueHappening;

    public bool IsInterrupted;
    public bool DialogueDisplaying;
    public bool CanContinue;
    [Space]
    public int DialogueIndex;
    [Space]
    public int LastExhaustedDialogueIndex;
    public int NewExhaustedDialogueIndex;

    public float TypingDelay1;
    public float TypingDelay2;

    [Space]
    public DialogueTriggers[] IndexTriggers;

    [Header("Emotes")]
    [Space]
    public bool Cheer;
    public bool Wave;
    public bool Think;
  
    [Header("UI Components")]
    [Space]
    
    public TMP_Text DialogueText;
    public TMP_Text CharacterNameText;

    public GameObject DialogueWindow;
    public GameObject ContinueButton;

    [Header("TriggerObjects")]
    [Space]
    
    public GameObject Door;

    public GameObject Door1;
    public GameObject Door2;

    public GameObject ObjectToTrigger;

    [Header("Audio")]
    [Space]

    public AudioSource DialogueSound;

    [Header("Animator")]
    [Space]

    public Animator DialogueAnimations;
    
    public void BeginDialogue()
    {
        if(IsDialogueHappening == false)
        {
            StartCoroutine("DialogueDisplay");
        }
    }

    public void GiveKey()
    {
        if(TriggersDoubleDoor == false)
        {
            
            gameObject.GetComponent<Animator>().SetTrigger("SkeletonGiveItem");
            Door.GetComponent<DoorScript>().PickUpKey();
            Player.GetComponent<PlayerSystems>().KeyPickupSound.Play();
            Player.GetComponent<PlayerSystems>().CurrentMessage = CharacterName + " hands you the " + " " + Door.GetComponent<DoorScript>().Key.GetComponent<KeyScript>().KeyName;
            Player.GetComponent<PlayerSystems>().StartCoroutine("InteractNotification");
        }
        else
        {
            gameObject.GetComponent<Animator>().SetTrigger("SkeletonGiveItem");
            Door1.GetComponent<DoorScript>().PickUpKey();
            Door2.GetComponent<DoorScript>().PickUpKey();
            Player.GetComponent<PlayerSystems>().KeyPickupSound.Play();
            Player.GetComponent<PlayerSystems>().CurrentMessage = CharacterName + " hands you the " + " " + Door1.GetComponent<DoorScript>().Key.GetComponent<KeyScript>().KeyName;
            Player.GetComponent<PlayerSystems>().StartCoroutine("InteractNotification");
        }
    }

    public void GiveSword()
    {
        gameObject.GetComponent<Animator>().SetTrigger("SkeletonGiveItem");
        Player.GetComponent<PlayerSystems>().EquipSword();
    }

    public void Emote()
    {
        if (Cheer == true)
        {
            gameObject.GetComponent<Animator>().SetTrigger("SkeletonCheer1");
        }
    }

    public void GiveName()
    {
        if (NeedsToGiveName == true && NameKnown == false)
        {
            NeedsToGiveName = false;
            NameKnown = true;
        }
        if (CanChangeName == true && SpecialNameKnown == false)
        {
            SpecialNameKnown = true;
            CharacterName = SpecialName;
        }
    }

    public void TriggerObject()
    {
        if (TriggersKey == true)
        {
            ObjectToTrigger.GetComponent<KeyScript>().Activated = true;
            ObjectToTrigger.SetActive(true);
        }

        if (TriggersDoor == true)
        {
            Door.GetComponent<DoorScript>().PermaLocked = false;
            Door.GetComponent<DoorScript>().PickUpKey();
            Door.GetComponent<DoorScript>().Unlock();
        }

        if (TriggersInteractable == true)
        {
            gameObject.GetComponent<Animator>().SetTrigger("SkeletonGiveItem");
            Player.GetComponent<PlayerSystems>().CurrentMessage = CharacterName + " hands you a <color=#dde768>Key.</color>";
            Player.GetComponent<PlayerSystems>().StartCoroutine("InteractNotification");
            ObjectToTrigger.GetComponent<InteractableScript>().PlayerHasKey = true;
        }

        if(ActivatesTrigger == true)
        {
            foreach(GameObject GO in Triggers)
            {
                GO.transform.gameObject.GetComponent<NPCSwapScript>().Activated = true;
                GO.transform.gameObject.SetActive(true);
            }
        }
        if(ActivatesObject == true)
        {
            foreach(GameObject GO in ObjectsToActivate)
            {
                gameObject.GetComponent<Animator>().SetTrigger("SkeletonGiveItem");
                GO.gameObject.GetComponent<InteractableScript>().Interact();
            }
        }
        
    }
    void Start()
    {
        GameManager = GameObject.FindGameObjectWithTag("GameManager");
        Player = GameObject.FindGameObjectWithTag("Player");
        if (SpecialNameKnown == true)
        {
            CharacterName = SpecialName;
        }

        if (Activated == false)
        {
            StartCoroutine("TurnOffNPCOnStartAfterDelay");
        }
    }
    private void Update() 
    {
        if (IsDialogueHappening == true)
        {
            GameManager.GetComponent<GameManager>().CanPause = false;
        }
        if (DialogueExhausted == true)
        {
            SpeechBox1.SetActive(false);
        }
        
        if (Vector3.Distance(Player.transform.position, gameObject.transform.position) > Player.GetComponent<PlayerSystems>().InteractRayLength + .5f && DialogueDisplaying == true && IsInterrupted == false)
        {
            StartCoroutine("InterruptDialogue");
        }    
    }

    public IEnumerator TurnOffNPCOnStartAfterDelay()
	{	
        WaitForSeconds delay = new WaitForSeconds(1f);
        yield return delay;
        gameObject.SetActive(false);
	}

    public void ProgressDialogueIndex()
    {
        DialogueIndex = DialogueIndex + 1;
        if (DialogueIndex == Dialogue.Length)
            {
                DialogueExhausted = true;
            }
    }

    public IEnumerator InterruptDialogue()
	{	
        WaitForSeconds delay = new WaitForSeconds(.25f);
        StopCoroutine("DialogueDisplay");
        gameObject.GetComponent<Animator>().SetTrigger("Wave");
        DialogueDisplaying = true;
        ContinueButton.SetActive(false);
        DialogueText.maxVisibleCharacters = 0;
        DialogueText.text = InterruptedDialogue;
        IsInterrupted = true;
        DialogueSound.Play();

            string dialogue = InterruptedDialogue;
            int visibleCharacters = 0;

            for (int i = 0; i < dialogue.Length; i++)
            {
                char letter = dialogue[i];

                // Skip HTML tags
                if (letter == '<')
                {
                    while (letter != '>')
                    {
                        i++;
                        letter = dialogue[i];
                    }
                }
                else
                {
                    visibleCharacters++;
                    DialogueText.maxVisibleCharacters = visibleCharacters;
                    yield return new WaitForSeconds(TypingDelay1);
                }
            }

            DialogueSound.Stop();
        yield return delay;        
        CharacterNameText.text = ""; 
        DialogueText.text = "";
        DialogueDisplaying = false;
        DialogueAnimations.Play("UIBackgroundFadeOut");
        IsInterrupted = false;
        CanContinue = true;
        IsDialogueHappening = false;
        if(PlayerSystems.GameManager.IsNewPlayer == false)
        {
            PlayerSystems.StartCoroutine("PauseDelay");
        }
        StopCoroutine("InterruptDialogue");
	}

    public IEnumerator DialogueDisplay()
	{	
        if (DialogueExhausted == false)
        {   
            WaitForSeconds delay = new WaitForSeconds(.25f);
            ContinueButton.SetActive(false);
            DialogueText.text = Dialogue[DialogueIndex];
            DialogueText.maxVisibleCharacters = 0;
            IsDialogueHappening = true;
            CanContinue = false;
            DialogueDisplaying = true;
            DialogueAnimations.Play("UIBackgroundFadeIn");
            yield return delay;
            for (int i = 0; i < IndexTriggers.Length; i++)
            {
                if (IndexTriggers[i].DialogueTriggerIndexNumber == DialogueIndex)
                {
                    if (IndexTriggers[i].GivesKey == true)
                    {
                        IndexTriggers[i].GivesKey = false;
                        GiveKey();
                    }
                    if (IndexTriggers[i].GivesName == true)
                    {
                        IndexTriggers[i].GivesName = false;
                        GiveName();
                    }
                    if (IndexTriggers[i].GivesSword == true)
                    {
                        IndexTriggers[i].GivesSword = false;
                        GiveSword();
                    }
                    if (IndexTriggers[i].TriggersObject == true)
                    {
                        IndexTriggers[i].TriggersObject = false;
                        TriggerObject();
                    }
                    if (IndexTriggers[i].TriggersTrigger == true)
                    {
                        IndexTriggers[i].TriggersTrigger = false;
                        TriggerObject();
                    }
                    if (IndexTriggers[i].ActivatesObject == true)
                    {
                        TriggerObject();
                        IndexTriggers[i].ActivatesObject = false;
                    }
                    if (IndexTriggers[i].WillEmote == true)
                    {
                        Emote();
                    }
                }
            }
            if (NameKnown == true)
            {
                CharacterNameText.text = CharacterName;  
            }   
            else
            {
                CharacterNameText.text = "???";  
            }         
            DialogueSound.Play();

            string dialogue = Dialogue[DialogueIndex];
            int visibleCharacters = 0;

            for (int i = 0; i < dialogue.Length; i++)
            {
                char letter = dialogue[i];

                // Skip HTML tags
                if (letter == '<')
                {
                    while (letter != '>')
                    {
                        i++;
                        letter = dialogue[i];
                    }
                }
                else
                {
                    visibleCharacters++;
                    DialogueText.maxVisibleCharacters = visibleCharacters;
                    yield return new WaitForSeconds(TypingDelay1);
                }
            }

            DialogueSound.Stop();

            if(DialogueIndex < Dialogue.Length)
            {
                yield return delay;
                CanContinue = true;
                IsDialogueHappening = false;
                ProgressDialogueIndex();
                StopCoroutine("DialogueDisplay");
            }
            if(DialogueIndex >= Dialogue.Length)
            {
                StartCoroutine("FinishMainDialogue");
            }
        }
        else
        {   
            StopCoroutine("FinishMainDialogue");
            IsDialogueHappening = true;
            WaitForSeconds delay = new WaitForSeconds(.25f);
            ContinueButton.SetActive(false);
            DialogueText.maxVisibleCharacters = 0;
            DialogueDisplaying = true;
            DialogueAnimations.Play("UIBackgroundFadeIn");
            yield return delay;

            if (NameKnown == true)
            {
                CharacterNameText.text = CharacterName;  
            }
            else
            {
                CharacterNameText.text = "???";  
            }

            int randomIndex = Random.Range(0, ExhaustedDialogueOptions.Length);
            NewExhaustedDialogueIndex = randomIndex;

            while (randomIndex == LastExhaustedDialogueIndex)
            {
                randomIndex = Random.Range(0, ExhaustedDialogueOptions.Length);
            }

            ExhaustedLine = ExhaustedDialogueOptions[randomIndex];
            DialogueText.text = ExhaustedDialogueOptions[randomIndex];
            DialogueSound.Play();

            string dialogue = ExhaustedLine;
            int visibleCharacters = 0;

            int i;  // Declare 'i' here

            for (i = 0; i < dialogue.Length; i++)
            {
                char letter = dialogue[i];

                // Skip HTML tags
                if (letter == '<')
                {
                    while (letter != '>')
                    {
                        i++;
                        letter = dialogue[i];
                    }
                }
                else
                {
                    visibleCharacters++;
                    DialogueText.maxVisibleCharacters = visibleCharacters;
                    yield return new WaitForSeconds(TypingDelay1);
                }
            }

            DialogueSound.Stop();

            // Now 'i' is accessible here

            yield return delay;
            yield return delay;
            yield return delay;
            yield return delay;
            yield return delay;
            yield return delay;
            yield return delay;
            yield return delay;

            DialogueText.text = "";
            CharacterNameText.text = "";
            DialogueAnimations.Play("UIBackgroundFadeOut");
            DialogueDisplaying = false;
            IsDialogueHappening = false;
            LastExhaustedDialogueIndex = i;  // Use 'i' here
            if(PlayerSystems.GameManager.IsNewPlayer == false)
            {
                PlayerSystems.StartCoroutine("PauseDelay");
            }
            StopCoroutine("DialogueDisplay");
        }
	}

    public IEnumerator FinishMainDialogue()
	{	
        WaitForSeconds delay = new WaitForSeconds(2.75f);
        yield return delay;
        if(IsDialogueHappening == false)
        {
            DialogueText.text = "";
            CharacterNameText.text = "";
            DialogueAnimations.Play("UIBackgroundFadeOut");
            DialogueDisplaying = false;
            IsDialogueHappening = false;
            StopCoroutine("DialogueDisplay");
        }        
	}

    public void OnLoad(string data)
    {
       SaveData saveData = JsonUtility.FromJson<SaveData>(data);
       DialogueIndex = saveData.DialogueIndex;
       NameKnown = saveData.NameKnown;
       SpecialNameKnown = saveData.SpecialNameKnown;
       NeedsToGiveName = saveData.NeedsToGiveName;
       DialogueExhausted = saveData.DialogueExhausted;
       Activated = saveData.Activated;
       HasMetPlayer = saveData.HasMetPlayer;
    }

    public string OnSave()
    {
        return JsonUtility.ToJson(new SaveData() 
        { 
            DialogueIndex = this.DialogueIndex,
            NameKnown = this.NameKnown,
            SpecialNameKnown = this.SpecialNameKnown,
            NeedsToGiveName = this.NeedsToGiveName,
            DialogueExhausted = this.DialogueExhausted,
            Activated = this.Activated,
            HasMetPlayer = this.HasMetPlayer,
        });
    }

    public bool OnSaveCondition()
    {
        return true;
    }
}
