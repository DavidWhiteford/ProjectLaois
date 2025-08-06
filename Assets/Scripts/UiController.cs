using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UiController : MonoBehaviour
{
    public CraftingManager craftingManager;

    // Update is called once per frame
    void Update()
    {
        CheckUiInput();
    }

    private void CheckUiInput()
    {
        if(Input.GetKeyDown(KeyCode.Tab))
        {
            craftingManager.SetActivateCraftingMenu(true);
        }
    }
}
