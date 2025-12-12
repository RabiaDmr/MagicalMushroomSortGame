using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using Lofelt.NiceVibrations;

public class GameManager : Singleton<GameManager>
{
    private GameLevelHolder MGLevel => GameLevelHolder.Instance;
    public GuiController MGui => GuiController.Instance;


    private bool canVibrate;
    public bool CanVibrate => canVibrate;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI levelText;


    public AudioMixer masterMixer;
    
    private void Start()
    {
        levelText.text = "LEVEL " +(GameLevelHolder.TopPassedLevel + 2);
        AdjustMusic();
    }
    public void OpenSettings()
    {
        MGui.ShowPopUpByDescription("settings");

    }
    public void Replay()
    {
        SceneManager.LoadScene("GamePlayScene");
    }

    public void AdjustMusic()
    {
        if (PlayerPrefs.GetInt(PlayerPrefKeys.Music,1) ==1 )
        {
            masterMixer.SetFloat("Volume", 0);
        }
        else
        {
            masterMixer.SetFloat("Volume", -80);

        }
    }

    public void AdjustVibration()
    {
        if (PlayerPrefs.GetInt(PlayerPrefKeys.Vibration, 1) == 1)
        {
            canVibrate = true;
        }
        else
        {
            canVibrate = false;

        }
    }

    public void TriggerHaptic(HapticPatterns.PresetType presetType)
    {
        if (!canVibrate)
        {
            return;
        }
        HapticPatterns.PlayPreset(presetType);
    }
}
