using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using Spine.Unity;
using DG.Tweening;

public class VictoryPopoupController : PopUpsController
{
    public TextMeshProUGUI levelText;
    public GameObject menuButton;
    public AudioSource popupSource;
    public AudioClip popupSound;

    [Header("Mushrooms")]
    [SerializeField] private SkeletonGraphic mushroomsSkeleton;
    public AudioSource mushroomSource;

    public AudioClip mushroom1Sound;
    public AudioClip mushroom2Sound;
    public AudioClip mushroom3Sound;
    public override void RefreshWindow()
    {
        base.RefreshWindow();
        if (levelText) levelText.text = "Level " + (GameLevelHolder.CurrentLevel + 1).ToString();
        TinySauce.OnGameFinished(true, 0, GameLevelHolder.CurrentLevel + 1);

        StartCoroutine(WaitCanvasAppear());
    }

    public void Next_Click()
    {

        GameLevelHolder.CurrentLevel++;
        SceneManager.LoadScene("GamePlayScene");


    }


    public void PlaySound(AudioClip clip,AudioSource source)
    {
        if (source && clip)
        {
            source.PlayOneShot(clip);
        }
    }
    
    IEnumerator WaitCanvasAppear()
    {
        yield return new WaitForSeconds(.5f);
        PlaySound(popupSound,popupSource);
        yield return new WaitForSeconds(1f);
        
        mushroomsSkeleton.AnimationState.SetAnimation(0, "start", false);
        mushroomsSkeleton.timeScale = 1;

        yield return new WaitForSeconds(0.1f);

        PlaySound(mushroom1Sound,mushroomSource);
        yield return new WaitForSeconds(0.4f);
        PlaySound(mushroom2Sound, mushroomSource);
        yield return new WaitForSeconds(0.4f);

        PlaySound(mushroom3Sound, mushroomSource);
        yield return new WaitForSeconds(0.2f);

        mushroomsSkeleton.AnimationState.SetAnimation(0, "action", true);

        menuButton.transform.DOScale(2, 0.3f).SetEase(Ease.OutBounce);


    }
}