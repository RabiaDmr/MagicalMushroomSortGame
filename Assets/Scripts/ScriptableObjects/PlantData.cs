using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "New PlantData", menuName = "Gameplay/Plant Data")]

public class PlantData : ScriptableObject
{
    public string plantName;
    public Sprite plantSprite; // Çiçeğin görseli
    public Sprite deactivePlantSprite;
    public int plantID;       // Benzersiz bir kimlik numarası
    // Gerekirse renk, puan gibi başka özellikler eklenebilir.
}
