using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;
using UnityEngine.UI;
using MFPP;
using TMPro;
using UnityEngine.SocialPlatforms;
using UnityEditor;

public class GameManager : MonoBehaviour, ISaveable
{   

    public struct SaveData
	{
		public bool IntroCompleted;
        public bool IntroSectionFinished;
        public bool IsNewPlayer;
        public bool IsTestPlayer;
        public bool PlayerCrouched;
        public int PlayerDeaths;
        public float SavedPlayerAnglesY;
		public float SavedPlayerAnglesX;
		public float SavedPlayerPosition;
	}

    [Header("Components")]
	[Space]

    public Player Player;

    public GameObject PlayerObject;
    public GameObject[] Enemies;
    
    public GameObject LowerDungeonParticles;

    public Animator MainUI;
    public Animator DeathUI;

    public float IntroRealmAmbienceMaxVolume;
    public float LowerDungeonAmbienceMaxVolume;
    public float GauntletAmbienceMaxVolume;

    public int PlayerDeaths;

    [Header("UI Components")]
	[Space]

    public GameObject ContinueButton;
    public GameObject IntroScreen;

    public TMP_Text IntroText;
    public TMP_Text DeathText;
    public TMP_Text DeathSubtitleText;

    public string DeathTextString;

    [Header("Dialogue logic")]
	[Space]
    
    public bool IsDialogueHappening;
    public bool DialogueDisplaying;
    public bool DialogueExhausted;
    public bool CanContinue;

    public float TypingDelay1;
    public float TypingDelay2;
    public float delay;

    public int DialogueIndex;
    public int SubtitleIndex;
    public int LastSubtitleIndex;
    public int NewSubtitleIndex;

    [Header("Game logic")]
	[Space]
    
    public bool IntroCompleted;
    public bool IntroSectionFinished;
    public bool CanPause;
    public bool IsMusicSwapping;
    public bool IsNewPlayer;
    public bool IsTestPlayer; 
    public bool GameQuitting;

    public bool PlayerCrouched;

    public int TotalGoldInLevel;  
    public float SavedPlayerAnglesY;
	public float SavedPlayerAnglesX;
	public float SavedPlayerPosition;

    [Header("Dialogue Strings")]
    [Space]

    [TextArea(15, 20)]
    public string[] IntroTextEntries;
    public string[] DeathSubtitleStrings;

    public string DeathSubtitleLine;

    public string DeathSubtitleText1;
    public string DeathSubtitleText5;
    public string DeathSubtitleText10;
    public string DeathSubtitleText15;
    public string DeathSubtitleText20;
    public string DeathSubtitleText25;
    public string DeathSubtitleText50;
    public string DeathSubtitleText75;
    public string DeathSubtitleText100;

    [Header("Audio Components")]
	[Space]

    public AudioSource DialogueSound;
    public AudioSource LowerDungeonAmbience;
    public AudioSource IntroRealmAmbience;
    public AudioSource TheGauntletAmbience;
    public AudioSource DeathSound;

    [Header("Audio Logic")]
	[Space]

    public float MusicFadeOutDuration;
    public float MusicFadeInDuration;

    void Awake()
    {
        SaveMaster.SyncLoad();

        if(PlayerCrouched == true)
        {
            Player.crouchToggle = true;
        }
        DisablePlayerControl();
        
        StartCoroutine("InitializePlayer");
        InitializeGameState();
    }
    void Start()
    {
        if(PlayerCrouched == true)
        {
            Player.crouchToggle = true;
        }
    }
    
    void Update()
    {
        if (Player.GetComponent<PlayerSystems>().HP <= 0 && Player.GetComponent<PlayerSystems>().PlayerDied == false)
        {
            Player.GetComponent<PlayerSystems>().PlayerDied = true;
            StartCoroutine("Die");
        }
    }
    public void InitializeGameState()
    {
        GameObject[] FriendlyTriggers = GameObject.FindGameObjectsWithTag("FriendlyNPCTrigger");
        foreach(GameObject Trig in FriendlyTriggers)
        {
            Trig.GetComponent<Renderer>().enabled = false;
        }
        GameObject[] TutorialTriggers = GameObject.FindGameObjectsWithTag("TutorialTrigger");
        foreach(GameObject Trig in TutorialTriggers)
        {
            Trig.GetComponent<Renderer>().enabled = false;
        }        

        Enemies = GameObject.FindGameObjectsWithTag("Enemy"); 
    }
    
    public void ResetEnemies()
    {
        foreach(GameObject Enemy in Enemies)
        {
            Enemy.GetComponent<EnemyBehaviourScript>().Respawn();
        }   
    }

    public void SaveGame()
    {
        SavedPlayerAnglesY = Player.TargetLookAngles.y;
        SavedPlayerAnglesX = Player.TargetLookAngles.x;

        if(IsNewPlayer == true)
        {
            IsNewPlayer = false;
        }

        MainUI.SetTrigger("SaveUI");
        if(Player.IsCrouching == true)
        {
            PlayerCrouched = true;
        }
        else
        {
            PlayerCrouched = false;
        }

        SaveMaster.WriteActiveSaveToDisk();
    }

    public IEnumerator InitializePlayer()
	{	
        if (IsNewPlayer == true)
        {
            //Set various environment settings etc
            WaitForSeconds delay = new WaitForSeconds(0);  

            RenderSettings.fogStartDistance = 0f;
            RenderSettings.fogEndDistance = 40f;
            RenderSettings.fog = true;

            //Set Camera and Spawn for intro
            Player.gameObject.transform.position = Player.gameObject.GetComponent<PlayerSystems>().SpawnPoint.transform.position;
            Player.TargetLookAngles = new Vector2(Player.gameObject.GetComponent<PlayerSystems>().SpawnPoint.gameObject.GetComponent<SpawnGizmo>().SpawnerFacingDirection, 0);
            Player.LookAngles = new Vector2(Player.gameObject.GetComponent<PlayerSystems>().SpawnPoint.gameObject.GetComponent<SpawnGizmo>().SpawnerFacingDirection, 0);
            transform.localEulerAngles = new Vector3(Player.gameObject.GetComponent<PlayerSystems>().SpawnPoint.gameObject.GetComponent<SpawnGizmo>().SpawnerFacingDirection, 0, 0);

            //Set Stats
            //HP
            Player.gameObject.GetComponent<PlayerSystems>().CurrentPotions = Player.gameObject.GetComponent<PlayerSystems>().MaxPotions;
            //Gold
            Player.gameObject.GetComponent<PlayerSystems>().PlayerGold = Player.gameObject.GetComponent<PlayerSystems>().PlayerGold;
            //Movement Speed
            Player.Movement.Speed = Player.gameObject.GetComponent<PlayerSystems>().MaxMoveSpeed - 3;
            //Dash
            //Crossbow Stats
            //SwordStats
            Player.gameObject.GetComponent<PlayerSystems>().SwordDamage = Player.gameObject.GetComponent<PlayerSystems>().MaxSwordDamage;

            //Initialize HP and Potions
            Player.gameObject.GetComponent<PlayerSystems>().InitializeHealth();

            StartCoroutine("AwakenPlayer");
        }

        if (IsNewPlayer == false && IsTestPlayer == false)
        {   
            //Set various environment settings etc
            WaitForSeconds delay = new WaitForSeconds(1.5f);  
            RenderSettings.fog = false;
            
            //Set Camera and position
            Player.TargetLookAngles = new Vector2(SavedPlayerAnglesX, SavedPlayerAnglesY);
            Player.LookAngles = new Vector2(SavedPlayerAnglesX, SavedPlayerAnglesY);
            transform.localEulerAngles = new Vector2(SavedPlayerAnglesX, SavedPlayerAnglesY);
            
            //Set Stats
            //HP
            Player.gameObject.GetComponent<PlayerSystems>().CurrentPotions = Player.gameObject.GetComponent<PlayerSystems>().MaxPotions;
            //Gold
            Player.gameObject.GetComponent<PlayerSystems>().PlayerGold = Player.gameObject.GetComponent<PlayerSystems>().PlayerGold;
            //Movement Speed
            Player.Movement.Speed = Player.gameObject.GetComponent<PlayerSystems>().MaxMoveSpeed;
            //Dash
            //Crossbow Stats
            //SwordStats
            Player.gameObject.GetComponent<PlayerSystems>().SwordDamage = Player.gameObject.GetComponent<PlayerSystems>().MaxSwordDamage;

            //Initialize HP and Potions
            Player.gameObject.GetComponent<PlayerSystems>().InitializeHealth();

            StartCoroutine("AwakenPlayer");
        }

        if (IsTestPlayer == true)
        {

        }

        yield return delay; 
	}

    public void QuitButton()
    {
        GameQuitting = true;
        Player.GetComponent<PlayerSystems>().UIAnims.SetTrigger("OpenQuitMenu");
    }

    public void CloseGameFunction()
	{	
        StartCoroutine("CloseGame");
	}

    public void CloseQuitMenuFunction()
	{	
        StartCoroutine("CloseQuitMenu");
	}

    public IEnumerator CloseQuitMenu()
	{	
        WaitForSeconds delay = new WaitForSeconds(.35f);     

        Player.GetComponent<PlayerSystems>().UIAnims.Play("QuitMenuClose");
        yield return delay;  
        GameQuitting = false;
	}

    public IEnumerator CloseGame()
	{	
        WaitForSeconds delay = new WaitForSeconds(1.5f);    
        Player.GetComponent<PlayerSystems>().UIAnims.Play("FadeQuitMenu");
        SaveGame();
        yield return delay;  
        #if UNITY_EDITOR
        // Check if the game is currently in play mode
        if (EditorApplication.isPlaying)
        {
            // Stop play mode
            EditorApplication.isPlaying = false;
        }
        #endif
        Application.Quit();
	}

    public IEnumerator AwakenPlayer()
	{	
        WaitForSeconds delay = new WaitForSeconds(2f);     
        yield return delay;  

        Player.GetComponent<PlayerSystems>().UIAnims.Play("StartFadeIn");
        if (IsNewPlayer == false)
        {
            Player.GetComponent<PlayerSystems>().UIAnims.Play("PlayerStatsUnPause");
        }

        StartCoroutine("SwapMusic");
        Player.gameObject.GetComponent<PlayerSystems>().CrosshairObject.SetActive(true);
        AllowPlayerControl();
        Player.GetComponent<PlayerSystems>().CanBeDamaged = true;
	}

    public IEnumerator ActivateUI()
	{	
        CanPause = true;
        WaitForSeconds delay = new WaitForSeconds(0);     
        Player.GetComponent<PlayerSystems>().UIAnims.Play("PlayerStatsUnPause");
        yield return delay;  
	}

    public void AllowPlayerControl()
    {
        Player.Movement.AllowMouseMove = true;
		Player.Movement.AllowMovement = true;
        
        if (IsNewPlayer == false)
        {
            CanPause = true;

            Player.Movement.Jump.AllowJump = true;
        }

        Player.GetComponent<PlayerSystems>().AllowInteract = true;
    }

    public void DisablePlayerControl()
    {
        CanPause = false;
        Player.Movement.AllowMouseMove = false;
		Player.Movement.AllowMovement = false;
        Player.Movement.Jump.AllowJump = false;
        Player.GetComponent<PlayerSystems>().AllowInteract = false;
    }

    public IEnumerator Respawn()
	{	
        WaitForSeconds delay = new WaitForSeconds(2f);  

        yield return delay;
        
        Player.gameObject.GetComponent<PlayerSystems>().InteractText.text = "";
		Player.gameObject.GetComponent<PlayerSystems>().Interact.SetActive(false);
		Player.gameObject.GetComponent<PlayerSystems>().NotificationDisplaying = false;

		Player.gameObject.transform.position = Player.gameObject.GetComponent<PlayerSystems>().SpawnPoint.transform.position;
		Player.TargetLookAngles = new Vector2(Player.gameObject.GetComponent<PlayerSystems>().SpawnPoint.gameObject.GetComponent<SpawnGizmo>().SpawnerFacingDirection, 0);
        Player.LookAngles = new Vector2(Player.gameObject.GetComponent<PlayerSystems>().SpawnPoint.gameObject.GetComponent<SpawnGizmo>().SpawnerFacingDirection, 0);
        transform.localEulerAngles = new Vector3(Player.gameObject.GetComponent<PlayerSystems>().SpawnPoint.gameObject.GetComponent<SpawnGizmo>().SpawnerFacingDirection, 0, 0);
        RenderSettings.fog = false;

        Physics.IgnoreLayerCollision(10, 11, false);

        ResetEnemies();

		Player.gameObject.GetComponent<PlayerSystems>().CurrentPotions = Player.gameObject.GetComponent<PlayerSystems>().MaxPotions;

		Player.gameObject.GetComponent<PlayerSystems>().Potion1.GetComponentInParent<Animator>().Play("PotionFlashRefill");
		Player.gameObject.GetComponent<PlayerSystems>().Potion2.GetComponentInParent<Animator>().Play("PotionFlashRefill");		
		Player.gameObject.GetComponent<PlayerSystems>().Potion3.GetComponentInParent<Animator>().Play("PotionFlashRefill");
		Player.gameObject.GetComponent<PlayerSystems>().Potion4.GetComponentInParent<Animator>().Play("PotionFlashRefill");		

        yield return delay;

		Player.gameObject.GetComponent<PlayerSystems>().PlayerDied = false;

        Player.gameObject.GetComponent<PlayerSystems>().UIAnims.Play("PlayerStatsUnPause");

        AllowPlayerControl();
	}

    
    public IEnumerator Die()
	{	
        WaitForSeconds delay = new WaitForSeconds(2f);  
        WaitForSeconds delay2 = new WaitForSeconds(1f);  
        Player.GetComponent<PlayerSystems>().PlayerDied = true;
        DisablePlayerControl();
        PlayerDeaths += 1;
       
        DeathSound.Play();

		DeathUI.SetTrigger("PlayerHasDied");
        Instantiate (Player.GetComponent<PlayerSystems>().SkullyCorpse, Player.GetComponent<PlayerSystems>().DeathCamTransform.position, Player.GetComponent<PlayerSystems>().DeathCam.transform.rotation);

        yield return delay;
        StartCoroutine("Respawn");

        #region DeathSubtitles
        
        DeathText.maxVisibleCharacters = 0;
        DeathText.text = DeathTextString;

        string dialogue = DeathTextString;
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
                DeathText.maxVisibleCharacters = visibleCharacters;
                yield return new WaitForSeconds(TypingDelay1);
            }
        }

        if(PlayerDeaths == 1)
        {   
            DeathSubtitleText.maxVisibleCharacters = 0;
            DeathSubtitleText.text = DeathSubtitleText1;

            string DS1 = DeathSubtitleText1;
            int visibleCharactersDS1 = 0;

            for (int i = 0; i < DS1.Length; i++)
            {
                char letter = DS1[i];

                // Skip HTML tags
                if (letter == '<')
                {
                    while (letter != '>')
                    {
                        i++;
                        letter = DS1[i];
                    }
                }
                else
                {
                    visibleCharactersDS1++;
                    DeathSubtitleText.maxVisibleCharacters = visibleCharactersDS1;
                    yield return new WaitForSeconds(TypingDelay1);
                }
            }
        }
        if(PlayerDeaths == 5)
        {
            DeathSubtitleText.maxVisibleCharacters = 0;
            DeathSubtitleText.text = DeathSubtitleText5;

            string DS5 = DeathSubtitleText5;
            int visibleCharactersDS5 = 0;

            for (int i = 0; i < DS5.Length; i++)
            {
                char letter = DS5[i];

                // Skip HTML tags
                if (letter == '<')
                {
                    while (letter != '>')
                    {
                        i++;
                        letter = DS5[i];
                    }
                }
                else
                {
                    visibleCharactersDS5++;
                    DeathSubtitleText.maxVisibleCharacters = visibleCharactersDS5;
                    yield return new WaitForSeconds(TypingDelay1);
                }
            }
        }
        if(PlayerDeaths == 10)
        {
            DeathSubtitleText.maxVisibleCharacters = 0;
            DeathSubtitleText.text = DeathSubtitleText10;

            string DS10 = DeathSubtitleText10;
            int visibleCharactersDS10 = 0;

            for (int i = 0; i < DS10.Length; i++)
            {
                char letter = DS10[i];

                // Skip HTML tags
                if (letter == '<')
                {
                    while (letter != '>')
                    {
                        i++;
                        letter = DS10[i];
                    }
                }
                else
                {
                    visibleCharactersDS10++;
                    DeathSubtitleText.maxVisibleCharacters = visibleCharactersDS10;
                    yield return new WaitForSeconds(TypingDelay1);
                }
            }
        }
        if(PlayerDeaths == 15)
        {
            DeathSubtitleText.maxVisibleCharacters = 0;
            DeathSubtitleText.text = DeathSubtitleText15;

            string DS15 = DeathSubtitleText15;
            int visibleCharactersDS15 = 0;

            for (int i = 0; i < DS15.Length; i++)
            {
                char letter = DS15[i];

                // Skip HTML tags
                if (letter == '<')
                {
                    while (letter != '>')
                    {
                        i++;
                        letter = DS15[i];
                    }
                }
                else
                {
                    visibleCharactersDS15++;
                    DeathSubtitleText.maxVisibleCharacters = visibleCharactersDS15;
                    yield return new WaitForSeconds(TypingDelay1);
                }
            }
        }
        if(PlayerDeaths == 20)
        {
            DeathSubtitleText.maxVisibleCharacters = 0;
            DeathSubtitleText.text = DeathSubtitleText20;

            string DS20 = DeathSubtitleText20;
            int visibleCharactersDS20 = 0;

            for (int i = 0; i < DS20.Length; i++)
            {
                char letter = DS20[i];

                // Skip HTML tags
                if (letter == '<')
                {
                    while (letter != '>')
                    {
                        i++;
                        letter = DS20[i];
                    }
                }
                else
                {
                    visibleCharactersDS20++;
                    DeathSubtitleText.maxVisibleCharacters = visibleCharactersDS20;
                    yield return new WaitForSeconds(TypingDelay1);
                }
            }
        }
        if(PlayerDeaths == 25)
        {
            DeathSubtitleText.maxVisibleCharacters = 0;
            DeathSubtitleText.text = DeathSubtitleText25;

            string DS25 = DeathSubtitleText25;
            int visibleCharactersDS25 = 0;

            for (int i = 0; i < DS25.Length; i++)
            {
                char letter = DS25[i];

                // Skip HTML tags
                if (letter == '<')
                {
                    while (letter != '>')
                    {
                        i++;
                        letter = DS25[i];
                    }
                }
                else
                {
                    visibleCharactersDS25++;
                    DeathSubtitleText.maxVisibleCharacters = visibleCharactersDS25;
                    yield return new WaitForSeconds(TypingDelay1);
                }
            }
        }
        if(PlayerDeaths == 50)
        {
            DeathSubtitleText.maxVisibleCharacters = 0;
            DeathSubtitleText.text = DeathSubtitleText50;

            string DS50 = DeathSubtitleText50;
            int visibleCharactersDS50 = 0;

            for (int i = 0; i < DS50.Length; i++)
            {
                char letter = DS50[i];

                // Skip HTML tags
                if (letter == '<')
                {
                    while (letter != '>')
                    {
                        i++;
                        letter = DS50[i];
                    }
                }
                else
                {
                    visibleCharactersDS50++;
                    DeathSubtitleText.maxVisibleCharacters = visibleCharactersDS50;
                    yield return new WaitForSeconds(TypingDelay1);
                }
            }
        }
        if(PlayerDeaths == 75)
        {
            DeathSubtitleText.maxVisibleCharacters = 0;
            DeathSubtitleText.text = DeathSubtitleText75;

            string DS75 = DeathSubtitleText75;
            int visibleCharactersDS75 = 0;

            for (int i = 0; i < DS75.Length; i++)
            {
                char letter = DS75[i];

                // Skip HTML tags
                if (letter == '<')
                {
                    while (letter != '>')
                    {
                        i++;
                        letter = DS75[i];
                    }
                }
                else
                {
                    visibleCharactersDS75++;
                    DeathSubtitleText.maxVisibleCharacters = visibleCharactersDS75;
                    yield return new WaitForSeconds(TypingDelay1);
                }
            }
        }
        if(PlayerDeaths == 100)
        {
            DeathSubtitleText.maxVisibleCharacters = 0;
            DeathSubtitleText.text = DeathSubtitleText100;

            string DS100 = DeathSubtitleText100;
            int visibleCharactersDS100 = 0;

            for (int i = 0; i < DS100.Length; i++)
            {
                char letter = DS100[i];

                // Skip HTML tags
                if (letter == '<')
                {
                    while (letter != '>')
                    {
                        i++;
                        letter = DS100[i];
                    }
                }
                else
                {
                    visibleCharactersDS100++;
                    DeathSubtitleText.maxVisibleCharacters = visibleCharactersDS100;
                    yield return new WaitForSeconds(TypingDelay1);
                }
            }
        }
       
        if(PlayerDeaths != 1 && PlayerDeaths != 5 && PlayerDeaths != 5 && PlayerDeaths != 10 && PlayerDeaths != 15 && PlayerDeaths != 20 && PlayerDeaths != 25 && PlayerDeaths != 50 && PlayerDeaths != 75 && PlayerDeaths != 100)
        {
            DeathSubtitleText.maxVisibleCharacters = 0;
            
            int randomIndex = Random.Range(0, DeathSubtitleStrings.Length);
            NewSubtitleIndex = randomIndex;

            while (randomIndex == SubtitleIndex)
            {
                randomIndex = Random.Range(0, DeathSubtitleStrings.Length);
            }

            DeathSubtitleLine = DeathSubtitleStrings[randomIndex];
            DeathSubtitleText.text = DeathSubtitleStrings[randomIndex];

            string dialogueDSLN = DeathSubtitleLine;
            int visibleCharactersDSLN = 0;

            int i;  // Declare 'i' here

            for (i = 0; i < dialogueDSLN.Length; i++)
            {
                char letter = dialogueDSLN[i];

                // Skip HTML tags
                if (letter == '<')
                {
                    while (letter != '>')
                    {
                        i++;
                        letter = dialogueDSLN[i];
                    }
                }
                else
                {
                    visibleCharactersDSLN++;
                    DeathSubtitleText.maxVisibleCharacters = visibleCharactersDSLN;
                    yield return new WaitForSeconds(TypingDelay1);
                }
            }
        }
        #endregion
		
        yield return delay;
        DeathUI.SetTrigger("FadeOutDeathScreen");
        yield return delay2;
        DeathSubtitleText.text = "";
        DeathText.text = "";        
	}

    public IEnumerator SwapMusic()
	{	
        WaitForSeconds delay = new WaitForSeconds(1.25f);
        yield return delay;   
        IsMusicSwapping = true;
        if (Player.gameObject.GetComponent<PlayerSystems>().CurrentAreaName == "Lower Dungeon")
        {
            LowerDungeonParticles.SetActive(true);
            if (TheGauntletAmbience.volume > 0)
            {
                StartCoroutine(MusicManager.StartFadeOut(TheGauntletAmbience, MusicFadeOutDuration, 0));
            }
            if (IntroRealmAmbience.volume > 0)
            {
                StartCoroutine(MusicManager.StartFadeOut(IntroRealmAmbience, MusicFadeOutDuration, 0));
            }
            StartCoroutine(MusicManager.StartFadeIn(LowerDungeonAmbience, MusicFadeInDuration, LowerDungeonAmbienceMaxVolume));
        } 

        if (Player.gameObject.GetComponent<PlayerSystems>().CurrentLocationName == "Saferoom" && Player.gameObject.GetComponent<PlayerSystems>().CurrentLocationName == "Saferoom")
        {
            LowerDungeonParticles.SetActive(true);
            if (TheGauntletAmbience.volume > 0)
            {
                StartCoroutine(MusicManager.StartFadeOut(TheGauntletAmbience, MusicFadeOutDuration, 0));
            }
            if (IntroRealmAmbience.volume > 0)
            {
                StartCoroutine(MusicManager.StartFadeOut(IntroRealmAmbience, MusicFadeOutDuration, 0));
            }
            if (LowerDungeonAmbience.volume != LowerDungeonAmbienceMaxVolume)
            {
                StartCoroutine(MusicManager.StartFadeIn(LowerDungeonAmbience, MusicFadeInDuration, LowerDungeonAmbienceMaxVolume));
            }
        } 

        if (Player.gameObject.GetComponent<PlayerSystems>().CurrentAreaName == "Unknown Realm")
        {
            LowerDungeonParticles.SetActive(false);
            if (LowerDungeonAmbience.volume > 0)
            {
                StartCoroutine(MusicManager.StartFadeOut(LowerDungeonAmbience, MusicFadeOutDuration, 0));
            }
            if (TheGauntletAmbience.volume > 0)
            {
                StartCoroutine(MusicManager.StartFadeOut(TheGauntletAmbience, MusicFadeOutDuration, 0));
            }
            if (IntroRealmAmbience.volume != IntroRealmAmbienceMaxVolume)
            {
                StartCoroutine(MusicManager.StartFadeIn(IntroRealmAmbience, MusicFadeInDuration, IntroRealmAmbienceMaxVolume));
            }
        } 

        if (Player.gameObject.GetComponent<PlayerSystems>().CurrentAreaName == "The Gauntlet")
        {
            LowerDungeonParticles.SetActive(true);
            if (LowerDungeonAmbience.volume > 0)
            {
                StartCoroutine(MusicManager.StartFadeOut(LowerDungeonAmbience, MusicFadeOutDuration, 0));
            }
            if (IntroRealmAmbience.volume > 0)
            {
                StartCoroutine(MusicManager.StartFadeOut(IntroRealmAmbience, MusicFadeOutDuration, 0));
            }
            if (TheGauntletAmbience.volume != GauntletAmbienceMaxVolume)
            {
                StartCoroutine(MusicManager.StartFadeIn(TheGauntletAmbience, MusicFadeInDuration, GauntletAmbienceMaxVolume));
            }
        } 

        IsMusicSwapping = false;
	}

    public IEnumerator EndIntroSequence()
	{	
        WaitForSeconds delay = new WaitForSeconds(.25f);

        IntroSectionFinished = true;

        StartCoroutine(MusicManager.StartFadeIn(IntroRealmAmbience, MusicFadeOutDuration, 0f));
        StartCoroutine(MusicManager.StartFadeIn(LowerDungeonAmbience, MusicFadeInDuration, LowerDungeonAmbienceMaxVolume));

        Player.gameObject.GetComponent<PlayerSystems>().CurrentAreaName = "";
        Player.gameObject.GetComponent<PlayerSystems>().CurrentLocationName = "";
        
        LowerDungeonParticles.SetActive(true);

        Player.Movement.Speed = Player.gameObject.GetComponent<PlayerSystems>().MaxMoveSpeed;
        Player.Movement.Jump.AllowJump = true;

        RenderSettings.fog = false;

        yield return delay;
        yield return delay;
        yield return delay;
        yield return delay;
        yield return delay;
        yield return delay;

        ////CHANGE THIS EVENTUALLY
        ///
        //////////////////
        //////////////
        //////
        ////////
        ///
        Player.Movement.Crouch.AllowCrouch = true;

        yield return delay;
        yield return delay;
        yield return delay;
        yield return delay;
        yield return delay;

	}

	public void OnLoad(string data)
    {
       SaveData saveData = JsonUtility.FromJson<SaveData>(data);
       IntroCompleted = saveData.IntroCompleted;
       IntroSectionFinished = saveData.IntroSectionFinished;
       IsNewPlayer = saveData.IsNewPlayer;
       PlayerCrouched = saveData.PlayerCrouched;
       PlayerDeaths = saveData.PlayerDeaths;
       	SavedPlayerAnglesY = saveData.SavedPlayerAnglesY;
	   SavedPlayerAnglesX = saveData.SavedPlayerAnglesX;
	   SavedPlayerPosition = saveData.SavedPlayerPosition;
    }

    public string OnSave()
    {
        return JsonUtility.ToJson(new SaveData() 
        { 
            IntroCompleted = this.IntroCompleted,
            IntroSectionFinished = this.IntroSectionFinished,
            IsNewPlayer = this.IsNewPlayer,
            PlayerCrouched = this.PlayerCrouched,
            PlayerDeaths = this.PlayerDeaths,
            SavedPlayerAnglesY = this.SavedPlayerAnglesY,
			SavedPlayerAnglesX = this.SavedPlayerAnglesX,
			SavedPlayerPosition = this.SavedPlayerPosition,
        });
    }

    public bool OnSaveCondition()
    {
        return true;
    }
}