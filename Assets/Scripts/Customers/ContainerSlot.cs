using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContainerSlot : MonoBehaviour
{
    private bool isFilled;
    public bool IsFilled => isFilled;
    private PlantHandler plantInSlot;
    public PlantHandler PlantInSlot => plantInSlot;

    public void FillSlot(PlantHandler plantObject)
    {
        if (isFilled)
        {
            return;
        }
        isFilled = true;
        plantInSlot = plantObject;

    }
    public void FillSlot()
    {
        if (isFilled)
        {
            return;
        }
        isFilled = true;
    }

    public void SetEmptySlot()
    {
        if (plantInSlot == null) { Debug.Log("Slotta bitki yok"); return; }
        plantInSlot = null;
        isFilled = false;
        
    }

   

}
