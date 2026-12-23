using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Recipe", menuName = "Inventory/Recipe", order = 2)]
public class CraftingRecipe : ScriptableObject
{
    public List<Item> Pieces;
    public Item result;
    //public GameObject myButton;
    //public int minItems;
    //public bool notPuzzle;

    public bool CanCraft(ContainerItems container) // check if all items needed are available to craft
    {
        if (!container)
        {
            Debug.LogError("CraftingRecipe.CanCraft: container is null (" + name + ")");
            return false;
        }
        return container.ContainsItem(Pieces);// checking all slots of the container for the item returns true if found
    }

    public void Craft(ContainerItems container)
    {
        if (!result)
            return;
        if (!CanCraft(container))
            return;
        //check all items in ContainerItems script
        //remove items from container
        //send item to container
        foreach (Item item in Pieces)
        {
            container.RemoveItem(item);
        }
        container.MendItem(result);
    }
    public void Craft(ContainerItems container, bool puzzleReady)
    {
        Craft(container);
    }
}
