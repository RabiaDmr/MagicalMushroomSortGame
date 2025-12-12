using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BoosterPurchasePopUpController : PopUpsController
{
    [SerializeField]
    private Booster booster;
    [SerializeField]
    private int count = 1;
    [SerializeField]
    private int price = 0;

    [SerializeField]
    private UnityEvent CompleteEvent;
    [SerializeField]
    private UnityEvent FailedEvent;

    private GuiController MGui => GuiController.Instance;

    private GameLevelHolder MGLevel => GameLevelHolder.Instance;

    public GameObject videoPanel;

    public GameObject mainParent;


    private void Awake()
    {
       // videoPanel = GameObject.Find("videoPanel");
      
    }



    public void Purchase()
    {
        //if (GameLevelHolder.CurrentLevel > -2) //3
        //{
        //    Debug.Log("Reklam penceresi aç");
        //    //videoPanel.GetComponent<VideoController>().PlayVideo(this.gameObject);
        //    //videoPanel.GetComponent<VideoController>().reklamGettingReadyPanel.SetActive(true);
        //}
        //else
        //{
            //if (CoinsHolder.Count >= price)
            //{
                if (booster)
                {
                    booster.AddCount(count);
                    //CoinsHolder.Add(-price);
                    CompleteEvent?.Invoke();
                    gameObject.SetActive(false);
                }
                else
                {
                    FailedEvent?.Invoke();
                }
            //}
            //else
            //{
            //    FailedEvent?.Invoke();
            //}
        //}
    }

    //public void PurchaseDone()
    //{
    //    if (CoinsHolder.Count >= price)
    //    {
    //        if (booster)
    //        {
    //            booster.AddCount(count);
    //            CoinsHolder.Add(-price);
    //            CompleteEvent?.Invoke();
    //            mainParent.SetActive(false);
    //        }
    //        else
    //        {
    //            FailedEvent?.Invoke();
    //        }
    //    }
    //    else
    //    {
    //        FailedEvent?.Invoke();
    //    }

    //}

}
