using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenumanager : MonoBehaviour
{
    public GameObject LoadingScreen;
    public GameObject MainMenu;

    private void Start() 
    {
        //if save data existst 
        // activate continue button
    }

    public void NewGame()
    {
        //Wipe Save Data - Load Scene
    }

    public void LoadGame() 
    {
        StartCoroutine("LoadAsyncOperation");    
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    // Update is called once per frame
    void Update()
    {
        //
    }

    IEnumerator LoadAsyncOperation()
    {
        AsyncOperation gameLevel = SceneManager.LoadSceneAsync(1);
        
        while (gameLevel.progress < 1)
        {
            MainMenu.SetActive(false);
            LoadingScreen.SetActive(true);
            yield return new WaitForEndOfFrame();
        }
    }
}
