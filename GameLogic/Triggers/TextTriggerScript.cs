using Lowscope.Saving;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;

public class TextTriggerScript : MonoBehaviour, ISaveable{

    [System.Serializable]
    public struct SaveData
    {
        public bool Activated;
    }

    public string CharacterName;

    public GameObject Player;
    public GameObject GameManager;

    [Header("Dialogue Strings")]
    [TextArea(15, 20)]
    public string Dialogue;

    public bool DialogueDisplaying;
    public bool DialogueExhausted;
    public bool Activated;

    static bool IsDialogueHappening;

    public float TypingDelay;

    public TMP_Text DialogueText;
    public TMP_Text CharacterNameText;

    public Animator DialogueAnimations;

    public AudioSource DialogueSound;

    public void BeginDialogue()
    {
        if(IsDialogueHappening == false)
        {
            StartCoroutine("DialogueDisplay");
        }
    }

    void Start()
    {
        GameManager = GameObject.FindGameObjectWithTag("GameManager");

        if (Activated == true)
        {
            gameObject.SetActive(false);
        }
    }
    private void Update() 
    {
        if (IsDialogueHappening == true)
        {
            GameManager.GetComponent<GameManager>().CanPause = false;
        }
    }

    public IEnumerator DialogueDisplay()
	{	
        // Debug.Log("Test");
        Activated = true;
        WaitForSeconds delay = new WaitForSeconds(.25f);
        DialogueText.text = Dialogue;
        DialogueText.maxVisibleCharacters = 0;
        IsDialogueHappening = true;
        DialogueDisplaying = true;
        DialogueAnimations.Play("UIBackgroundFadeIn");
        yield return delay;
        CharacterNameText.text = CharacterName;         
        DialogueSound.Play();                         
        foreach (char letter in Dialogue.ToCharArray())
        {
            DialogueText.maxVisibleCharacters++;
            yield return new WaitForSeconds(TypingDelay); 
        }
        DialogueSound.Stop();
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
        StopCoroutine("DialogueDisplay");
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
