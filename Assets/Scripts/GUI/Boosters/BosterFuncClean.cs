using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BosterFuncClean : BoosterFunction
{
    public int maxUsage = 1;
    public int usageCounter = 0;
    public override void ApplyBooster()
    {
        base.ApplyBooster();
        usageCounter++;
        CustomerManager.Instance.ClearSlots();
        if (usageCounter >= 2)
        {
            gameObject.SetActive(false);
        }
    }
}
