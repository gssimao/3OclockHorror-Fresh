using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class endScreenControl : MonoBehaviour
{
    public static endScreenControl instance;
    public string endMessage;
    public int endingCondition = 0;
    public float Finaltime = 0;
    public GameObject Player;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    // Restart and return-to-menu must drop the surviving controller so the next hub
    // creates a fresh one before other scripts' Awake lookups run.
    public static void ReleasePersistent()
    {
        if (instance == null)
        {
            return;
        }

        GameObject go = instance.gameObject;
        instance = null;
        DestroyImmediate(go);
    }

    public void TriggerEnding(int condition)
    {
        if (Player == null)
        {
            Player = GameObject.Find("Player2");
        }
        endingCondition = condition;
        Finaltime = Player.GetComponent<clockCntrl>().Gettime();
        SceneManager.LoadScene("Ending");
    }

    public void PassEndingTime(float time) 
    {
        Finaltime = time;
    }
}
