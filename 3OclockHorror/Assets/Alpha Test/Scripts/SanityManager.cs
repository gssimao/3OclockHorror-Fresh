using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class SanityManager : MonoBehaviour
{
    public float sanityValue; //Variable that holds how much sanity the player has

    public sendMessage MidSanityMessage;
    public sendMessage MidLowSanityMessage;
    public sendMessage LowSanityMessage;
    bool midSanityPlayed;
    bool midLowSanityPlayed;
    bool lowSanityPlayed;

    public float timeLeft; // how long will the flick go for.
    public Material material; //reference to the sprite renderer
    public bool effectOn = false; //see if there is something playing
    private int currentlyPlaying = 0; // see what effect is playing currently
    public string GameOverScene;
   
    public int[] effectCue = new int[] {0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}; // total of 11 slots going from 0 to 10 
    //cue list of effect that need to be be played next
    public GameObject ScreenVeins;

    [SerializeField]
    endScreenControl escntrl;

    [SerializeField]
    VideoPlayer deathVP;
    Scene currentScene;
    int tick = 0;
    AudioManager manager;
    public FloorAudioController sound;

    [SerializeField] private LightMatch lightMatch;

    void Awake()
    {
        lightMatch = this.GetComponent<LightMatch>();
        material.SetFloat("_Flick", 0f);
        //deathVP.gameObject.SetActive(false);
    }

    private void Update()
    {
        // Each band fires once per run. TriggerMessage ignores playOnlyOnce, and these
        // three messages destroy themselves, so a later frame must not touch them again.
        if (!midSanityPlayed && sanityValue < 70 && sanityValue > 60 && MidSanityMessage != null)
        {
            midSanityPlayed = true;
            MidSanityMessage.TriggerMessage();
        }
        if (!midLowSanityPlayed && sanityValue < 50 && sanityValue > 30 && MidLowSanityMessage != null)
        {
            midLowSanityPlayed = true;
            MidLowSanityMessage.TriggerMessage();
        }
        if (!lowSanityPlayed && sanityValue < 20 && sanityValue > 0 && LowSanityMessage != null)
        {
            lowSanityPlayed = true;
            LowSanityMessage.TriggerMessage();
        }

        if (sanityValue <= 0)
        {
            if (tick == 0)
            {
                tick++;
                PlayGameOver();
            }
        }
        
        //this is the part of the sript that used to handle effects and also shake the camera
        //when hitting the watcher. There is also an effect queue that could manage the instance of more than one
        // effect at a time. 

        /*if (effectOn)
        {
            //StartCoroutine(ShakeScrean());
            if (timeLeft > 0)
            {
                timeLeft -= Time.deltaTime; //countdown to turn off the effect.
            }
            else if (timeLeft <= 0)
            {
                turnOffEffect(currentlyPlaying);
            }
        }

        if(effectCue[0] != 0 && effectOn == false)
        {
            playEffect(effectCue[0]);
            removeEffectCue();
        }*/
    }


    public void ChangeSanity(float changeValue)
    {
        sanityValue = sanityValue + changeValue;
        lightMatch.ChangeMaskSize(changeValue/100);
        //playEffect(1);//this calls the first effect, the red flicking lights
        if(sanityValue<=20 && !ScreenVeins.activeSelf)
        {
            ScreenVeins.SetActive(true);
        }
        //exemple for the future playEffect(1, 0.1); 
        //future iterations could have a second input to determine the shader effect intensity in the scene.
    }

    public void playEffect(int effectNumber)
    {
        if(!effectOn)
        {
            effectOn = true; //turning the bool on for the update calculation later
            switch (effectNumber)
            {
                case 1:
                    timeLeft = 8.0f;//setting for how long the effect will be active
                    material.SetFloat("_Flick", 0.4f); // activating the effect // the flick is at (0.4). Currently is can go from 0 to 0.4.
                    currentlyPlaying = 1;
                    break;

//-------------------------------------------------------------------------------------------------------

                case 2:// this slot is reserved for future effects
                    break;

//-------------------------------------------------------------------------------------------------------

                default://in case some something goes wrong
                    Debug.Log("The effect input is not in range the timer is set to 0 and no effects will play");
                    timeLeft = 0f;
                    break;
            }
        }
        else
        {
            if(effectNumber == currentlyPlaying || effectNumber == effectCue[0])
            {
                return;
            }
            else
            {
                arrangeEffectCue(effectNumber); // put the effect on the cue to be player later
            }
        }
        

    }

    public void turnOffEffect(int effectNumber)
    {
        effectOn = false; //turning the branch of calculation off after it's done
        switch (effectNumber) 
        {
            case 1:
                material.SetFloat("_Flick", 0);//setting the flick to zero and stopping the effect
                currentlyPlaying = 0;
                break;

//-------------------------------------------------------------------------------------------------------

            case 2:// this slot is reserved for future effects
                break;

//-------------------------------------------------------------------------------------------------------

            default://in case something goes wrong
                Debug.Log("The effect input is not in range the timer is set to 0 and no effects will play");
                timeLeft = 0;
                break;
        }

    }

    private void arrangeEffectCue(int effectNumber)
    {
        for(int i = 0; i < 10; i++)
        {
            if(effectCue[i] == 0)
            {
                effectCue[i] = effectNumber;
                break;
            }
        }
    }

    private void removeEffectCue()
    {
        for (int i = 0; i < 9; i++)
        {
            effectCue[i] = effectCue[i+1];
        }
        effectCue[10] = 0;
    }

    void PlayGameOver()
    {
        StartCoroutine(GameOver());
    }

    IEnumerator GameOver()
    {
        // The hub copies of AudioManager and endScreenControl destroy themselves when a persistent
        // instance already exists (main menu start, or Restart), so the Inspector references can be dead.
        manager = AudioManager.instance;
        endScreenControl endScreen = endScreenControl.instance != null ? endScreenControl.instance : escntrl;

        sound.StopSoundTrack();

        currentScene = SceneManager.GetActiveScene();

        yield return StartCoroutine(PlayDeathAnimation());

        // endScreenDisplay reads the message in Start, and this coroutine stops when its scene unloads,
        // so everything the game-over scene needs is set before it loads.
        if (endScreen != null)
        {
            endScreen.endMessage = "You went insane.";
        }
        Cursor.visible = true;

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(GameOverScene, LoadSceneMode.Additive);

        while (!asyncLoad.isDone)// Runs this code until the next scene is done loading
        {
            if (manager != null)
            {
                manager.Play("Theme", false);
            }
            Debug.Log("Inside Async Loop");
            yield return null;
        }
        Debug.Log("Outside Async Loop, Current Scene is: " + currentScene.name);
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(GameOverScene));
        SceneManager.UnloadSceneAsync(currentScene);
        Debug.Log("After Unload Scene");
    }

    IEnumerator PlayDeathAnimation()
    {
        deathVP.gameObject.SetActive(true);

        // The player reports prepared a frame before it reports playing, so wait for playback itself to begin.
        while(!deathVP.isPlaying)
        {
            yield return null;
        }

        while (deathVP.isPlaying)
        {
            yield return null;
        }
    }
}
