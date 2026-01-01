using System;
	using Lowscope.Saving;
	using Lowscope.Saving.Core;
	using TMPro;
	using UnityEngine;
	using UnityEngine.SceneManagement;
	using UnityEngine.UI;

	public class CheckForSave : MonoBehaviour
	{
		[SerializeField] Button startButton;
		[SerializeField] TextMeshProUGUI startButtonText;

		bool hasSavedPreviously => SaveFileUtility.IsSlotUsed(0); // 0 is the initial slot.

		void Awake()
		{
			// Set the text for the button based on if there is a save or not.
			startButtonText.SetText(hasSavedPreviously? "Continue" : "New Game");
			//startButton.onClick.AddListener(OnStartGame);
		}
		
		// void OnStartGame()
		// {
		// 	if (hasSavedPreviously)
		// 	{
		// 		// Actually better to use this, since you just have one save slot.
		// 		SaveMaster.SetSlot(0, false);
				
		// 		// This actually works with multiple slots, you could also just set the slot to the initial one here.
		// 		// SaveMaster.SetSlotToLastUsedSlot(false);
		// 	}
		// 	else
		// 	{
		// 		// This sets the game to a temporary slot, so nothing is saved automatically.
		// 		// But in your case you can also just set it to slot 0. Or if its loaded by default you can just leave it.
		// 		SaveMaster.SetSlotToTemporarySlot(false);
		// 		SceneManager.LoadScene("MySceneHere");
		// 	}
		// }

		void ExampleMethods()
		{
			// This is an alternative way of checking for the last used slot.
			// Only recommended though if you have a load menu, as its saved in playerprefs
			bool isSlotValid = SaveMaster.GetLastUsedValidSlot() == -1;
			
		}


		[Serializable]
		public struct MyCompletedGameData
		{
			public bool completedWithBadEnding;
		}
		
		void CompleteGame()
		{
			// The SetString data does not get wiped by WipeSceneData, unless you have a scene called 'Global', so watch out with that.
			// After setting this, you can obtain it again using SaveMaster.GetString("CompletedGameData"); You can also just set individual parts.
			// However if you have a lot of data just using the JsonUtility can save you some code.
			SaveMaster.SetString("CompletedGameData", JsonUtility.ToJson(new MyCompletedGameData()
			{
				completedWithBadEnding = true
			}));
			
			// Here we iterate through all the scenes that exist in the build.
			// And wipe the data for each scene. As we want a clean slate.
			int sceneCount = SceneManager.sceneCountInBuildSettings;     
			for (int i = 0; i < sceneCount; i++)
			{
				var sceneInBuild = System.IO.Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
				SaveMaster.WipeSceneData(sceneInBuild);
			}
		}
	}