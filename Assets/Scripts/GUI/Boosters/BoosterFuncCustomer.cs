using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoosterFuncCustomer : BoosterFunction
{
    public int maxUsage = 2;
    public int usageCounter = 0;
    public override void ApplyBooster()
    {
        base.ApplyBooster();
        usageCounter++;
        CustomerManager.Instance.AddAvailableOrder();
        if (usageCounter>=2)
        {
            gameObject.SetActive(false);
        }
    }

}
