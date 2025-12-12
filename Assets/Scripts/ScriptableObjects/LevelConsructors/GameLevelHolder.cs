using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "ScriptableObjects/GameLevelHolder")]
public class GameLevelHolder : SingletonScriptableObject<GameLevelHolder>
{
    #region keys
    [SerializeField]
    private string currentLevelKey = PlayerPrefKeys.CurrentLevel;
    private string lastLevel = PlayerPrefKeys.LastLevel;
    #endregion keys

    #region temp vars
    private static bool loaded = false;
    private static int _count;
    private static List<int> levelsStars;  // temporary array for store levels stars
    #endregion temp vars

    public static int TopPassedLevel
    {
        get
        { if (!loaded) Instance.Load(); return _count; }
        private set { _count = value; }
    }

    public static int CurrentLevel;

    public UnityEvent<int> ChangePassedEvent;
    public UnityEvent<int> LoadEvent;
    public UnityEvent<int> PassLevelEvent;
    public UnityEvent<int> StartLevelEvent;

    private void Awake()
    {
        Load();
        Debug.LogWarning("Awake: " + this + " ;top passed level: " + TopPassedLevel);
       
        CurrentLevel = PlayerPrefs.GetInt(currentLevelKey);
    }

    public void Load()
    {
        loaded = true;
        //TopPassedLevel = PlayerPrefs.GetInt(saveKey, -1);
        //TopPassedLevel = PlayerPrefs.GetInt("lastLevel");
        if (!PlayerPrefs.HasKey(lastLevel))
        {
            TopPassedLevel = PlayerPrefs.GetInt(lastLevel,-1);
        }
        else
        {
            TopPassedLevel = PlayerPrefs.GetInt(lastLevel);
        }

        LoadEvent?.Invoke(TopPassedLevel);
    }

    public void Save()
    {
        // save top passed level
        PlayerPrefs.SetInt(currentLevelKey, TopPassedLevel+1);
    }

    public void SetDefaultData()
    {
        TopPassedLevel = -1;
        PlayerPrefs.DeleteKey(currentLevelKey);
        ChangePassedEvent?.Invoke(TopPassedLevel);
    }

    public void PassLevel()
    {
        if (CurrentLevel > TopPassedLevel)
        {
            TopPassedLevel = CurrentLevel;
            PlayerPrefs.SetInt(lastLevel, TopPassedLevel);

            ChangePassedEvent?.Invoke(TopPassedLevel);
            Debug.LogWarning("Awake: " + this + " ;top passed level: " + TopPassedLevel);
        }

        Save();
        PassLevelEvent?.Invoke(CurrentLevel);
    }

    public static void StartLevel()
    {
        if (Instance) Instance.StartLevelEvent?.Invoke(CurrentLevel);
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(GameLevelHolder))]
public class GameLevelHolderEditor : Editor
{
    private bool test = true;
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();
        EditorGUILayout.Space();
        GameLevelHolder tH = (GameLevelHolder)target;
        EditorGUILayout.LabelField("Top passed level: " + GameLevelHolder.TopPassedLevel);

        #region test
        if (test = EditorGUILayout.Foldout(test, "Test"))
        {
            EditorGUILayout.BeginHorizontal("box");
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal("box");
            if (GUILayout.Button("Reset to default"))
            {
                tH.SetDefaultData();
            }

            if (GUILayout.Button("Log"))
            {
                Debug.Log("Top passed level: " + GameLevelHolder.TopPassedLevel);

            }

            if (GUILayout.Button("Load data"))
            {
                tH.Load();
            }
            EditorGUILayout.EndHorizontal();
        }
        #endregion test
    }
}
#endif
