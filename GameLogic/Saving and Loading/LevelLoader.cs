using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelLoader : MonoBehaviour
{
    public GameObject LoadingScreen;
    public GameObject MainMenu;

    public GameObject[] Torches;
    
    public Image LoadingSlider;

    public Animator LoadingAnims;

    public AudioSource BGM;

    public bool CanSwitchScenes;

    private bool isSceneLoaded = false;
    private bool triggerTransition = false; // Added trigger flag

    public float MusicFadeOutDuration;
    public float SceneSwapBuffer;

    private void Start()
    {
        // Check if save data exists
        // Activate continue button
    }

    public void NewGame()
    {
        LoadingAnims.SetBool("MenuItemsFade", true);
        LoadingAnims.SetBool("TriggerLoadingScreen", true);
        StartCoroutine(LoadAsyncOperation());
    }

    public void LoadGame()
    {
        LoadingAnims.SetBool("MenuItemsFade", true);
        LoadingAnims.SetBool("TriggerLoadingScreen", true);
        StartCoroutine(LoadAsyncOperation());
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void StartTransition() // Called when you want to trigger the transition
    {
        triggerTransition = true;
    }

    public void TurnOnBGM() // Called when you want to trigger the transition
    {
        BGM.Play();
    }

    // Update is called once per frame
    void Update()
    {
        // Check for the trigger, and transition if triggered
        if (isSceneLoaded && triggerTransition)
        {
            LoadingAnims.SetBool("StartTransition", true);
            triggerTransition = false; // Reset the trigger
        }
    }

    public void ActivateTorches()
    {
        foreach (GameObject Torch in Torches)
        {
            Torch.GetComponent<TorchScript>().Alight();
        }
    }

    public IEnumerator FadeMusicOut()
	{	
        WaitForSeconds delay = new WaitForSeconds(0f);
        StartCoroutine(MusicManager.StartFadeOut(BGM, MusicFadeOutDuration, 0));
        yield return delay;
	}

    public IEnumerator SceneDelay()
	{	
        WaitForSeconds delay = new WaitForSeconds(MusicFadeOutDuration + SceneSwapBuffer);
        yield return delay;
        CanSwitchScenes = true;
	}

    IEnumerator LoadAsyncOperation()
    {
        yield return null;
        AsyncOperation gameLevel = SceneManager.LoadSceneAsync("MainLevel");
        gameLevel.allowSceneActivation = false;

        while (!gameLevel.isDone)
        {
            LoadingSlider.fillAmount = gameLevel.progress + .1f; // Update the level progress variable

            if (gameLevel.progress >= .9f)
            {
                //transition and load scene after animating
                isSceneLoaded = true;
                triggerTransition = true;
                StartTransition();
                StartCoroutine("FadeMusicOut");
                StartCoroutine("SceneDelay");
                if (CanSwitchScenes == true)
                {
                    Debug.Log("Switching Scenes");
                    gameLevel.allowSceneActivation = true;
                }
            }

            yield return null;
        }
    }

}
