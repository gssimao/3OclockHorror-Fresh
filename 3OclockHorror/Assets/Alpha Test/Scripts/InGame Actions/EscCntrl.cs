using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EscCntrl : MonoBehaviour
{
    [SerializeField]
    Animator Fade;
    Scene currentScene;
    AudioManager manager;
    private bool endingTriggered = false;
    public sendMessage CantScapeMessage;
    private void Awake()
    {
        manager = FindObjectOfType<AudioManager>();
    }
    public void ReloadGame()
    {
        if (!endingTriggered)
        {
            endScreenControl.ReleasePersistent();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name); // loads current scene
        }
        else
        {
            this.gameObject.SetActive(false);
            CantScapeMessage.TriggerCreepyFont();
        }
    }

    public void MainMenu()
    {
        manager = FindObjectOfType<AudioManager>();
        manager.StopAll();
        Debug.Log("Main menu time");

        if(!endingTriggered)
        {
            manager.StopAll();
            ChangeScene();
        }
        else
        {
            this.gameObject.SetActive(false);
            CantScapeMessage.TriggerCreepyFont();
        }
    }
    public void ChangeScene()
    {
        StartCoroutine(LoadYourAsyncScene());
    }

    public IEnumerator LoadYourAsyncScene()
    {
        Fade.gameObject.SetActive(true);
        Fade.SetTrigger("fadeOut");
        

        currentScene = SceneManager.GetActiveScene();

        //yield return new WaitForSeconds(0.7f);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Main_Menu_Alpha_(options)", LoadSceneMode.Additive);
        CanvasGroup fadeGroup = Fade.GetComponent<CanvasGroup>();

        // Wait until the menu has loaded and the fade is fully black. The old && stopped
        // as soon as either one finished, so hub could unload while the screen was still clear.
        while (!asyncLoad.isDone || fadeGroup.alpha < 0.999f)
        {
            yield return null;
        }

        endScreenControl.ReleasePersistent();
        SceneManager.UnloadSceneAsync(currentScene);
    }
    public void EndingComplete(bool complete)
    {
        endingTriggered = complete;
    }
}
