using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using System;
using Unity.VisualScripting;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class GameConstructor : MonoBehaviour
{
#if UNITY_EDITOR
    #region temp vars
    private GameBoard MBoard { get { return GameBoard.Instance; } }
    private GameConstructSet GCSet { get { return GameConstructSet.Instance; } }
    private LevelConstructSet LCSet { get { return GCSet.GetLevelConstructSet(GameLevelHolder.CurrentLevel); } }
    private GameObjectsSet GOSet { get { return GCSet.GOSet; } }


    #endregion temp vars

    #region game construct
    [Space(8, order = 0)]
    [Header("Game construct", order = 0)]
    [SerializeField]
    private Button levelButtonPrefab;
    [SerializeField]
    private Button smallButtonPrefab;
    [SerializeField]
    private GameObject constructPanel;
    [SerializeField]
    private Button openConstructButton;
    [SerializeField]
    private RectTransform LevelButtonsParent;
    [SerializeField]
    private TMP_InputField LevelInputField;
    [SerializeField]
    private ScrollRect AddLevelButtonsContainer;
    [SerializeField]
    private Button newAddButton;
    [SerializeField]
    private Button removeAddButton;

    [Header("CircleDataSliders")]
    [SerializeField] private Slider _circleCountSlider; // İsimler netleştirildi
    [SerializeField] private Slider _rayCountSlider;      // İsimler netleştirildi
    [SerializeField] private Slider _gridSizeSlider;
    [SerializeField] private Slider _firstCircleRatioSlider;

    #endregion game construct


    [SerializeField]
    private IncDecInputPanel IncDecObjectPanelPrefab;

   

    [SerializeField]
    private TextMeshProUGUI editModeText;

    private string levelConstructSetSubFolder = "LevelConstructSets";  //resource folders
    private string pathToSets = "Assets/Resources/";

    public void InitStart()
    {
        if (GameBoard.GMode == GameMode.Edit)
        {
            if (!MBoard) return;

            Debug.Log("gc init");
            if (!GCSet)
            {
                Debug.Log("Game construct set not found!!!");
                return;
            }
        }

        if (editModeText) editModeText.text = "EDIT MODE" + '\n' + "Level " + (GameLevelHolder.CurrentLevel + 1) + '\n' + LCSet.name;
        AddCircleSliderListeners();

        ShowLevelData();
        CreateLevelButtons();
        ShowConstructMenu(true);
    }

    #region construct menu
    bool openedConstr = false;


    public void OpenConstructPanel()
    {
        SetConstructControlActivity(false);
        constructPanel.SetActive(true);

        RectTransform rt = constructPanel.GetComponent<RectTransform>();//Debug.Log(rt.offsetMin + " : " + rt.offsetMax);
        float startX = (!openedConstr) ? 0 : 1f;
        float endX = (!openedConstr) ? 1f : 0;



        DOTween.To(() => startX, val => rt.transform.localScale = new Vector3(val, 1, 1), endX, 0.2f)
    .SetEase(Ease.InCubic)
    .OnComplete(() =>
    {
        SetConstructControlActivity(true);
        openedConstr = !openedConstr;
    }
    );


    }

    private void SetConstructControlActivity(bool activity)
    {
        Button[] buttons = constructPanel.GetComponentsInChildren<Button>();
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = activity;
        }
    }

    private void ShowConstructMenu(bool show)
    {
        constructPanel.SetActive(show);
        openConstructButton.gameObject.SetActive(show);
    }

    int scrollPosition = 0;
    public void CreateLevelButtons()
    {
        GCSet.Clean();

        int count = 5;
        int currLevel = GameLevelHolder.CurrentLevel;
        int minLevel = Mathf.Max(currLevel - count / 2, 0);
        RebuilLeveldButtonsPanel(minLevel, count);
        UpdateLevelInputField();
    }

    public void RemoveLevel()
    {
        Debug.Log("Click on Button <Remove level...> ");
        if (GCSet.LevelCount < 2)
        {
            Debug.Log("Can't remove the last level> ");
            return;
        }
        GCSet.RemoveLevel(GameLevelHolder.CurrentLevel);
        CreateLevelButtons();
        GameLevelHolder.CurrentLevel = (GameLevelHolder.CurrentLevel <= GCSet.LevelCount - 1) ? GameLevelHolder.CurrentLevel : GameLevelHolder.CurrentLevel - 1;
        ShowLevelData();
        UpdateLevelInputField();
    }

    public void InsertBefore()
    {
        Debug.Log("Click on Button <Insert level before...> ");
        LevelConstructSet lcs = ScriptableObjectUtility.CreateResourceAsset<LevelConstructSet>(pathToSets, levelConstructSetSubFolder, "", " " + 1.ToString());
        GCSet.InsertBeforeLevel(GameLevelHolder.CurrentLevel, lcs);
        CreateLevelButtons();
        ShowLevelData();
    }

    public void InsertAfter()
    {
        Debug.Log("Click on Button <Insert level after...> ");
        LevelConstructSet lcs = ScriptableObjectUtility.CreateResourceAsset<LevelConstructSet>(pathToSets, levelConstructSetSubFolder, "", " " + 1.ToString());
        GCSet.InsertAfterLevel(GameLevelHolder.CurrentLevel, lcs);
        CreateLevelButtons();
        GameLevelHolder.CurrentLevel += 1;
        ShowLevelData();
        UpdateLevelInputField();
    }

    private void LevelButtonsRefresh()
    {
        Action<Button, bool> selectButton = (b, select) =>
        {
            b.GetComponent<Image>().color = (select) ? new Color(0.5f, 0.5f, 0.5f, 1) : new Color(1, 1, 1, 1);
        };

        Button[] levelButtons = LevelButtonsParent.gameObject.GetComponentsInChildren<Button>();
        for (int i = 0; i < levelButtons.Length; i++)
        {
            DataComponent description = levelButtons[i].GetOrAddComponent<DataComponent>();
            selectButton(levelButtons[i], (description.intValue == GameLevelHolder.CurrentLevel));
        }
    }


    public void ScrollLevelButtons(bool left)
    {
        int count = 5;
        if (!left)
        {
            if (scrollPosition + count < GCSet.levelSets.Count) scrollPosition++;
            else return;
        }
        else
        {
            if (scrollPosition > 0) scrollPosition--;
            else return;
        }

        int minLevel = Mathf.Max(scrollPosition, 0);
        RebuilLeveldButtonsPanel(minLevel, count);
    }

    /// <summary>
    /// parse input field
    /// </summary>
    /// <param name="val"></param>
    public void GotoLevel(string val)
    {
        int res;
        bool good = int.TryParse(val, out res);
        if (good)
        {
            res--;
            GameLevelHolder.CurrentLevel = Mathf.Clamp(res, 0, GCSet.levelSets.Count - 1);
            // MBoard.ShowGrid(MBoard.MainGrid, 0, null);
           // CloseOpenedPanels();
            ShowLevelData();

            int count = 5;
            int currLevel = GameLevelHolder.CurrentLevel;
            int minLevel = Mathf.Max(currLevel - count / 2, 0);
            RebuilLeveldButtonsPanel(minLevel, count);
            UpdateLevelInputField();
        }
    }

    private void RebuilLeveldButtonsPanel(int minLevel, int count)
    {
        Transform parent = LevelButtonsParent.transform;
        DestroyGOInChildrenWithComponent<Button>(parent);
        int maxLevel = minLevel;

        for (int i = minLevel; i < minLevel + count; i++)
        {
            if (i < GCSet.levelSets.Count) maxLevel = i;
        }

        for (int i = maxLevel; i > maxLevel - count; i--)
        {
            if (i >= 0) minLevel = i;
        }
        scrollPosition = minLevel;

        for (int i = minLevel; i <= maxLevel; i++)
        {
            int level = i + 1;
            Button button = CreateButton(levelButtonPrefab, parent, "" + level.ToString(), () =>
            {
                GameLevelHolder.CurrentLevel = level - 1;
               // CloseOpenedPanels();
                ShowLevelData();
                UpdateLevelInputField();
            });
            DataComponent description = button.GetOrAddComponent<DataComponent>();
            description.intValue = i;
        }

        LevelButtonsRefresh();
    }

    private void UpdateLevelInputField()
    {
        if (LevelInputField) LevelInputField.text = (GameLevelHolder.CurrentLevel + 1).ToString();
    }

   
    #endregion construct menus
    
    private void ShowLevelData(bool rebuild = false)
    {
        GCSet.Clean();
        

        LevelButtonsRefresh();
        if (editModeText) editModeText.text = "EDIT MODE" + '\n' + "Level " + (GameLevelHolder.CurrentLevel + 1) + '\n' + LCSet.name;

        SetCircleSlidersValue();
        MBoard.SetObstacles();

        if (rebuild)
        {
            RebuildGrid();
        }
        MBoard.SetOrders();


    }
    #region utils
    private void DestroyGOInChildrenWithComponent<T>(Transform parent) where T : Component
    {
        if (!parent) return;
        T[] existComp = parent.GetComponentsInChildren<T>();
        for (int i = 0; i < existComp.Length; i++)
        {
            if (parent.gameObject != existComp[i].gameObject) DestroyImmediate(existComp[i].gameObject);
        }
    }

    private Button CreateButton(Button prefab, Transform parent, Sprite sprite, System.Action listener)
    {
        Button button = CreateButton(prefab, parent, listener);
        button.GetComponent<Image>().sprite = sprite;
        return button;
    }

    private Button CreateButton(Button prefab, Transform parent, System.Action listener)
    {
        Button button = Instantiate(prefab, Vector3.zero, Quaternion.identity);
        button.transform.SetParent(parent);
        button.transform.localScale = new Vector3(1, 1, 1);
        button.onClick.RemoveAllListeners();

        if (listener != null) button.onClick.AddListener(() =>
        {
            listener();
        });

        return button;
    }

    private Button CreateButton(Button prefab, Transform parent, Sprite sprite, string text, System.Action listener)
    {
        Button button = CreateButton(prefab, parent, sprite, listener);
        TextMeshProUGUI t = button.GetComponentInChildren<TextMeshProUGUI>();
        if (t && text != null) t.text = text;
        return button;
    }

    private Button CreateButton(Button prefab, Transform parent, string text, System.Action listener)
    {
        Button button = CreateButton(prefab, parent, listener);
        TextMeshProUGUI t = button.GetComponentInChildren<TextMeshProUGUI>();
        if (t && text != null) t.text = text;
        return button;
    }
    #endregion utils

    #region OrderObjectContainer

    [SerializeField] private PanelContainerController orderObjectsPanel;
    public void OpenOrderObjectsPanel()
    {
        Debug.Log("open mission click");


        ScrollPanelController sRC = orderObjectsPanel.ScrollPanel;
        if (sRC) // 
        {
            sRC.CloseScrollPanel(true, null);
        }
        else
        {
            CloseOpenedPanels();
            //instantiate ScrollRectController
            sRC = orderObjectsPanel.InstantiateScrollPanel();
            sRC.textCaption.text = "Order Objects panel";


            IncDecInputPanel movesPanel = null;

            

          

            //create object targets
            foreach (var item in GCSet.GOSet.OrderDatas)
            {
                int id = item.orderPlant.plantID;
                bool show = true;

                

                if (show)
                {
                    IncDecInputPanel iP = IncDecInputPanel.Create(sRC.scrollContent, IncDecObjectPanelPrefab, "", LCSet.GetOrderCount(item).ToString(),
                    false,
                    () => { LCSet.AddOrder(item); ShowLevelData(true); },
                    () => { LCSet.RemoveOrder(item); ShowLevelData(true); },
                    (val) => {  },
                    null,
                    () => { return LCSet.GetOrderCount(item).ToString(); }, // grid.GetObjectsCountByID(id).ToString()); },
                    item.orderPlant.plantSprite);
                    if (iP.objectButton) iP.objectButton.onClick.AddListener(() => { iP.SetObjectButtonText(""); });
                }
            }

            sRC.OpenScrollPanel(null);
        }
    }


    #endregion OrderObjectContainer

    private void CloseOpenedPanels()
    {
        ScrollPanelController[] sRCs = GetComponentsInChildren<ScrollPanelController>();
        foreach (var item in sRCs)
        {
            item.CloseScrollPanel(true, null);
        }
    }

    #region CircleDataSliders

    private void AddCircleSliderListeners()
    {
        _circleCountSlider.onValueChanged.AddListener(SetCircleCount);
        _rayCountSlider.onValueChanged.AddListener(SetRayCount);
        _gridSizeSlider.onValueChanged.AddListener(SetGridSize);
        _firstCircleRatioSlider.onValueChanged.AddListener(SetFirstCircleRatio);
    }
    private void SetCircleCount(float _circleCount)
    {
        LCSet.SetCircleCount(_circleCount);
        RebuildGrid();


    }
    private void SetRayCount(float _rayCount)
    {
        LCSet.SetRayCount(_rayCount);
        RebuildGrid();




    }
    private void SetGridSize(float _gridSize)
    {
        LCSet.SetGridSize(_gridSize);
        RebuildGrid();


    }
    private void SetFirstCircleRatio(float _firstCircleRatio)
    {
        LCSet.SetFirstCircleRatio(_firstCircleRatio);
        RebuildGrid();

    }
    private void RebuildGrid()
    {
        MBoard.CircularGrid.OnSettingsChanged();
       // MBoard.CircularGrid.OnGridReady(LCSet.levelOrders);
    }
    private void SetCircleSlidersValue()
    {
        _circleCountSlider.value = LCSet.circleData.circleCount;
        _rayCountSlider.value = LCSet.circleData.rayCount;
        _gridSizeSlider.value = LCSet.circleData.gridSize;
        _firstCircleRatioSlider.value = LCSet.circleData.firstCircleRatio;
    }
    


    #endregion CircleDataSliders
    private void OnDestroy()
    {
        if (_circleCountSlider) _circleCountSlider.onValueChanged.RemoveAllListeners();
        if (_rayCountSlider) _rayCountSlider.onValueChanged.RemoveAllListeners();
        if (_gridSizeSlider) _gridSizeSlider.onValueChanged.RemoveAllListeners();
        if (_firstCircleRatioSlider) _firstCircleRatioSlider.onValueChanged.RemoveAllListeners();


    }
#endif

}
