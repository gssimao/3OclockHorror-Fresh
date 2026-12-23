using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WatchCtrl : MonoBehaviour
{
    [SerializeField]
    public clockCntrl Clock;
    [SerializeField]
    GameObject invCanv;
    public Inventory inv;
    public Inventory workbench;
    public Item Gear1;
    public Item Gear2;
    public Item Gear3;
    public AnswerCheckPocketWatch pwcheck;
    public bool solved;
    public bool disabled;

    public sendMessage MessageBreakClock;

    GameObject clockPuzzleButton;

    // Start is called before the first frame update
    void Start()
    {
        disabled = false;
        solved = false;
        clockPuzzleButton = FindSceneObject("Clock Puzzle");
        SetClockPuzzleButtonVisible(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Clock.Clock >= 1680 && !solved && !disabled)
        {
            this.transform.GetChild(0).gameObject.SetActive(false);
            disabled = true;
            SetClockPuzzleButtonVisible(true);
            int c = inv.Count();
            Debug.Log("c = " + c);
            if (c < 3)
            {
                inv.AddItem(Gear1);
                inv.AddItem(Gear2);
                inv.AddItem(Gear3);
                Debug.Log("Items added to player");
            }
            else
            {
                workbench.AddStartingItem(Gear1);
                workbench.AddStartingItem(Gear2);
                workbench.AddStartingItem(Gear3);
                Debug.Log("Items added to workbench");
            }
        }
        if (Clock.Clock > 1680 && pwcheck.solved == true)
        {
            this.transform.GetChild(0).gameObject.SetActive(true);
            solved = true;
            disabled = false;
        }

        // Journal Character Panel starts inactive, so ButtonConttl.Start may run
        // after midnight. Keep the opener in step with the broken-watch window.
        if (!solved && Clock.Clock >= 1680)
            SetClockPuzzleButtonVisible(true);
        else if (Clock.Clock < 1680)
            SetClockPuzzleButtonVisible(false);
    }

    void SetClockPuzzleButtonVisible(bool visible)
    {
        if (clockPuzzleButton == null)
            clockPuzzleButton = FindSceneObject("Clock Puzzle");
        if (clockPuzzleButton != null && clockPuzzleButton.activeSelf != visible)
            clockPuzzleButton.SetActive(visible);
    }

    static GameObject FindSceneObject(string objectName)
    {
        Transform[] transforms = Resources.FindObjectsOfTypeAll<Transform>();
        for (int i = 0; i < transforms.Length; i++)
        {
            Transform t = transforms[i];
            if (t == null || t.name != objectName)
                continue;
            GameObject go = t.gameObject;
            if (go.scene.IsValid() && go.hideFlags == HideFlags.None)
                return go;
        }
        return null;
    }
}
