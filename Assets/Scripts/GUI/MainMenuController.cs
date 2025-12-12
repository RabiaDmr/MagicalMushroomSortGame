using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    public TextMeshProUGUI playButtonText;
    private GameLevelHolder MGLevel => GameLevelHolder.Instance;

    private void Start()
    {
        playButtonText.text = "PLAY LEVEL " + (GameLevelHolder.TopPassedLevel+2);
    }
    public void OpenLevelScene()
    {
        SceneManager.LoadScene("GamePlayScene");
    }
}
