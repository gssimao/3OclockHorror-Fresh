using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RecipieHolder : MonoBehaviour
{
    [SerializeField] ContainerItems containerItems;
    [SerializeField] List<CraftingRecipe> Recipies;
    bool benchOpen;

    private void OnEnable()
    {
        CallCraftDelegate.Craft += Craft;
        ContainerItems.ShowUiSlotItems += OnContainerShown;
        HideContainerItems.HideItems += OnContainerHidden;
    }
    private void OnDisable()
    {
        CallCraftDelegate.Craft -= Craft;
        ContainerItems.ShowUiSlotItems -= OnContainerShown;
        HideContainerItems.HideItems -= OnContainerHidden;
        benchOpen = false;
    }

    void OnContainerShown(List<Item> itemList, int containerId)
    {
        // Both benches share ID 0, so match the list instance of the bench that just opened.
        benchOpen = containerItems != null && itemList == containerItems.ContainerItemList;
    }

    void OnContainerHidden()
    {
        benchOpen = false;
    }

    public void Craft()
    {
        if (!benchOpen)
            return;

        foreach(CraftingRecipe recipe in Recipies)
        {           
            recipe.Craft(containerItems);
        }
    }
}
