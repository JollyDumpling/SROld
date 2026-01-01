using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MFPP;
using TMPro;
using Lowscope.Saving;
using Vector3 = UnityEngine.Vector3;
using Vector2 = UnityEngine.Vector2;

public class PlayerSystems : MonoBehaviour, ISaveable {

	public struct SaveData
	{
		public float MaxMoveSpeed;
		public float FacingDirection;
		public float PlayerGold;
		
		public int RustySwordHP;
		public float MaxHP;
		public int MaxSwordDamage;
		public int MaxBowDamage;
		

		public bool HasDash;
		public bool HasSword;
		public bool HasCrossbow;
		public bool HasLatchBoltUpgrade;
		public bool HasExplosiveBoltUpgrade;
		public bool HasRustySword;

		public string CurrentLocationName;
		public string CurrentAreaName;
		public string CurrentLocationNameAlternate;

		public GameObject SpawnPoint;
	}

	[Header("Raycasts")]
	[Space]
	public int InteractRayLength;
	public int SwordRayLength;

	public LayerMask PlayerLayerMask;
	public LayerMask TriggerLayerMask;
	
	private RaycastHit Object;

	[Header("Game logic")]
	[Space]
	public GameManager GameManager;

	public int CurrentPotions;
	public float DamageToTake;
	public float MissingHP;

	public float IFrameDuration;
	public float TypingDelay1;

	public bool HasSword;
	public bool HasDash;
	public bool CanTrigger;
	public bool TutorialDisplaying;
	public bool Saving;
	public bool PlayerDied;
	public bool IsMoving;
	public bool IsResting;
	public bool IsMeleeAttacking;
	public bool Crouched;
	public bool CanBeDamaged;
	public bool GetKnockedBack;
	public bool SRMIsPlaying;
	public bool CanReadNote;
	public bool Paused;
	public bool SpeechBoxActive;
	public bool NotificationDisplaying;
	public bool Healing;
	public bool AllowInteract;
	public bool RustySwordBroken;

	public bool AllowMovement;

	private Coroutine healCoroutine;
    private Coroutine damageCoroutine;

	[Header("PlayerComponents")]
	[Space]
		
	public Player Player;

	public GameObject CurrentTutorialSlide;
	public GameObject PlayerCam;
	public GameObject PlayerSword;
	public GameObject PlayerBow;
	public GameObject Sword1;
	public GameObject SkullyCorpse;
	public GameObject DeathCam;

	public GameObject RustySword1;
	public GameObject RustySwordRemnants;


	public Camera MainCam;
	public Camera WeaponCam;
	public Camera NoPPCam;
	public Camera NoPPDeathCam;
	public Camera DeathCamera;

	public Transform DeathCamTransform;

	[Header("Spawning")]
	[Space]

	public float FacingDirection;
	public GameObject SpawnPoint;

	[Header("PlayerStats")]
	[Space]

	public float HP;
	public float MaxHP;

	private float InitialHP;

	public float PlayerGold;
	public float MaxMoveSpeed;

	public float MoveSpeed;

	public int MaxPotions; 
	public int MaxSwordDamage;
	public int MaxBowDamage;
	public int PotionHealAmount;

	public int SwordDamage;
	public int BowDamage;

	public bool HasCrossbow;
	public bool HasLatchBoltUpgrade;
	public bool HasExplosiveBoltUpgrade;
	public bool HasPotions;
	public bool HasRustySword;
	public bool UseRustySwordBreakAnimation;

	public int RustySwordHP;

	[Header("Knockback")]
	[Space]

	public float KnockbackReceived;

	public Vector3 Direction;
	public Vector3 HazardDirection;

	[Header("UI Elements")]
	[Space]

	public float InteractionNotificationDisplayTime;
	public Color CrosshairInteractableColor;
	public Color CrosshairNormalColor;
	public Color CrosshairFriendlyColor;
	public Color CrosshairEnemyColor;

	public Image Crosshair;

	[Header("UI Components")]
	[Space]
	public GameObject NoteScreen;
	public GameObject TutorialScreen;
	public GameObject PlayerStats;
	public GameObject Interact;
	public GameObject ContinueButton;
	public GameObject CrosshairObject;
	public GameObject InfoTextObject;
	public GameObject PlayerGoldTextObject;
	public GameObject UIContainer;

	public float PauseDelayTime;

	private GameObject TempSpeechBox;

	public TMP_Text DeathTextUI;
	public TMP_Text RestTextUI;
	public TMP_Text InteractText;
	public TMP_Text InfoText;
	public TMP_Text LocationNameText;
	public TMP_Text AreaNameText;
	public TMP_Text PlayerGoldText;

	[Header("UI Strings")]
	[Space]
	public string DeathText;
	public string RestText;
	public string KeyPickupText;
	public string ItemPickupText;
	public string RustySwordPickupText;
	public string DoorLockedText;
	public string GateLockedText;
	public string LockBrickText;
	public string DoorBoardedText;
	public string DoorUnlockedText;
	public string GateUnlockedText;
	public string CurrentMessage;
	public string SoulBindText;
	public string CurrentLocationName;
	public string CurrentAreaName;
	public string CurrentLocationNameAlternate;
	public string LeverMissingText;
	public string LeverPlaceText;
	public string LeverPickupText;
	public string MissingObjectText;
	public string MissingObjectPlaceText;
	public string MissingObjectPickupText;

	[Header("HealthBar")]
	public Image Potion1;
	public Image Potion2;
	public Image Potion3;
	public Image Potion4;

	public Sprite FullPotion;
	public Sprite EmptyPotion;

	public GameObject[] HealthbarTrims;
	public Slider HealthbarSlider;
	public Slider HealSlider;
	public Slider DamageSlider;
	public Slider HPBGSlider;
	
	[Header("DebugSettings")]
	[Space]

	public GameObject[] AllDoors; 
	public GameObject[] FriendlyNPCs;
	public Transform AltSpawn;

	public bool DebugOn;
	public bool CanDebug;
	public bool UIOn;

	[Header("GoldAnimationVariables")]
	[Space]

	private float TargetGoldAmount;
	private float InitialGoldAmount;
	private float CurrentGoldAmount;

	public float AnimationTime;
	
	[Header("Special")]
	[Space]
	
	[Header("Animators")]
	[Space]

	public Animator DeathScreenAnims;
	public Animator PlayerAnims;
	public Animator UIAnims;

	[Header("Audio")]
	[Space]

	public AudioSource PotionUse;
	public AudioSource DisplaySound;
	public AudioSource SwordHitFeedbackMetalStone;
	public AudioSource SwordHitFeedbackWood;
	public AudioSource SwordHitFeedbackWoodDoor;
	public AudioSource SwordSwing;
	public AudioSource PlayerDamageSound;
	public AudioSource SafeRoomMusic;
	public AudioSource NotePickupSound;
	public AudioSource NotePlaceSound;
	public AudioSource KeyPickupSound;
	public AudioSource AreaSwitchSound;
	public AudioSource CoinPickupSound;
	public AudioSource CoinStackPickupSound;
	public AudioSource LargeCoinPilePickupSound;
	public AudioSource UIChime;
	public AudioSource RustySwordBreak;
	public AudioSource SwordPickup;
    public AudioSource GemPickupSound;
	public AudioSource GemSetSound;
	
	void Awake()
	{
		DebugOn = false;
		AllDoors = GameObject.FindGameObjectsWithTag("DebugDoor");
	}

	void Start() 
	{		
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}
	
	public void InitializeHealth()
	{
		// Calculate which trim to use based on MaxHP
		int TrimIndex = Mathf.Clamp(Mathf.FloorToInt((MaxHP - 4f) / 2f), 0, HealthbarTrims.Length - 1);

		// Disable all trims
		foreach (GameObject trim in HealthbarTrims)
		{
			trim.SetActive(false);
		}

		// Enable the appropriate trim
		HealthbarTrims[TrimIndex].SetActive(true);

		// Set the health bar slider's maximum value to MaxHP
		HealthbarSlider.maxValue = 20;

		HPBGSlider.maxValue = 20;
		HPBGSlider.value = HP;

		// Set the health bar slider's current value to MaxHP (full health)
		HealthbarSlider.value = HP;

		HealSlider.value = HP;
        HealSlider.maxValue = 20;

        DamageSlider.value = HP;
        DamageSlider.maxValue = 20;
	}
	// public void InitializeHealth() OLD!!!!!!! --- HEART SYSTEM ---- DEFUNCT
	// {

	// 	// NumberOfHearts = Mathf.CeilToInt(MaxHP / 2.0f);
	// 	// HeartAnimators = new Animator[NumberOfHearts];

	// 	// for (int i = 0; i < NumberOfHearts; i++)
	// 	// {
	// 	// 	HeartAnimators[i] = Hearts[i].transform.GetChild(0).GetComponent<Animator>();
	// 	// }

	// 	// //Hearts
	// 	// foreach (var Heart in Hearts)
	// 	// {
	// 	// 	Heart.gameObject.SetActive(false);
	// 	// }

	// 	// for (int i = 0; i < MaxHP /2; i++)
    //     // {
    //     //     Hearts[i].gameObject.SetActive(true);
    //     // }

	// 	// int numberOfHearts = Mathf.CeilToInt(MaxHP / 2.0f);

    //     // // Turn off excess hearts
    //     // for (int i = numberOfHearts; i < Hearts.Length; i++)
    //     // {
    //     //     Hearts[i].gameObject.SetActive(false);
    //     // }

    //     // // Turn on the required number of hearts and set their sprites
    //     // for (int i = 0; i < numberOfHearts; i++)
    //     // {
    //     //     Hearts[i].gameObject.SetActive(true);
    //     // }

	// 	// Healthbar
	// 	// for (int i = 0; i < HealthbarChunks.Length; i++)
	// 	// {
	// 	// 	HealthbarChunks[i].gameObject.SetActive(i == MaxHP);
	// 	// }

	// 	// if (MaxPotions == 1)
	// 	// {
	// 	// 	Potion1.enabled = true;
	// 	// 	Potion2.enabled = false;
	// 	// 	Potion3.enabled = false;
	// 	// 	Potion4.enabled = false;
	// 	// }
	// 	// if (MaxPotions == 2)
	// 	// {
	// 	// 	Potion1.enabled = true;
	// 	// 	Potion2.enabled = true;
	// 	// 	Potion3.enabled = false;
	// 	// 	Potion4.enabled = false;
	// 	// }
	// 	// if (MaxPotions == 3)
	// 	// {
	// 	// 	Potion1.enabled = true;
	// 	// 	Potion2.enabled = true;
	// 	// 	Potion3.enabled = true;
	// 	// 	Potion4.enabled = false;
	// 	// }
	// 	// if (MaxPotions == 4)
	// 	// {
	// 	// 	Potion1.enabled = true;
	// 	// 	Potion2.enabled = true;
	// 	// 	Potion3.enabled = true;
	// 	// 	Potion4.enabled = true;
	// 	// }
	// }

	public void CloseNoteFunction()
	{
		StartCoroutine("CloseNote");
	}

	public void EquipSword()
	{
		HasSword = true;
		PlayerSword.SetActive(true);
	}

	public void Pause()
	{
		if (Paused == false && IsResting == false && GameManager.CanPause == true)
		{
			GameManager.GameQuitting = false;
			AllowInteract = false;
			Player.Controls.MouseLocked = false;
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.None;
			Player.Movement.AllowMouseMove = false;
			Player.Movement.AllowMovement = false;
			CrosshairObject.SetActive(false);
			UIAnims.Play("PlayerStatsPause");
			UIAnims.Play("PauseGame");
			Paused = true;
		}
		else if (Paused == true)
		{
			GameManager.GameQuitting = false;
			StartCoroutine("InteractDelay");
			StartCoroutine("PauseDelay");
			Player.Controls.MouseLocked = true;
			Cursor.visible = false;
			Cursor.lockState = CursorLockMode.Locked;
			Player.Movement.AllowMouseMove = true;
			Player.Movement.AllowMovement = true;
			CrosshairObject.SetActive(true);
			UIAnims.Play("PlayerStatsUnPause");
			UIAnims.Play("UnPauseGame");
			Paused = false;
		}
	}
	
	public void SetPlayerGoldNumber(float value)
	{
		InitialGoldAmount = PlayerGold;
		TargetGoldAmount = value;
	}

	public void AddtoPlayerGoldNumber(float value)
	{
		InitialGoldAmount = PlayerGold;
		TargetGoldAmount += value;
	}

	void Update()
	{	
		if (RustySwordHP == 0 && RustySwordBroken == false && HasRustySword == true)
		{
			RustySwordRemnants.transform.parent = null;
			HasRustySword = false;
			RustySwordBroken = true;
		}
		
		// if (GetKnockedBack == true)
        // {
		// 	Player.AddForce((gameObject.transform.localPosition - HazardDirection).normalized * KnockbackReceived * Time.deltaTime);
        // }
		if (PlayerGold != TargetGoldAmount)
		{
			if(InitialGoldAmount < TargetGoldAmount)
			{
				PlayerGold += (AnimationTime * Time.deltaTime) * (TargetGoldAmount - InitialGoldAmount);
				if (PlayerGold >= TargetGoldAmount)
				{
					PlayerGold = TargetGoldAmount;
				}
			}
			else
			{
				PlayerGold -= (AnimationTime * Time.deltaTime) * (InitialGoldAmount - TargetGoldAmount);
				if (PlayerGold <= TargetGoldAmount)
				{
					PlayerGold = TargetGoldAmount;
				}
			}

			PlayerGoldText.text = PlayerGold.ToString("0");
		}
		if (HP > MaxHP)
		{
			HP = MaxHP;
		}

		if (Input.GetButtonDown("Interact") && CanReadNote == true && NoteScreen.activeInHierarchy == false && PlayerDied == false && Paused == false && AllowInteract == true)
		{	
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			Player.Controls.MouseLocked = false;
			NotePickupSound.Play();
			PlayerStats.SetActive(false);
			Player.Movement.AllowMouseMove = false;
			Player.Movement.AllowMovement = false;
			NoteScreen.SetActive(true);
			CanReadNote = false;
		}

		if (Input.GetButtonDown("Interact") && TutorialDisplaying == true && Paused == false)
		{	
			StartCoroutine("InteractDelay");
			UIChime.pitch = (Random.Range(.9f, 1.15f));
			UIChime.Play();
			CrosshairObject.SetActive(true);
			TutorialDisplaying = false;
			CurrentTutorialSlide.SetActive(false);
			PlayerStats.SetActive(true);
			Player.Movement.AllowMouseMove = true;
			Player.Movement.AllowMovement = true;
			TutorialScreen.SetActive(false);
		}

		if (Input.GetButtonDown("Cancel") && NoteScreen.activeInHierarchy == false && GameManager.CanPause == true && TutorialDisplaying == false && GameManager.GameQuitting == false)
		{	
			Pause();
		}

		if (Input.GetButtonDown("Heal") && CurrentPotions > 0 && HP < MaxHP && PlayerDied == false && Paused == false)
		{	
			StartCoroutine("UsePotion");
		}

		if (Input.GetButtonDown("DebugOn") && CanDebug == true)
		{	
			foreach(GameObject AD in AllDoors)
			{
				if (GameManager.gameObject.GetComponent<GameManager>().IntroSectionFinished == false)
				{
					GameManager.gameObject.GetComponent<GameManager>().StartCoroutine("EndIntroSequence");
					Player.gameObject.transform.position = AltSpawn.transform.position;
					Player.TargetLookAngles = new Vector2(AltSpawn.gameObject.GetComponent<SpawnGizmo>().SpawnerFacingDirection, 0);
					Player.LookAngles = new Vector2(AltSpawn.gameObject.GetComponent<SpawnGizmo>().SpawnerFacingDirection, 0);
					transform.localEulerAngles = new Vector3(AltSpawn.gameObject.GetComponent<SpawnGizmo>().SpawnerFacingDirection, 0, 0);

				}
				FriendlyNPCs = GameObject.FindGameObjectsWithTag("FriendlyNPC");
				foreach (GameObject NPC in FriendlyNPCs )
				{
					if (NPC.gameObject.GetComponent<DialogueManager>().DialogueExhausted == false)
					{
						NPC.gameObject.GetComponent<DialogueManager>().DialogueIndex = NPC.gameObject.GetComponent<DialogueManager>().Dialogue.Length - 1;
					}	
				}
				DebugOn = true;
				AD.SetActive(false);
			}
		}
		if (Input.GetButtonDown("DebugOff") && CanDebug == true)
		{	
			foreach(GameObject AD in AllDoors)
			{
				DebugOn = false;
				AD.SetActive(true);
			}
		}

		if (Input.GetButtonDown("UIToggleOff") && CanDebug == true)
		{	
			if(UIOn == true)
			{
				UIContainer.SetActive(false);
				UIOn = false;
			}
		}
		if (Input.GetButtonDown("UIToggleOn") && CanDebug == true)
		{	
			if(UIOn == false)
			{
				UIContainer.SetActive(true);
				UIOn = true;
			}
		}

		Debug.DrawRay(PlayerCam.transform.position, PlayerCam.transform.forward * SwordRayLength, Color.red);

		if (Physics.Raycast(PlayerCam.transform.position, PlayerCam.transform.forward, out Object, SwordRayLength, ~PlayerLayerMask & ~TriggerLayerMask))
			{
				if (Object.transform.tag == "Breakable")
				{
					if (RustySwordHP == 1 && HasRustySword == true)
					{
						UseRustySwordBreakAnimation = true;
					}
				}
				else
				{
					UseRustySwordBreakAnimation = false;
				}
			}

		if (Input.GetButtonDown("Attack") && IsMeleeAttacking == false && HasSword == true && PlayerDied == false && Paused == false || Input.GetButtonDown("Attack") && IsMeleeAttacking == false && HasRustySword == true && PlayerDied == false && Paused == false)
		{	
			StartCoroutine("MeleeAttack");

			if (Physics.Raycast(PlayerCam.transform.position, PlayerCam.transform.forward, out Object, SwordRayLength, ~PlayerLayerMask & ~TriggerLayerMask))
			{
				if (Object.transform.tag == "Enemy")
				{
					if (Input.GetButtonDown("Attack") && Object.transform.gameObject.GetComponent<EnemyBehaviourScript>().InIFrameState == false)
					{
						Object.transform.gameObject.GetComponent<EnemyBehaviourScript>().Direction = gameObject.transform.forward;
						Object.transform.gameObject.GetComponent<EnemyBehaviourScript>().StartCoroutine("Knockback");
						Object.transform.gameObject.GetComponent<EnemyBehaviourScript>().TakeDamage(SwordDamage);
					}
				}

				if (Object.transform.tag == "Breakable")
				{
					if (Input.GetButtonDown("Attack"))
					{
						Object.transform.gameObject.GetComponent<BreakableScript>().StartCoroutine("Break");
						if(HasRustySword == true)
						{
							RustySwordHP -= 1;
						}
					}
				}

				if (Object.transform.tag == "Untagged")
				{
					if (Input.GetButtonDown("Attack") )
					{
						if (Object.transform.gameObject.layer == LayerMask.NameToLayer("Stone") || Object.transform.gameObject.layer == LayerMask.NameToLayer("Metal")  )
						{
							if (!SwordHitFeedbackMetalStone.isPlaying)
							{
								SwordHitFeedbackMetalStone.PlayDelayed(.25f);
							}
						}
						if (Object.transform.gameObject.layer == LayerMask.NameToLayer("Wood"))
						{
							if (!SwordHitFeedbackWood.isPlaying)
							{
								SwordHitFeedbackWood.PlayDelayed(.25f);
							}
						}

						if (Object.transform.gameObject.layer == LayerMask.NameToLayer("WoodDoor"))
						{
							if (!SwordHitFeedbackWoodDoor.isPlaying)
							{
								SwordHitFeedbackWoodDoor.PlayDelayed(.25f);
							}
						}
					}
				}

				if (Object.transform.tag == "Door" || Object.transform.tag == "DoubleDoor")
				{
					if (Input.GetButtonDown("Attack"))
					{
						if (Object.transform.gameObject.layer == LayerMask.NameToLayer("WoodDoor"))
						{
							if (!SwordHitFeedbackWoodDoor.isPlaying)
							{
								SwordHitFeedbackWoodDoor.PlayDelayed(.25f);
							}
						}

						if (Object.transform.gameObject.layer == LayerMask.NameToLayer("Metal"))
						{
							if (!SwordHitFeedbackMetalStone.isPlaying)
							{
								SwordHitFeedbackMetalStone.PlayDelayed(.25f);
							}
						}
					}
				}
			}
		}
		
		else
		{
			Crosshair.color = CrosshairNormalColor;
		}

		Debug.DrawRay(PlayerCam.transform.position, PlayerCam.transform.forward * InteractRayLength, Color.green);
		
		if (Physics.Raycast(PlayerCam.transform.position, PlayerCam.transform.forward, out Object, InteractRayLength, ~PlayerLayerMask & ~TriggerLayerMask))
		{	
			if (Object.transform.tag == "Bed")
			{
				Crosshair.color = CrosshairFriendlyColor;
				if (Input.GetButtonDown("Interact") && PlayerDied == false && Paused == false && IsResting == false && AllowInteract == true)
				{
					SpawnPoint = Object.collider.gameObject.transform.GetChild(0).gameObject;
					StartCoroutine("Rest");
				}
			}
			if (Object.transform.tag == "Signpost")
			{
				InfoTextObject.SetActive(true);
				InfoText.text = Object.collider.gameObject.GetComponent<SignpostScript>().SignText.text;
			}

			if (Object.transform.tag == "Enemy")
			{
				Crosshair.color = CrosshairEnemyColor;
			}

			if (Object.transform.tag == "Interactable")
			{
				if(Object.collider.gameObject.GetComponent<InteractableScript>().Activated == false)
				{
					Crosshair.color = CrosshairInteractableColor;
					if (Input.GetButtonDown("Interact") && AllowInteract == true)
					{
						if(Object.collider.gameObject.GetComponent<InteractableScript>().Locked == false)
						{
							Object.collider.gameObject.GetComponent<InteractableScript>().Interact();
						}
						if(Object.collider.gameObject.GetComponent<InteractableScript>().Locked == true && Object.collider.gameObject.GetComponent<InteractableScript>().PlayerHasKey == false)
						{
							if(Object.collider.gameObject.GetComponent<InteractableScript>().LockedGate == false)
							{
								Object.collider.gameObject.GetComponent<InteractableScript>().Interact();
								CurrentMessage = LockBrickText;
								if (NotificationDisplaying == false)
								{
									StartCoroutine("InteractNotification");
								}
							}

							if(Object.collider.gameObject.GetComponent<InteractableScript>().LockedGate == true && Object.collider.gameObject.GetComponent<InteractableScript>().CanInteract == true && Object.collider.gameObject.GetComponent<InteractableScript>().PlayerHasKey == false)
							{
								CurrentMessage = Object.collider.gameObject.GetComponent<InteractableScript>().KeyName + " " + GateLockedText;
								if (NotificationDisplaying == false)
								{
									StartCoroutine("InteractNotification");
								}
							}
						}

						if(Object.collider.gameObject.GetComponent<InteractableScript>().Locked == true && Object.collider.gameObject.GetComponent<InteractableScript>().PlayerHasKey == true && Object.collider.gameObject.GetComponent<InteractableScript>().CanInteract == true)
						{
							CurrentMessage = GateUnlockedText + " " + Object.collider.gameObject.GetComponent<InteractableScript>().KeyName;
							if (NotificationDisplaying == false)
							{
								StartCoroutine("InteractNotification");
							}
							Object.collider.gameObject.GetComponent<InteractableScript>().StartCoroutine("GateUnlock");
						}
					}
				}
			}

			if (Object.transform.tag == "Breakable")
			{
				Crosshair.color = CrosshairEnemyColor;
			}

			if (Object.transform.tag == "MissingObjectPuzzle")
			{
				Crosshair.color = CrosshairInteractableColor;
				if (Input.GetButtonDown("Interact") && AllowInteract == true)
					{
						if(Object.collider.gameObject.GetComponent<Puzzle_MissingObjectScript>().ObjectFound == false && Object.collider.gameObject.GetComponent<Puzzle_MissingObjectScript>().IsParent == true)
						{
							CurrentMessage = MissingObjectText + Object.collider.gameObject.GetComponent<Puzzle_MissingObjectScript>().ObjectName;
							if (NotificationDisplaying == false)
							{
								StartCoroutine("InteractNotification");
							}
						}

						if(Object.collider.gameObject.GetComponent<Puzzle_MissingObjectScript>().IsObject == true)
						{
							GemPickupSound.Play();
							CurrentMessage = MissingObjectPickupText + Object.collider.gameObject.GetComponent<Puzzle_MissingObjectScript>().ObjectName;
							if (NotificationDisplaying == false)
							{
								Object.collider.gameObject.GetComponent<Puzzle_MissingObjectScript>().Interact();
								StartCoroutine("InteractNotification");
							}
						}

						if(Object.collider.gameObject.GetComponent<Puzzle_MissingObjectScript>().ObjectFound == true && Object.collider.gameObject.GetComponent<Puzzle_MissingObjectScript>().ObjectPlaced == false && Object.collider.gameObject.GetComponent<Puzzle_MissingObjectScript>().IsParent == true)
						{
							GemSetSound.Play();
							CurrentMessage = MissingObjectPlaceText + Object.collider.gameObject.GetComponent<Puzzle_MissingObjectScript>().ObjectName;
							if (NotificationDisplaying == false)
							{
								Object.collider.gameObject.GetComponent<Puzzle_MissingObjectScript>().Interact();
								StartCoroutine("InteractNotification");
							}
						}
					}
			}

			if (Object.transform.tag == "RustySword")
			{
				Crosshair.color = CrosshairInteractableColor;

				if (Input.GetButtonDown("Interact") && HasRustySword == false && Paused == false && AllowInteract == true) 
				{
					//Receive Rusty Sword
					Object.collider.gameObject.SetActive(false);
					SwordPickup.Play();
					CurrentMessage = ItemPickupText + RustySwordPickupText;
					StartCoroutine("ReceiveRustySword");
					StartCoroutine("InteractNotification");
				}
			}

			if (Object.transform.tag == "Key")
			{
				Crosshair.color = CrosshairInteractableColor;

				if (Input.GetButtonDown("Interact") && PlayerDied == false && Paused == false && AllowInteract == true) 
				{
					KeyPickupSound.Play();
					Object.collider.gameObject.GetComponent<KeyScript>().Activated = false;
					CurrentMessage = KeyPickupText + Object.collider.gameObject.GetComponent<KeyScript>().KeyName;
					StartCoroutine("InteractNotification");
					Object.collider.gameObject.GetComponent<KeyScript>().KeyFunction();
				}
			}

			if (Object.transform.tag == "BrokenLever")
			{
				Crosshair.color = CrosshairInteractableColor;

				if (Input.GetButtonDown("Interact") && PlayerDied == false && Paused == false && AllowInteract == true) 
				{
					//LeverPickup sound play
					if (Object.collider.gameObject.GetComponent<LeverScript>().LeverFound == false && Object.collider.gameObject.GetComponent<LeverScript>().LeverMissing == true )
					{
						CurrentMessage = LeverMissingText;
						StartCoroutine("InteractNotification");
					}
					if (Object.collider.gameObject.GetComponent<LeverScript>().LeverFound == true && Object.collider.gameObject.GetComponent<LeverScript>().LeverMissing == true)
					{
						Object.collider.gameObject.GetComponent<LeverScript>().StartCoroutine("AttachLever");
						CurrentMessage = LeverPlaceText;
						StartCoroutine("InteractNotification");
					}
				}
			}

			if (Object.transform.tag == "BrokenLeverHandle")
			{
				Crosshair.color = CrosshairInteractableColor;

				if (Input.GetButtonDown("Interact") && PlayerDied == false && Paused == false && AllowInteract == true) 
				{
					CurrentMessage = LeverPickupText;
					Object.collider.gameObject.GetComponent<LeverHandleScript>().PickupHandle();
					StartCoroutine("InteractNotification");
				}
			}

			if (Object.transform.tag == "SaveBook")
			{
				Crosshair.color = CrosshairInteractableColor;

				if (Input.GetButtonDown("Interact") && PlayerDied == false && Paused == false && AllowInteract == true && Object.collider.gameObject.GetComponent<SaveBookScript>().Cooldown == false)
				{
					GameManager.SaveGame();
					Object.collider.gameObject.GetComponent<SaveBookScript>().StartCoroutine("UseSaveBook");
				}
			}

			if (Object.transform.tag == "Gold")
			{
				Crosshair.color = CrosshairInteractableColor;

				if (Input.GetButtonDown("Interact") && PlayerDied == false && Paused == false && AllowInteract == true) 
				{
					if(Object.collider.gameObject.GetComponent<GoldScript>().Pile == false && Object.collider.gameObject.GetComponent<GoldScript>().LargePile == false)
					{
						CoinPickupSound.pitch = (Random.Range(.85f, 1.25f));
						CoinPickupSound.Play();
					}
					if(Object.collider.gameObject.GetComponent<GoldScript>().Pile == true && Object.collider.gameObject.GetComponent<GoldScript>().LargePile == false)
					{
						CoinStackPickupSound.pitch = (Random.Range(.85f, 1.25f));
						CoinStackPickupSound.Play();
					}
					if(Object.collider.gameObject.GetComponent<GoldScript>().Pile == true && Object.collider.gameObject.GetComponent<GoldScript>().LargePile == true)
					{
						LargeCoinPilePickupSound.pitch = (Random.Range(.85f, 1.25f));
						LargeCoinPilePickupSound.Play();
					}
					
					Object.collider.gameObject.GetComponent<GoldScript>().StartCoroutine("PickupGold");
					AddtoPlayerGoldNumber(Object.collider.gameObject.GetComponent<GoldScript>().Value);
				}
			}


			if (Object.transform.tag == "Note" && PlayerDied == false && Paused == false && AllowInteract == true)
			{
				CanReadNote = true;
				Crosshair.color = CrosshairInteractableColor;
				Object.collider.gameObject.GetComponent<NoteManager>().FillNote();
			}
			else
			{
				CanReadNote = false;
			}

			if (Object.transform.tag == "FriendlyNPC" && PlayerDied == false && Paused == false && AllowInteract == true)
			{
				if (Object.collider.gameObject.GetComponent<DialogueManager>().CanContinue == true && Object.collider.gameObject.GetComponent<DialogueManager>().DialogueExhausted == false)
				{
					ContinueButton.SetActive(true);
				}
				Crosshair.color = CrosshairFriendlyColor;

				if (Object.collider.gameObject.GetComponent<DialogueManager>().DialogueExhausted == false)
				{
					SpeechBoxActive = true;
					TempSpeechBox = Object.collider.GetComponent<DialogueManager>().SpeechBox1;
					Object.collider.GetComponent<DialogueManager>().SpeechBox1.SetActive(true);
				}
				else if (Object.collider.gameObject.GetComponent<DialogueManager>().DialogueExhausted == true)
				{
					SpeechBoxActive = true;
					TempSpeechBox = Object.collider.GetComponent<DialogueManager>().SpeechBox2;
					Object.collider.GetComponent<DialogueManager>().SpeechBox2.SetActive(true);
				}

				if (Input.GetButtonDown("Interact") && Object.collider.gameObject.GetComponent<DialogueManager>().CanContinue == true  && Object.collider.gameObject.GetComponent<DialogueManager>().IsInterrupted == false)
				{
					Object.collider.gameObject.GetComponent<DialogueManager>().BeginDialogue();
				}
			}

			if (Object.transform.tag == "DoorFront")
			{
				Object.collider.gameObject.GetComponent<DoorDirectionScript>().SetDirectionFront();
			}

			if (Object.transform.tag == "DoorBack")
			{
				Object.collider.gameObject.GetComponent<DoorDirectionScript>().SetDirectionBack();
			}
		
			if (Object.transform.tag == "Door")
			{
				Crosshair.color = CrosshairInteractableColor;

				if(Input.GetButtonDown("Interact") && PlayerDied == false && Paused == false && AllowInteract == true)
				{	
					if (Object.collider.gameObject.GetComponent<DoorScript>().Locked == true && Object.collider.gameObject.GetComponent<DoorScript>().KeysNeeded > 0 && Object.collider.gameObject.GetComponent<DoorScript>().Boarded == false)
					{
						if (Object.collider.gameObject.GetComponent<DoorScript>().PermaLocked == false)
						{
							if (Object.collider.gameObject.GetComponent<DoorScript>().NeedsKey == false)
							{
								CurrentMessage = DoorLockedText;
							}
							else
							{
								CurrentMessage = Object.collider.gameObject.GetComponent<DoorScript>().Key.gameObject.GetComponent<KeyScript>().KeyName + "Required.";
							}
							if (NotificationDisplaying == false)
							{
								StartCoroutine("InteractNotification");
							}
						}
						Object.collider.gameObject.GetComponent<DoorScript>().Interact();
					}

					if (Object.collider.gameObject.GetComponent<DoorScript>().Locked == false && Object.collider.gameObject.GetComponent<DoorScript>().Boarded == false)
					{
						Object.collider.gameObject.GetComponent<DoorScript>().Interact();
					}

					if (Object.collider.gameObject.GetComponent<DoorScript>().Locked == true && Object.collider.gameObject.GetComponent<DoorScript>().KeysNeeded == 0 && Object.collider.gameObject.GetComponent<DoorScript>().PermaLocked == false && Object.collider.gameObject.GetComponent<DoorScript>().Boarded == false)
					{
						CurrentMessage = DoorUnlockedText + " using the " + Object.collider.gameObject.GetComponent<DoorScript>().Key.GetComponent<KeyScript>().KeyName;
						if (NotificationDisplaying == false)
						{
							StartCoroutine("InteractNotification");
						}
						Object.collider.gameObject.GetComponent<DoorScript>().Unlock();
					}
					if (Object.collider.gameObject.GetComponent<DoorScript>().Boarded == true)
					{
						Object.collider.gameObject.GetComponent<DoorScript>().Interact();
						CurrentMessage = DoorBoardedText;
						if (NotificationDisplaying == false)
						{
							StartCoroutine("InteractNotification");
						}
					}
				}
			}

			if (Object.collider.gameObject.tag=="Untagged")
			{
				InfoTextObject.SetActive(false);
				InfoText.text = "";
				Crosshair.color = CrosshairNormalColor;
				//Interact.SetActive(false);
				if (SpeechBoxActive == true)
				{
					TempSpeechBox.SetActive(false);
					TempSpeechBox = null;
					SpeechBoxActive = false;
				}
			}
		}
		else
		{
			InfoTextObject.SetActive(false);
			InfoText.text = "";
			CanReadNote = false;
			ContinueButton.SetActive(false);
			
			Crosshair.color = CrosshairNormalColor;
			//Interact.SetActive(false);
			if (SpeechBoxActive == true)
				{
					TempSpeechBox.SetActive(false);
					TempSpeechBox = null;
					SpeechBoxActive = false;
				}
		}
	}

	void FixedUpdate()
    {
        if (GetKnockedBack == true)
        {
			Player.AddForce(Direction * KnockbackReceived * Time.deltaTime);
        }
    }

	void OnTriggerEnter(Collider col)
    {
		if(col.gameObject.tag == "Hazard" && PlayerDied == false && CanBeDamaged == true)
        {
            DamageToTake = col.gameObject.GetComponent<HazardScript>().HazardDamage;
			KnockbackReceived = col.gameObject.GetComponent<HazardScript>().KnockbackAmount;
			Direction = (gameObject.transform.localPosition - col.gameObject.transform.position).normalized;
			StartCoroutine("Knockback");
			StartCoroutine("ActivateIFrames");
            StartCoroutine("TakeDamage");
        }
		if(col.gameObject.tag == "TextTrigger")
        {
			if(col.gameObject.GetComponent<TextTriggerScript>().Activated == false)
			{
				col.gameObject.GetComponent<TextTriggerScript>().StartCoroutine("BeginDialogue");
			}
        }

		if(col.gameObject.tag == "SpikeTrigger")
        {
			if(col.gameObject.GetComponentInParent<SpikeTrapScript>().Animating == false)
			{
				col.gameObject.GetComponentInParent<SpikeTrapScript>().StartCoroutine("PlayerTriggerSpikes");
			}
        }

		if(col.gameObject.tag == "EffectTrigger")
        {
			if(col.gameObject.GetComponent<EffectTrigger>().Activated == false)
			{
				col.gameObject.GetComponent<EffectTrigger>().Trigger();
			}
        }

		if(col.gameObject.tag == "InstaKillHazard" && PlayerDied == false)
        {
			Physics.IgnoreLayerCollision(10, 11, true);
			DamageToTake = col.gameObject.GetComponent<HazardScript>().HazardDamage;
            StartCoroutine("TakeDamage");
			RenderSettings.fogStartDistance = -1704f;
            RenderSettings.fogEndDistance = 3.5f;
			RenderSettings.fog = true;
        }

		if(col.gameObject.tag == "LocationTrigger" && LocationNameText.text != col.gameObject.GetComponent<LocationTriggerScript>().LocationName && CurrentLocationName != col.gameObject.GetComponent<LocationTriggerScript>().LocationName && CurrentLocationNameAlternate != col.gameObject.GetComponent<LocationTriggerScript>().LocationName)
        {
			if (GameManager.IsMusicSwapping == false)
			{
				GameManager.StartCoroutine("SwapMusic");
			}
			AreaSwitchSound.pitch = (Random.Range(1.32f, 1.48f));
			AreaSwitchSound.PlayDelayed(.45f);
            LocationNameText.text = col.gameObject.GetComponent<LocationTriggerScript>().LocationName;
			CurrentLocationName = col.gameObject.GetComponent<LocationTriggerScript>().LocationName;
			AreaNameText.text = col.gameObject.GetComponent<LocationTriggerScript>().AreaName;
			CurrentAreaName = col.gameObject.GetComponent<LocationTriggerScript>().AreaName;
			CurrentLocationNameAlternate = col.gameObject.GetComponent<LocationTriggerScript>().LocationNameAlternate;
			if (col.gameObject.GetComponent<LocationTriggerScript>().IsOneTimeUse == true)
			{
				col.gameObject.GetComponent<LocationTriggerScript>().NormalTriggers.SetActive(true);
			}
			UIAnims.Play("LocationNameFade");
        }

		if(col.gameObject.tag == "ObjectTrigger")
        {
            col.gameObject.GetComponent<ObjectTriggerScript>().Trigger();
        }
		if(col.gameObject.tag == "IntroTorchTrigger")
        {
			if (col.gameObject.GetComponent<IntroTorchTrigger>().WillAlight== true && col.gameObject.GetComponent<IntroTorchTrigger>().Triggered == false)
			{
				col.gameObject.GetComponent<IntroTorchTrigger>().StartCoroutine("Alight");
				col.gameObject.GetComponent<IntroTorchTrigger>().Triggered = true;
			}
			if (col.gameObject.GetComponent<IntroTorchTrigger>().WillExtinguish == true && col.gameObject.GetComponent<IntroTorchTrigger>().Triggered == false)
			{
				col.gameObject.GetComponent<IntroTorchTrigger>().StartCoroutine("Extinguish");
				col.gameObject.GetComponent<IntroTorchTrigger>().Triggered = true;
			}
            
        }

		if(col.gameObject.tag == "SaveTrigger")
        {
			col.gameObject.GetComponentInParent<SaveTriggerScript>().StartCoroutine("SaveTriggerCooldown");
            GameManager.SaveGame();
			if (col.gameObject.GetComponentInParent<SaveTriggerScript>().IsSpawnPoint == true)
			{
				SpawnPoint = col.gameObject.GetComponentInParent<SaveTriggerScript>().SpawnPointGO;
				if (col.gameObject.GetComponentInParent<SaveTriggerScript>().OneTimeUse == true)
				{
					col.gameObject.GetComponentInParent<SaveTriggerScript>().Activated = true;
				}
			}
			SaveMaster.WriteActiveSaveToDisk(true);
        }

		if(col.gameObject.tag == "UITrigger")
        {
			if (col.gameObject.GetComponent<UITriggerScript>().UIONTrigger == false)
			{
				if(GameManager.IsNewPlayer == true)
				{
					GameManager.IsNewPlayer = false;
				}
				GameManager.StartCoroutine("DisableUI");
			}
			else
			{
				GameManager.StartCoroutine("ActivateUI");
			}
			col.gameObject.GetComponent<UITriggerScript>().Trigger();
        }

		if(col.gameObject.tag == "TeleporterTrigger")
        {
			col.gameObject.GetComponent<PortalScript>().StartCoroutine("Teleport");
        }

		if(col.gameObject.tag == "MusicTrigger")
        {
			if (CurrentLocationName == "Saferoom")
        	{
				GameManager.LowerDungeonParticles.SetActive(true);
			}
            if (GameManager.TheGauntletAmbience.volume > 0)
            {
                StartCoroutine(MusicManager.StartFadeOut(GameManager.TheGauntletAmbience, GameManager.MusicFadeOutDuration, 0));
            }
            if (GameManager.IntroRealmAmbience.volume > 0)
            {
                StartCoroutine(MusicManager.StartFadeOut(GameManager.IntroRealmAmbience, GameManager.MusicFadeOutDuration, 0));
            }
            StartCoroutine(MusicManager.StartFadeIn(GameManager.LowerDungeonAmbience, GameManager.MusicFadeInDuration, GameManager.LowerDungeonAmbienceMaxVolume));

			if (GameManager.LowerDungeonAmbience.volume > 0)
            {
                StartCoroutine(MusicManager.StartFadeOut(GameManager.LowerDungeonAmbience, GameManager.MusicFadeOutDuration, 0));
            }
        }

        if(col.gameObject.tag == "FriendlyNPCTrigger" && col.gameObject.GetComponent<NPCSwapScript>().Triggered == false)
        {
			col.gameObject.GetComponent<NPCSwapScript>().Activated = true;
            col.gameObject.GetComponent<NPCSwapScript>().SwapNPcs();
        }

		if (col.gameObject.tag == "TutorialTrigger")
		{	
			TutorialDisplaying = true;
			AllowInteract = false;
			CrosshairObject.SetActive(false);
			UIChime.Play();
			UIChime.pitch = (Random.Range(.9f, 1.15f));
			CurrentTutorialSlide = col.gameObject.gameObject.GetComponent<TutorialTriggerScript>().TutorialSlide.gameObject;
			col.gameObject.gameObject.GetComponent<TutorialTriggerScript>().Display();
			TutorialScreen.SetActive(true);
			col.gameObject.SetActive(false);
			PlayerStats.SetActive(false);
			Player.Movement.AllowMouseMove = false;
			Player.Movement.AllowMovement = false;
		}
    }

	void OnTriggerExit(Collider col)
    {
		if(col.gameObject.tag == "MusicTrigger" && SRMIsPlaying == true)
        {
			StartCoroutine("StopSafeRoomMusic");
        }
		if(col.gameObject.tag == "InstaKillHazard" && PlayerDied == false)
        {
			RenderSettings.fog = true;
        }
    }

	void OnTriggerStay(Collider col)
    {
		if(col.gameObject.tag == "MusicTrigger" && SRMIsPlaying == false)
        {
			SRMIsPlaying = true;
			SafeRoomMusic.Play();
			StartCoroutine(MusicManager.StartFadeIn(SafeRoomMusic, .55f,.85f));
        }
    }

	public IEnumerator Knockback()
    {   
        GetKnockedBack = true;
        yield return new WaitForSeconds(.25f);
		GetKnockedBack = false;
    }

	public IEnumerator StopSafeRoomMusic()
    {   
		StartCoroutine(MusicManager.StartFadeOut(SafeRoomMusic, 6f,0f));
        yield return new WaitForSeconds(6f);
		SafeRoomMusic.Stop();
		SRMIsPlaying = false;
		StopCoroutine("StopSafeRoomMusic");
    }
	
	public IEnumerator UsePotion()
{
    if (CurrentPotions > 0 && HP < MaxHP)
    {
        string potionAnimName = $"Potion{CurrentPotions}";
        GameObject potionObj = this.GetType().GetField(potionAnimName)?.GetValue(this) as GameObject;
        if (potionObj != null)
        {
            potionObj.GetComponentInParent<Animator>().Play("PotionFlashUse");
        }

        Healing = true;
        StopCoroutine("TakeDamage");
        WaitForSeconds delay = new WaitForSeconds(1f);
        PotionUse.Play();
        CurrentPotions--;

        MissingHP = MaxHP - HP;
        float healAmount = Mathf.Min(PotionHealAmount, MissingHP);
        float initialHP = HP;
        HP += healAmount;
        HP = Mathf.Clamp(HP, 0f, MaxHP);

        UpdateHealthDisplay(initialHP);

        yield return delay;
        Healing = false;
    }
}
	
	private void UpdateHealthDisplay(float initialHP)
    {
        if (healCoroutine != null) StopCoroutine(healCoroutine);
        if (damageCoroutine != null) StopCoroutine(damageCoroutine);

        healCoroutine = StartCoroutine(UpdateHealSlider(initialHP));
        damageCoroutine = StartCoroutine(UpdateDamageSlider(initialHP));
    }

	 private IEnumerator UpdateHealSlider(float initialHP)
    {
        float startValue = HealSlider.value;
        float endValue = HP;
        float elapsedTime = 0f;
        float duration = 0.5f;  // Adjust this for faster/slower animation

        while (elapsedTime < duration)
        {
            HealSlider.value = Mathf.Lerp(startValue, endValue, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        HealSlider.value = endValue;
    }

    private IEnumerator UpdateDamageSlider(float initialHP)
    {
        yield return new WaitForSeconds(0.2f);  // Small delay before damage slider starts moving

        float startValue = DamageSlider.value;
        float endValue = HP;
        float elapsedTime = 0f;
        float duration = 0.7f;  // Adjust this for faster/slower animation

        while (elapsedTime < duration)
        {
            DamageSlider.value = Mathf.Lerp(startValue, endValue, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        DamageSlider.value = endValue;
    }

	// public void RefillHearts(int AmountToHeal)
	// {
	// 	// Initialize with healing points to apply
	// 	int RemainingHealPoints = AmountToHeal;

	// 	// Iterate through the hearts from left to right
	// 	for (int i = 0; i < NumberOfHearts && RemainingHealPoints > 0; i++)
	// 	{
	// 		Animator animator = Hearts[i].transform.GetChild(0).GetComponent<Animator>();
	// 		string parentContainerName = Hearts[i].gameObject.name;

	// 		// Get the current sprite of the heart
	// 		Image heartSpriteRenderer = Hearts[i].transform.GetChild(0).transform.GetChild(0).transform.gameObject.GetComponent<Image>();
	// 		Sprite currentSprite = heartSpriteRenderer.sprite;

	// 		// Debug log the name of the current sprite for the heart
	// 		// Debug.Log($"Heart {i + 1} ({parentContainerName}): Current Sprite: {currentSprite.name}");

	// 		// Determine the initial status of the heart based on the sprite
	// 		int InitialStatus = GetHeartStatusFromSprite(currentSprite);

	// 		// Debug log the initial status
	// 		// Debug.Log($"Heart {i + 1} ({parentContainerName}): Initial Status: {GetStatusString(InitialStatus)}");

	// 		// If the heart is full, move on to the next heart
	// 		if (InitialStatus == 2)
	// 		{
	// 			// Debug.Log($"Heart {i + 1} ({parentContainerName}): Full, moving to the next heart");
	// 			continue;
	// 		}

	// 		// Calculate the healing to apply to the current heart
	// 		int HealsToApplyToCurrentHeart = Mathf.Min(2 - InitialStatus, RemainingHealPoints);

	// 		// Debug log the healing to apply
	// 		// Debug.Log($"Heart {i + 1} ({parentContainerName}): Heals to apply to current heart: {HealsToApplyToCurrentHeart}");

	// 		// If the heart is empty, play the appropriate animation
	// 		if (InitialStatus == 0)
	// 		{
	// 			if (HealsToApplyToCurrentHeart == 1)
	// 			{
	// 				animator.SetTrigger("RefillHeart_EmptyToHalf");
	// 				// Debug.Log($"Heart {i + 1} ({parentContainerName}): Playing RefillHeart_EmptyToHalf animation");
	// 			}
	// 			else
	// 			{
	// 				animator.SetTrigger("RefillHeart_EmptyToFull");
	// 				// Debug.Log($"Heart {i + 1} ({parentContainerName}): Playing RefillHeart_EmptyToFull animation");
	// 			}
	// 		}

	// 		// If the heart is half, play the appropriate animation
	// 		else if (InitialStatus == 1)
	// 		{
	// 			animator.SetTrigger("RefillHeart_HalfToFull");
	// 			// Debug.Log($"Heart {i + 1} ({parentContainerName}): Playing RefillHeart_HalfToFull animation");
	// 		}

	// 		// Update the remaining healing points after applying it to the current heart
	// 		RemainingHealPoints -= HealsToApplyToCurrentHeart;       

	// 		// Log the remaining healing points after applying it to the current heart
	// 		// Debug.Log($"Heart {i + 1} ({parentContainerName}): Updated Status: {GetStatusString(InitialStatus)}, Remaining Amount to Heal: {RemainingHealPoints}");

			
	// 	}
	// 	// Update the HP value
	// 	HP = Mathf.Min(HP += AmountToHeal, MaxHP);
	// 	MissingHP = 0;
	// }

	// // Function to get the heart status based on the sprite
	// private int GetHeartStatusFromSprite(Sprite sprite)
	// {
	// 	// Assuming you have a specific way to identify full, half, and empty sprites
	// 	// You might use sprite names or some other property of the sprites to determine the status

	// 	// Example: Check if the sprite name contains "Full" for full hearts
	// 	if (sprite.name.Equals("Heart"))
	// 	{
	// 		return 2; // Full
	// 	}
	// 	// Example: Check if the sprite name contains "Half" for half hearts
	// 	else if (sprite.name.Equals("Heart_Half"))
	// 	{
	// 		return 1; // Half
	// 	}
	// 	else
	// 	{
	// 		return 0; // Empty
	// 	}
	// }


	public IEnumerator IncreaseGoldCount()
	{
		WaitForSeconds delay = new WaitForSeconds(1f);
		yield return delay;
	}

	public IEnumerator Rest()
	{	
		WaitForSeconds delay = new WaitForSeconds(2f);	
		AllowInteract = false;
		GameManager.CanPause = false;
		DeathScreenAnims.Play("SleepFadeIn");
		IsResting = true;
		CanBeDamaged = false;
		Player.Movement.AllowMouseMove = false;
		Player.Movement.AllowMovement = false;
		yield return delay;		
		foreach (char letter in RestText.ToCharArray())
            {
                RestTextUI.text += letter;
                yield return new WaitForSeconds(TypingDelay1); 
            }
		Player.gameObject.transform.position = SpawnPoint.transform.position;
		Player.TargetLookAngles = new Vector2(SpawnPoint.gameObject.GetComponent<SpawnGizmo>().SpawnerFacingDirection, 0);
        Player.LookAngles = new Vector2(SpawnPoint.gameObject.GetComponent<SpawnGizmo>().SpawnerFacingDirection, 0);
        transform.localEulerAngles = new Vector3(SpawnPoint.gameObject.GetComponent<SpawnGizmo>().SpawnerFacingDirection, 0, 0);
		GameManager.ResetEnemies();
		HP = MaxHP;
		CurrentPotions = MaxPotions;

		Potion1.GetComponentInParent<Animator>().Play("PotionFlashRefill");
		Potion2.GetComponentInParent<Animator>().Play("PotionFlashRefill");		
		Potion3.GetComponentInParent<Animator>().Play("PotionFlashRefill");
		Potion4.GetComponentInParent<Animator>().Play("PotionFlashRefill");						
		SaveMaster.WriteActiveSaveToDisk(true);
		yield return delay;
		RestTextUI.text = "";
		DeathScreenAnims.Play("SleepFadeOut");
		Player.Movement.AllowMouseMove = true;
		Player.Movement.AllowMovement = true;
		InteractText.text = "";
		Interact.SetActive(false);
		NotificationDisplaying = false;
		CanBeDamaged = true;
		IsResting = false;
		GameManager.CanPause = true;
		StartCoroutine("InteractDelay");
		StopCoroutine("Rest");
	}

	public IEnumerator InteractDelay()
	{	
		WaitForSeconds delay = new WaitForSeconds(.10f);	
		yield return delay;
		AllowInteract = true;		
	}

	public IEnumerator PauseDelay()
	{	
		if (GameManager.IsNewPlayer == false)
		{
			WaitForSeconds delay = new WaitForSeconds(PauseDelayTime);	
			GameManager.CanPause = false;
			yield return delay;
			GameManager.CanPause = true;	
		}
	}

	public IEnumerator TakeDamage()
    {   
        UIAnims.Play("HealthFlash");
        WaitForSeconds delay = new WaitForSeconds(.05f);   
        PlayerDamageSound.Play();
        
        float initialHP = HP;

        HP -= DamageToTake;
        HP = Mathf.Clamp(HP, 0, MaxHP);
        if (HP == 0)
        {
            GameManager.StartCoroutine("Die");
        }
        yield return delay;

        UpdateHealthDisplay(initialHP);
    }

	public IEnumerator ReceiveRustySword()
	{   
		WaitForSeconds delay = new WaitForSeconds(.0f);   
		PlayerAnims.SetTrigger("ReceiveSword");
		HasRustySword = true;
		RustySword1.SetActive(true);
		//PlaySound
		
		yield return delay;


		StopCoroutine("ReceiveRustySword");
	}

	public IEnumerator ActivateIFrames()
	{	
		CanBeDamaged = false;
		WaitForSeconds delay = new WaitForSeconds(IFrameDuration);	
		yield return delay;
		CanBeDamaged = true;
	}

	public IEnumerator MeleeAttack()
	{		
		IsMeleeAttacking = true;
		WaitForSeconds delay = new WaitForSeconds(.85f);
		WaitForSeconds BreakSoundDelay = new WaitForSeconds(.35f);
		if (!SwordSwing.isPlaying)
		{
			SwordSwing.Play();
			if(UseRustySwordBreakAnimation == false)
			{
				PlayerAnims.SetTrigger("SwingSword");
			}
			else
			{
				PlayerAnims.SetTrigger("SwingRustySword");
				yield return BreakSoundDelay;
				RustySwordBreak.Play();
			}
		}
		
		yield return delay;

		IsMeleeAttacking = false;
		StopCoroutine("MeleeAttack");
	}

	public IEnumerator InteractNotification()
	{
		if (!NotificationDisplaying)
		{
			NotificationDisplaying = true;
			WaitForSeconds delay = new WaitForSeconds(InteractionNotificationDisplayTime);
			WaitForSeconds EndDelay = new WaitForSeconds(.45f);
			
			InteractText.text = CurrentMessage;
			UIAnims.SetTrigger("InteractFadeIn");

			//DisplaySound.Play();
			yield return delay;
			UIAnims.SetTrigger("InteractFadeOut");
			yield return EndDelay;
			InteractText.text = "";
			NotificationDisplaying = false;
			StopCoroutine("InteractNotification");
		}
	}


	public IEnumerator CloseNote()
	{	
		WaitForSeconds delay = new WaitForSeconds(.25f);
		yield return delay;
		NotePlaceSound.Play();
		PlayerStats.SetActive(true);
		CanReadNote = true;
		Player.Controls.MouseLocked = true;
		Player.Movement.AllowMouseMove = true;
		Player.Movement.AllowMovement = true;
		NoteScreen.SetActive(false);
	}

	public IEnumerator PlayDeathCam()
	{	
		WaitForSeconds delay = new WaitForSeconds(0f);

		// DeathCam.transform.parent = PlayerCam.transform;
		// DeathCam.transform.position = PlayerCam.transform.position;
		// DeathCam.transform.rotation = PlayerCam.transform.rotation;

		// DeathCam.transform.parent = null;

		// MainCam.enabled = false;
		// WeaponCam.enabled = false;
		// NoPPCam.enabled = false;
		// NoPPDeathCam.enabled = true;
		// DeathCamera.enabled = true;
		// DeathCam.gameObject.GetComponent<Animator>().SetTrigger("DeathAnim1");

 		yield return delay;

		// MainCam.enabled = true;
		// WeaponCam.enabled = true;
		// NoPPCam.enabled = true;
		// NoPPDeathCam.enabled = false;
		// DeathCamera.enabled = false;
	}


// private void UpdateHearts(int InitialHP)
// {
//     int remainingDamage = DamageToTake; // Initialize with damage to apply

//     // Debug.Log($"Initial HP: {InitialHP}, DamageToTake: {DamageToTake}");

//     // Iterate through the hearts from right to left
//     for (int i = NumberOfHearts - 1; i >= 0 && remainingDamage > 0; i--)
//     {
//         if (HeartAnimators[i] != null)
//         {
//             // Debug.Log($"Checking Heart {i + 1}");

//             // Calculate the remaining HP after taking damage
//             int remainingHP = InitialHP - i * 2;

//             // Ensure remaining HP doesn't go below 0
//             remainingHP = Mathf.Max(0, remainingHP);

//             int initialStatus = remainingHP >= 2 ? 2 : (remainingHP == 1 ? 1 : 0);

//             // Debug.Log($"Initial Heart Status: {GetStatusString(initialStatus)}");

//             // If the heart is empty, move on to the next heart
//             if (initialStatus == 0)
//             {
//                 // Debug.Log("Heart is empty, moving to the next heart");
//                 continue;
//             }

//             // Log the initial damage to apply
//             // Debug.Log($"Initial Remaining Damage: {remainingDamage}");

//             // Calculate the damage to apply to the current heart
//             int damageToApplyToCurrentHeart = Mathf.Min(initialStatus, remainingDamage);

//             // If the heart is full, play FullDamage animation if needed
//             if (initialStatus == 2)
//             {
//                 // Debug.Log($"Heart is full");

//                 if (damageToApplyToCurrentHeart == 2)
//                 {
//                     HeartAnimators[i].SetTrigger("UnfillHeart_FullToEmpty");
//                     // Debug.Log($"Required animation: FullDamage");
//                     // Debug.Log($"Playing FullDamage animation for Heart {i + 1}");
//                     // Debug.Log($"Damage Applied: 2");
//                 }
//                 else if (damageToApplyToCurrentHeart == 1)
//                 {
//                     HeartAnimators[i].SetTrigger("UnfillHeart_FullToHalf");
//                     // Debug.Log($"Required animation: HalfDamageFromFull");
//                     // Debug.Log($"Playing HalfDamageFromFull animation for Heart {i + 1}");
//                     // Debug.Log($"Damage Applied: 1");
//                 }
//             }

//             // If the heart is half, play EmptyFromHalf or HalfDamageFromHalf animation if needed
//             if (initialStatus == 1)
//             {
//                 //Debug.Log($"Heart is half");

//                 if (damageToApplyToCurrentHeart == 1)
//                 {
//                     HeartAnimators[i].SetTrigger("UnfillHeart_HalfToEmpty");
//                     // Debug.Log($"Required animation: EmptyFromHalfDamage");
//                     // Debug.Log($"Playing EmptyFromHalf animation for Heart {i + 1}");
//                     // Debug.Log($"Damage Applied: 1");
//                 }
//                 else if (damageToApplyToCurrentHeart == 2)
//                 {
//                     HeartAnimators[i].SetTrigger("UnfillHeart_HalfToEmpty");
//                     // Debug.Log($"Required animation: HalfDamageFromHalf");
//                     // Debug.Log($"Playing HalfDamageFromHalf animation for Heart {i + 1}");
//                     // Debug.Log($"Damage Applied: 2");
//                 }
//             }

//             // Update the remaining damage after applying it to the current heart
//             remainingDamage -= damageToApplyToCurrentHeart;

//             // Log the remaining damage after applying it to the current heart
//             // Debug.Log($"Remaining DamageToApply: {remainingDamage}");
//         }
//     }
// }



	private string GetStatusString(int status)
	{
		switch (status)
		{
			case 0: return "Empty";
			case 1: return "Half";
			case 2: return "Full";
			default: return "Unknown";
		}
	}

	public void OnLoad(string data)
    {
       SaveData saveData = JsonUtility.FromJson<SaveData>(data);
	   PlayerGold = saveData.PlayerGold;
       MaxMoveSpeed = saveData.MaxMoveSpeed;
       MaxHP = saveData.MaxHP;
       MaxSwordDamage = saveData.MaxSwordDamage;
	   MaxBowDamage = saveData.MaxBowDamage;
	   HasDash = saveData.HasDash;
	   HasSword = saveData.HasSword;
	   HasCrossbow = saveData.HasCrossbow;
	   HasLatchBoltUpgrade = saveData.HasLatchBoltUpgrade;
	   HasExplosiveBoltUpgrade = saveData.HasExplosiveBoltUpgrade;
	   FacingDirection = saveData.FacingDirection;
	   SpawnPoint = saveData.SpawnPoint;
	   CurrentLocationName = saveData.CurrentLocationName;
	   CurrentAreaName = saveData.CurrentAreaName;
	   CurrentLocationNameAlternate = saveData.CurrentLocationNameAlternate;
	   HasRustySword = saveData.HasRustySword;
	   RustySwordHP = saveData.RustySwordHP;
    }

    public string OnSave()
    {
        return JsonUtility.ToJson(new SaveData() 
        { 
			PlayerGold = this.PlayerGold,
            MaxMoveSpeed = this.MaxMoveSpeed,
			MaxHP = this.MaxHP,
			MaxSwordDamage = this.MaxSwordDamage,
			MaxBowDamage = this.MaxBowDamage,
			HasDash = this.HasDash,
			HasSword = this.HasSword,
			HasCrossbow = this.HasCrossbow,
			HasLatchBoltUpgrade = this.HasLatchBoltUpgrade,
			HasExplosiveBoltUpgrade = this.HasExplosiveBoltUpgrade,
			FacingDirection = this.FacingDirection,
			SpawnPoint = this.SpawnPoint,
			CurrentLocationName = this.CurrentLocationName,
			CurrentAreaName = this.CurrentAreaName,
			CurrentLocationNameAlternate = this.CurrentLocationNameAlternate,
			HasRustySword = this.HasRustySword,
			RustySwordHP = this.RustySwordHP,
        });
    }

    public bool OnSaveCondition()
    {
        return true;
    }
}
