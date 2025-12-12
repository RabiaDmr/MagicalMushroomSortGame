using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New OrderData", menuName = "Gameplay/Order Data")]

public class OrderData : ScriptableObject
{
    public PlantData orderPlant;
    public Sprite frameSprite;
    public Sprite potionSprite;
}
