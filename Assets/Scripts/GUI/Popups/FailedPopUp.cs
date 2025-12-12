using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class FailedPopUp : PopUpsController
{
    public TextMeshProUGUI levelText;
    [SerializeField] private Transform skull;
    public GameObject menuButton;

    public AudioSource popupSource;
    public AudioClip popupSound;
    public override void RefreshWindow()
    {
        base.RefreshWindow();
        if (levelText) levelText.text = "Level " + (GameLevelHolder.CurrentLevel + 1).ToString();
        TinySauce.OnGameFinished(false, 0, GameLevelHolder.CurrentLevel + 1);
        StartCoroutine(WaitCanvasAppear());

    }

    public void Next_Click()
    {

        SceneManager.LoadScene("GamePlayScene");


    }

    public void PlaySound()
    {
        if (popupSource && popupSound)
        {
            popupSource.PlayOneShot(popupSound);
        }
    }
    IEnumerator WaitCanvasAppear()
    {
        yield return new WaitForSeconds(.5f);
        PlaySound();
        skull.DOScale(8.5f, 0.5f).SetEase(Ease.OutBounce);
        yield return new WaitForSeconds(0.5f);
        skull.DOScale(5.5f, 0.3f);
        yield return new WaitForSeconds(0.3f);

        menuButton.transform.DOScale(2, 0.3f).SetEase(Ease.OutBounce);


    }
}
