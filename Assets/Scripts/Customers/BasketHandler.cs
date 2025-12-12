using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasketHandler : MonoBehaviour
{
    public Transform[] Slots;
    private int filledSlotCount = 0;
    private bool isCompletedSlots;
    public bool IsCompletedSlots => isCompletedSlots;

    public void FillSlot()
    {
        if (isCompletedSlots)
        {
            return;
        }
        filledSlotCount++;
        if (filledSlotCount>= Slots.Length-1)
        {
            isCompletedSlots = true;
            Debug.Log("Completed All Slots");
        }
    }

}
