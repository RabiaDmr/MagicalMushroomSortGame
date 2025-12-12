using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPopup : PopUpsController
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider vibrationSlider;

    public AudioSource popupSource;
    public AudioClip popupSound;
    public override void RefreshWindow()
    {
        base.RefreshWindow();
        UpdateUI();
        musicSlider.onValueChanged.AddListener( ToogleMusic);
        vibrationSlider.onValueChanged.AddListener(ToogleVibration);

    }
    private void UpdateUI()
    {
        if (PlayerPrefs.GetInt(PlayerPrefKeys.Music,1)==0)
        {
            musicSlider.value = 0;
        }
        else
        {
            musicSlider.value = 1;
        }
        if (PlayerPrefs.GetInt(PlayerPrefKeys.Vibration,1) == 0)
        {
            vibrationSlider.value = 0;
        }
        else
        {
            vibrationSlider.value = 1;
        }

    }
    private void ToogleMusic(float sliderValue)
    {
        PlayerPrefs.SetInt(PlayerPrefKeys.Music,(int) sliderValue);
        GameManager.Instance.AdjustMusic();
    }
    private void ToogleVibration(float sliderValue)
    {
        PlayerPrefs.SetInt(PlayerPrefKeys.Vibration, (int)sliderValue);
        GameManager.Instance.AdjustVibration();

    }
    public override void CloseWindow()
    {
        base.CloseWindow();
        //  Destroy(gameObject);
    }


    public void PlaySound()
    {
        if (popupSource && popupSound)
        {
            popupSource.PlayOneShot(popupSound);
        }
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        if (musicSlider) musicSlider.onValueChanged.RemoveAllListeners();
        if (vibrationSlider) vibrationSlider.onValueChanged.RemoveAllListeners();

    }
}
