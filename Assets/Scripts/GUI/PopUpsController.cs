using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class PopUpsController : MonoBehaviour
{
        public string description;
    public bool playOpen;
    public CanvasGroup popupCanvasG;
    internal void ShowWindow()
    {
        ShowWindow(playOpen);
    }

    internal void ShowWindow(bool playSound)
    {

        RefreshWindow();

    }

    public virtual void RefreshWindow() {

        popupCanvasG.DOFade(1, 0.5f);
    }
    public virtual void CloseWindow()
    {
        gameObject.SetActive(false);
    }
    
    public void OnDisable()
    {
        GameBoard.GMode = GameMode.Play;

    }
    public virtual void OnDestroy()
    {
        GameBoard.GMode = GameMode.Play;

    }

}
