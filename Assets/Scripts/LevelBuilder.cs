using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelBuilder : MonoBehaviour
{
   public GameConstructSet GcSet ;
    private LevelConstructSet LcSet;

    private GameManager gameManager;
    private CustomerManager customerManager;

   
    private void Start()
    {
        //gameManager = GameManager.Instance;
        //customerManager = CustomerManager.Instance;

        //LcSet = GcSet.GetLevelConstructSet(gameManager.CurrentLevel);
        //if (LcSet == null)
        //{
        //    Debug.LogError("Level Construct Set is NULL ! ");
        //}

        //customerManager.OnInitialize(LcSet.possibleOrders);
    }

}
