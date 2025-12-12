using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CustomerOrderHandler : MonoBehaviour
{

    // -- Değişkenler -- 
    // [SerializeField] private Transform[] Slots;
    [SerializeField] private List<ContainerSlot> Slots = new();
    [SerializeField] private SpriteRenderer frameSprite;
    [SerializeField] private SpriteRenderer potionSprite;
    [SerializeField] private Color activeColor;
    [SerializeField] private Color deactiveColor;


    private int filledSlotCount = 0;
    private bool isOrderCompleted; //Sipariş tamamlandı mı
    private int orderedPlantID; //Sipariş edilen bitkinin id'si

    // -- Public Properties --
    public bool IsOrderCompleted => isOrderCompleted;
    public int OrderedPlantID => orderedPlantID;

    public OrderPlaceData currentPlaceData;

    [Header("Particle")]
    [SerializeField] private GameObject particle;
    // Sipariş tamamlandığında tetiklenecek olan event.
    // Dışarıdan CustomerManager bu olayı dinleyecek.
    public Action<CustomerOrderHandler> OnOrderCompleted;



    /// <summary>
    /// Bu sipariş objesini verilen OrderData ile kurar ve görsellerini ayarlar.
    /// </summary>
    public void Initialize(OrderData orderData, OrderPlaceData placeData, Vector3 targetPos, bool nextOrder)
    {
        orderedPlantID = orderData.orderPlant.plantID;
        frameSprite.sprite = orderData.frameSprite;
        potionSprite.sprite = orderData.potionSprite;
        currentPlaceData = placeData;

        if (nextOrder)
        {
            transform.DOScale(.5f, 0);
            frameSprite.color = deactiveColor;
        }
        else
        {
            transform.DOScale(1, 0);
            frameSprite.color = activeColor;
        }
        AnimateEntry(targetPos);
        

    }

    /// <summary>
    /// Bir slotun doldurulduğunu kaydeder ve tüm siparişin tamamlanıp tamamlanmadığını kontrol eder.
    /// </summary>
    public void IncreaseFilledSlotCount()
    {
        filledSlotCount++;
        if (filledSlotCount >= Slots.Count)
        {
            isOrderCompleted = true;
            Debug.Log("Completed All Slots");
        }
    }
   

    public ContainerSlot GetAvailableOrderSlot()
    {
        var emptySlot = Slots.Find(s => s.IsFilled == false);
        return emptySlot;
    }
    public void CompleteAnimation(Action<CustomerOrderHandler> oncomplete)
    {
        particle.SetActive(true);
        transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBack).OnComplete(()=> { oncomplete?.Invoke(this); Destroy(gameObject); });
       // transform.DOMove(Vector3.up*15, 0.3f).SetEase(Ease.InBack).OnComplete(()=> { oncomplete?.Invoke(this); Destroy(gameObject); });

    }
    public void AnimateEntry(Vector3 targetPos)
    {
        transform.position = targetPos + Vector3.left * 15f;
        transform.DOMove(targetPos, 0.3f).SetEase(Ease.OutFlash).OnComplete(()=> potionSprite.transform.DOPunchScale(Vector3.one * .2f, 0.5f).SetEase(Ease.OutBack));
        ;
    }
    public void AnimateReplace(Vector3 targetPos, Action onComplete)
    {
        frameSprite.color = activeColor;
        transform.DOMove(targetPos, 0.3f).SetEase(Ease.OutFlash).OnComplete(() => potionSprite.transform.DOPunchScale(Vector3.one * .2f, 0.5f).SetEase(Ease.OutBack));
        ;
        transform.DOScale(1, 0.3f).OnComplete(()=> onComplete?.Invoke());
    }
    public void SetAsActiveOrder(OrderPlaceData placeData)
    {
        currentPlaceData = placeData;

    }
}
