using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GuiBoosterHelper : MonoBehaviour
{
    public TextMeshProUGUI boosterCounter;
    public Image boosterImage;
    public string description;

    public Booster booster { get; private set; }
    public BoosterFunction boosterFunc;
    

    #region regular
    private IEnumerator Start()
    {
        while (booster == null) yield return new WaitForEndOfFrame();
        if (booster != null)
        {
            booster.ChangeCountEvent += ChangeCountEventHandler;
            //booster.ActivateEvent += ShowActive;
        }
        Refresh();

        if (PlayerPrefs.GetInt("hasFreeBoosterGiven") != 1)
        {
            booster.AddCount(1);
            yield return new WaitForSeconds(0.1f);
            PlayerPrefs.SetInt("hasFreeBoosterGiven", 1);
        }
    }

    public void UseOrOpenPopup()
    {
        if (booster.Count >0)
        {
            booster.AddCount(-1);
            boosterFunc.ApplyBooster();
        }
        else
        {
            GuiController.Instance.ShowPopUpByDescription(description);

        }
    }

    private void OnDestroy()
    {
       // if (gameObject) SimpleTween.Cancel(gameObject, true);
        if (booster != null)
        {
            booster.ChangeCountEvent -= ChangeCountEventHandler;
           // booster.ActivateEvent -= ShowActive;
        }
    }
    #endregion regular

    /// <summary>
    /// Refresh booster count and booster visibilty
    /// </summary>
    private void Refresh()
    {
        if (booster != null)
        {
            if (boosterCounter) {
                if (booster.Count<=0)
                {
                    boosterCounter.text = "+";
                }
                else
                {
                    boosterCounter.text = booster.Count.ToString();

                }
            };
        }
    }
   

    public void SetBooster(Booster _booster)
    {
        booster = _booster;
    }

    #region handlers
    private void ChangeCountEventHandler(int count)
    {
        Refresh();
    }
    #endregion handlers
}

