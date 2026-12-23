using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonConttl : MonoBehaviour
{
    public CraftingRecipe myRecipie;
    // Start is called before the first frame update
    void Start()
    {
        //myRecipie.myButton = this.gameObject;
        // Clock Puzzle stays under WatchCtrl: hidden until midnight, then shown.
        // Coin and Photo journal buttons are leftovers and stay hidden.
        if (gameObject.name == "Clock Puzzle")
            return;
        this.gameObject.SetActive(false);
    }
}
