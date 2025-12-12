using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuiController : Singleton<GuiController>
{
    [SerializeField]
    private List<PopUpsController> popUpPrefabs;

    public PopUpsController ShowPopUpByDescription(string description)
    {
        PopUpsController popup_prefab = GetPopUpPrefabByDescription(description);
        PopUpsController pUp = ShowPopUp(popup_prefab, null, null);
        return pUp;
    }
    public PopUpsController ShowPopUp(PopUpsController popup_prefab, Action openCallBack, Action closeCallBack)
    {
        return ShowPopUp(popup_prefab, transform, openCallBack, closeCallBack);
    }
    protected PopUpsController ShowPopUp(PopUpsController popup_prefab, Transform parent, Action openCallBack, Action closeCallBack)
    {
        if (!popup_prefab) return null;
        PopUpsController pUp = Instantiate(popup_prefab, parent);
        if (pUp)
        {
            //pUp.PopUpInit(
            //    (g) =>
            //    {
            //        PopUpOpenEventHandler(g); openCallBack?.Invoke();
            //    }, (g) =>
            //    {
            //        PopUpCloseEventHandler(g);
            //        closeCallBack?.Invoke();
            //    });
            pUp.ShowWindow();
        }
        return pUp;
    }

    public PopUpsController GetPopUpPrefabByDescription(string description)
    {
        PopUpsController pUP = null;
        if (string.IsNullOrEmpty(description)) return pUP;

        foreach (var item in popUpPrefabs)
        {
            if (item)
            {
                if (string.CompareOrdinal(description, item.description) == 0)
                {
                    return item;
                }
            }
        }

        Debug.Log("Prefab not found : " + description);

        return pUP;
    }

   
}
