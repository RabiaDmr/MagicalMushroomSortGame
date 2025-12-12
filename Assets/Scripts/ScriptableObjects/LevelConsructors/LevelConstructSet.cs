using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "New LevelConstructSet", menuName = "LevelData/LevelConstructSet")]
public class LevelConstructSet : BaseScriptable
{
    public float plantInitScaleX;
    public float plantScaleOffset;
    public CircleData circleData;
    public List<OrderData> levelOrders = new();
    public List<FeatureData> wallObstacleDatas = new();
    public List<FeatureData> ivyObsacleDatas = new();

    // Bu metod artık doğrudan OrderData objesini sayıyor.
    public int GetOrderCount(OrderData orderData)
    {
        // LINQ kullanarak listede bu orderData'dan kaç tane olduğunu sayıyoruz.
        return levelOrders.Count(o => o == orderData);
    }

    /// <summary>
    /// Verilen OrderData'yı 'possibleOrders' listesine ekler.
    /// </summary>
    /// <param name="orderToAdd">Eklenecek sipariş verisi.</param>
    public void AddOrder(OrderData orderToAdd)
    {
        // Eğer eklenmek istenen sipariş null değilse listeye ekle.
        if (orderToAdd != null)
        {
            levelOrders.Add(orderToAdd);
        }
        SetAsDirty();
    }

    /// <summary>
    /// Verilen OrderData'yı 'levelOrders' listesinden çıkarır.
    /// Eğer listede birden fazla aynı OrderData varsa, sadece ilk bulduğunu çıkarır.
    /// </summary>
    /// <param name="orderToRemove">Çıkarılacak sipariş verisi.</param>
    public void RemoveOrder(OrderData orderToRemove)
    {
        // Eğer çıkarılmak istenen sipariş null değilse ve listede mevcutsa çıkar.
        if (orderToRemove != null)
        {
            levelOrders.Remove(orderToRemove);
        }
        SetAsDirty();
    }


    #region CircleDataValues
    public void SetCircleCount(float _circleCount)
    {
        circleData.circleCount = (int)_circleCount;
        SetAsDirty();
    }
    public void SetRayCount(float _rayCount)
    {
        circleData.rayCount = (int)_rayCount;
        SetAsDirty();
    }
    public void SetGridSize(float _gridSize)
    {
        circleData.gridSize = _gridSize;
        SetAsDirty();
    }
    public void SetFirstCircleRatio(float _firstCircleRatio)
    {
        circleData.firstCircleRatio = _firstCircleRatio;
        SetAsDirty();
    }
    #endregion CircleDataValues
}
[Serializable]
public class CircleData
{
    [Range(1,20)]
    public int circleCount;
    [Range(3,40)]
    public int rayCount;
    [Range(0.1f,3f)]
    public float gridSize;
    [Range(0.1f,1f)]
    public float firstCircleRatio;
   
}

[Serializable]
public class FeatureData
{
    public Feature feature;
    public int rayIndex;
    public int circleIndex;
}