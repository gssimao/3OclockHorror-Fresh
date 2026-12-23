using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class clockCntrl : MonoBehaviour
{
    float endTime; //Stores the current end time, allows easier modification than tracking and moding systime directly
    public float WatcherTime = 240;
    public float CreepTime = 480;
    public float TrapTime = 1680;
    public PlayerMovement player;
    public SanityManager sanity;
    private float sanityWait = 10;
    public bool stopTime = false;
    public bool stopTutorialNotes = false;
    AudioManager manager;

    [SerializeField]
    public float Clock = 0;
    [SerializeField]
    public float Realtime = 0;

    [SerializeField]
    GameObject minuteHand;

    [SerializeField]
    GameObject hourHand;

    [SerializeField]
    GameObject watcher;

    [SerializeField]
    GameObject creep;

    [SerializeField]
    GameObject TrapCtrl;

    [SerializeField]
    endScreenControl escntrl;

    public WatcherAI watcherAI;

    public bool hourIsPlaying= false;
    public float clipLength;
    public WatchCtrl BrockenWatchSolved;

    public sendMessage Message5pm;
    public sendMessage Message6pm;
    public sendMessage Message7pm;
    public sendMessage Message8pm;
    public sendMessage Message10pm;
    public sendMessage MessageMidnight;
    public sendMessage Message1am;
    public sendMessage Message2am;
    public sendMessage Message3am;
    public sendMessage Message1amNoClock;
    public sendMessage Message2amNoClock;

    bool profane;
    int nextHourIndex;

    struct HourEvent
    {
        public float at;
        public string sound;
        public float clipOffset;
        public int messageKind; // 0 none, 1 tutorial-gated, 2 always, 3 1 AM, 4 2 AM
        public sendMessage message;
    }

    HourEvent[] hourEvents;

    // Start is called before the first frame update 
    void Start()
    {
        endTime = 2400.0f; //set endtime, to however long we want it to run 
        watcher.SetActive(false);
        creep.SetActive(false);
        manager = FindObjectOfType<AudioManager>();
        watcherAI = watcher.GetComponent<WatcherAI>();
        hourEvents = new HourEvent[]
        {
            new HourEvent { at = 0f, sound = "Clock 5", clipOffset = 20f, messageKind = 1, message = Message5pm },
            new HourEvent { at = 240f, sound = "Clock 6", clipOffset = 23f, messageKind = 1, message = Message6pm },
            new HourEvent { at = 480f, sound = "Clock 7", clipOffset = 26f, messageKind = 1, message = Message7pm },
            new HourEvent { at = 720f, sound = "Clock 8", clipOffset = 29f, messageKind = 1, message = Message8pm },
            new HourEvent { at = 960f, sound = "Clock 9", clipOffset = 32f, messageKind = 0, message = null },
            new HourEvent { at = 1200f, sound = "Clock 10", clipOffset = 35f, messageKind = 1, message = Message10pm },
            new HourEvent { at = 1440f, sound = "Clock 11", clipOffset = 38f, messageKind = 0, message = null },
            new HourEvent { at = 1680f, sound = "Clock 12", clipOffset = 40f, messageKind = 2, message = MessageMidnight },
            new HourEvent { at = 1920f, sound = "Clock 1", clipOffset = 8f, messageKind = 3, message = null },
            new HourEvent { at = 2160f, sound = "Clock 2", clipOffset = 11f, messageKind = 4, message = null },
            new HourEvent { at = 2400f, sound = "Clock 3", clipOffset = 14f, messageKind = 2, message = Message3am },
        };
        nextHourIndex = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if(!stopTime)
        {
            Realtime += Time.deltaTime;
        }
        if (player.myRoom != null && player.myRoom.getName() != "Outside")
        {
            if (!stopTime)
            {
                if (!profane)
                    Clock += Time.deltaTime;
                else
                    Clock += (Time.deltaTime / 2);
            }

            if (Clock >= endTime) //Check if sys time is beyond end time, if so decrease sanity
            {
                sanityWait -= Time.deltaTime;
                if (sanityWait <= 0)
                {
                    sanity.ChangeSanity(-20);
                    sanityWait = 10f;
                }
            }
            else
            {
                hourHand.GetComponent<RectTransform>().Rotate(0f, 0f, ((-0.25f * Time.deltaTime)/2));
                minuteHand.GetComponent<RectTransform>().Rotate(0f, 0f, ((-3f * Time.deltaTime)/2));
            }
            /*if(sanity.sanityValue <= 0) //Check if the player has any sanity, if not end the game
            {
                SceneManager.LoadScene(2); //Load the Game Over scene
                escntrl.endMessage = "You ran out of time.";
                Cursor.visible = true;
            }*/

            //Check for events
            if (Clock >= WatcherTime)
            {
                watcher.SetActive(true);
            }
            else if(watcherAI.WatcherHallway)
            {
                watcher.SetActive(true);
            }
            else
            {
                watcher.SetActive(false);
            }

            if (Clock >= CreepTime)
            {
                creep.SetActive(true);
            }
            else
            {
                creep.SetActive(false);
            }

            if (Clock >= TrapTime)
            {
                TrapCtrl.SetActive(true);
            }
            else
            {
                TrapCtrl.SetActive(false);
            }

            TryPlayDueHours();
        }
    }

    void TryPlayDueHours()
    {
        if (hourEvents == null)
            return;

        if (hourIsPlaying && Clock > clipLength - 2)
            hourIsPlaying = false;

        if (hourIsPlaying || manager == null)
            return;

        if (nextHourIndex >= hourEvents.Length)
            return;

        if (Clock < hourEvents[nextHourIndex].at)
            return;

        HourEvent hour = hourEvents[nextHourIndex];
        hourIsPlaying = true;
        manager.Play(hour.sound, false);
        clipLength = hour.clipOffset + Clock;
        PlayHourMessage(hour);
        nextHourIndex++;
    }

    void PlayHourMessage(HourEvent hour)
    {
        if (hour.messageKind == 1)
        {
            if (!stopTutorialNotes && hour.message != null)
                hour.message.TriggerMessage();
        }
        else if (hour.messageKind == 2)
        {
            if (hour.message != null)
                hour.message.TriggerMessage();
        }
        else if (hour.messageKind == 3)
        {
            if (BrockenWatchSolved != null && BrockenWatchSolved.solved)
                Message1am.TriggerMessage();
            else if (Message1amNoClock != null)
                Message1amNoClock.TriggerMessage();
        }
        else if (hour.messageKind == 4)
        {
            if (BrockenWatchSolved != null && BrockenWatchSolved.solved)
                Message2am.TriggerMessage();
            else if (Message2amNoClock != null)
                Message2amNoClock.TriggerMessage();
        }
    }

    public void adjustTime(float tta) //Takes time to adjust by, adjusts time by that amount - likely only neg values but takes either or
    {
        hourHand.GetComponent<RectTransform>().Rotate(0f, 0f, (-0.25f * (tta/2)));
        minuteHand.GetComponent<RectTransform>().Rotate(0f, 0f, (-3f * (tta/2)));
        Clock += tta;
    }

    public void activateProfane()
    {
        profane = true;
        WatcherTime = Clock;
        CreepTime = Clock;
        TrapTime = Clock;
    }
    public float Gettime()
    {
        return Realtime;
    }
    public void StopTime(bool state)
    {
        stopTime = state;
    }
    public void ResumeTime()
    {
        stopTime = false;
    }
    public void StopTutorialNotes(bool state)
    {
        stopTutorialNotes = state;
    }
}
