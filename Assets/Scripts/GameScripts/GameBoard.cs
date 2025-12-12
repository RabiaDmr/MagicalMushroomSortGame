using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameBoard : MonoBehaviour
{
    public static GameMode GMode = GameMode.Play; // Play or Edit
    

    #region sets
    private GameConstructSet GCSet { get { return GameConstructSet.Instance; } }
    private LevelConstructSet LCSet { get { return GCSet.GetLevelConstructSet(GameLevelHolder.CurrentLevel); } }
    private GameObjectsSet GOSet { get { return GCSet.GOSet; } }
    private GameLevelHolder MGLevel => GameLevelHolder.Instance;

    public WinController WinContr { get { return winController; } }
    public GuiController MGui => GuiController.Instance;

    #endregion sets

    public GameConstructor gConstructor;
    [SerializeField]
    private WinController winController;
    private CircularGrid MGrid { get { return CircularGrid.Instance; } }
    public CircularGrid CircularGrid => MGrid;

    #region Boosters
    public GuiBoosterHelper[] boosterHelpers;
    #endregion Boosters


    
    #region Features
    public Transform obstacleParent;

    #endregion Features
    public static GameBoard Instance { get; private set; }

    private void Awake()
    {
        if (Instance) Destroy(gameObject);
        else
        {
            Instance = this;
        }
#if UNITY_EDITOR
        if (GCSet && GCSet.testMode) GameLevelHolder.CurrentLevel = Mathf.Abs(GCSet.testLevel);
#endif
    }

    private void Start()
    {
        #region game sets 
        if (!GCSet)
        {
           
            Debug.Log("Game construct set not found!!!");
            return;
        }

        if (!LCSet)
        {
            Debug.Log("Level construct set not found!!! - " + GameLevelHolder.CurrentLevel);
            return;
        }


        #endregion game sets

        if (GMode == GameMode.Edit)
        {
#if UNITY_EDITOR
            Debug.Log("start edit mode");
            //foreach (var item in GOSet.TargetObjects) // add all possible targets
            //{
            //    Targets[item.TargetGroupID] = new TargetData(item.TargetGroupID, FullLevelMission.GetTargetCount(item.TargetGroupID));
            //}

            if (gConstructor)
            {
                gConstructor.gameObject.SetActive(true);
                gConstructor.InitStart();
            }
            //foreach (var item in GOSet.BoosterObjects)
            //{
            //    // if (item.Use) item.ChangeUse();
            //}
#endif
        }
        else if (GMode == GameMode.Play)
        {
            Debug.Log("start play mode");

            if (gConstructor) DestroyImmediate(gConstructor.gameObject);

          GameLevelHolder.CurrentLevel = PlayerPrefs.GetInt(PlayerPrefKeys.CurrentLevel);

            WinContr.LevelWinEvent += () =>
            {
                GMode = GameMode.Pause;
                MGui.ShowPopUpByDescription("victory");
                MGLevel.PassLevel();
                
            };

            WinContr.LevelLooseEvent += () =>
            {
                GMode = GameMode.Pause;
                MGui.ShowPopUpByDescription("failed");

            };

        }

        TinySauce.OnGameStarted(GameLevelHolder.CurrentLevel+1);
        SetObstacles();

        MGrid.InitStart();

        MGrid.OnGridReady(LCSet.levelOrders);

        SetOrders();
        SetBoosterButtons();

    }

    public void SetOrders()
    {
        CustomerManager.OnInitialize?.Invoke(LCSet.levelOrders);
    }
    public void SetBoosterButtons()
    {
        for (int i = 0; i < boosterHelpers.Length; i++)
        {

            boosterHelpers[i].SetBooster(GOSet.BoosterObjects[i]);
            
        }
    }
    public void SetObstacles()
    {

        MGrid.ClearWallObstacle();
        MGrid.ClearIvyObstacle();
        if (LCSet.wallObstacleDatas.Count !=0)
        {
            for (int i = 0; i < LCSet.wallObstacleDatas.Count; i++)
            {
                FeatureHandler obstacle = Instantiate(LCSet.wallObstacleDatas[i].feature.featurePrefab, obstacleParent);
                obstacle.circleIndex = LCSet.wallObstacleDatas[i].circleIndex;
                obstacle.rayIndex = LCSet.wallObstacleDatas[i].rayIndex;
                MGrid.AddWallObstList(obstacle);

            }
            
        }
       
        
        if (LCSet.ivyObsacleDatas.Count!=0)
        {
            for (int i = 0; i < LCSet.ivyObsacleDatas.Count; i++)
            {
                FeatureHandler obstacle = Instantiate(LCSet.ivyObsacleDatas[i].feature.featurePrefab, obstacleParent);
                obstacle.circleIndex = LCSet.ivyObsacleDatas[i].circleIndex;
                obstacle.rayIndex = LCSet.ivyObsacleDatas[i].rayIndex;
                MGrid.AddIvyObstList(obstacle);
            }
        }
    }

    
}
