using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DG.Tweening;
using Lofelt.NiceVibrations;

public class CustomerManager : Singleton<CustomerManager>
{
    [SerializeField] private CustomerOrderHandler orderPrefab;
    [SerializeField] private Transform ordersParent;


    private List<OrderData> allPossibleOrders = new();
    private List<CustomerOrderHandler> currentActiveOrders = new();

    [Header("UI Settings")]
    [SerializeField] private List<OrderPlaceData> orderPlaceTransforms = new();
    [SerializeField] private OrderPlaceData nextOrderPlaceData;
    private CustomerOrderHandler nextOrderHandler;
    private int availableOrderCount = 2;
    public List<Transform> lockOrderView = new();

    [Header("Container")]
    [SerializeField]
    private List<ContainerSlot> containerSlots = new();
    [SerializeField] private ContainerSlot containerSlotPrefab;
    [SerializeField] private Transform slotParent;

    [Header("Sounds")]
    [SerializeField] private AudioSource orderSource;
    [SerializeField] private AudioClip orderCompleteSound;

    [Header("Warning")]
    [SerializeField] private CanvasGroup warningPanel;


    public static Action<List<OrderData>> OnInitialize;
    public WinController winController;
    public GameBoard MBoard;

    protected override void Awake()
    {
        base.Awake();
        OnInitialize += SetLevelOrders;
    }

    public void SetLevelOrders(List<OrderData> allOrdersCurrentLevel)
    {
        allPossibleOrders = new List<OrderData>(allOrdersCurrentLevel);
        for (int i = 0; i < availableOrderCount; i++) 
        {
            TryCreateNewRandomOrder();
        }
        TryNewNextOrder();
        OnInitialize -= SetLevelOrders;
    }

    public bool  TryCreateNewRandomOrder()
    {
        if (allPossibleOrders.Count == 0)
        {
            Debug.LogWarning("Hiç sipariş verisi (OrderData) yok!");
            return false;
        }

        // Rastgele bir sipariş verisi seç
        int randomIndex = UnityEngine.Random.Range(0, allPossibleOrders.Count);
        OrderData randomOrderData = allPossibleOrders[randomIndex];

        // Prefab'dan yeni bir sipariş görünümü oluştur
        CustomerOrderHandler newOrder = Instantiate(orderPrefab, ordersParent);

        OrderPlaceData currentPlaced = orderPlaceTransforms.Find(p => p.isPlaceFilled == false);
        currentPlaced.isPlaceFilled = true;
        Transform placementTransform = currentPlaced.refTransform;
        //newOrder.transform.position = placementTransform.position + Vector3.left*15f;
        //newOrder.transform.DOMove(placementTransform.position, 0.3f).SetEase(Ease.OutFlash);
        // Siparişi verilerle kur
        newOrder.Initialize(randomOrderData,currentPlaced, placementTransform.position,false);
        allPossibleOrders.Remove(randomOrderData);
      
        //  Siparişin tamamlanma olayını dinlemeye başla
        newOrder.OnOrderCompleted += HandleOrderCompleted;

        // Aktif siparişler listesine ekle
        currentActiveOrders.Add(newOrder);
        return true;
    }

    public bool TryNewNextOrder()
    {
        if (allPossibleOrders.Count == 0)
        {
            Debug.LogWarning("Hiç sipariş verisi (OrderData) yok!");
            nextOrderHandler = null;
            return false;
        }

        // Rastgele bir sipariş verisi seç
        int randomIndex = UnityEngine.Random.Range(0, allPossibleOrders.Count);
        OrderData randomOrderData = allPossibleOrders[randomIndex];

        // Prefab'dan yeni bir sipariş görünümü oluştur
        nextOrderHandler  = Instantiate(orderPrefab, ordersParent);
        Transform placementTransform = nextOrderPlaceData.refTransform;

        nextOrderHandler.Initialize(randomOrderData, nextOrderPlaceData, placementTransform.position,true);
        allPossibleOrders.Remove(randomOrderData);

        //  Siparişin tamamlanma olayını dinlemeye başla
        nextOrderHandler.OnOrderCompleted += HandleOrderCompleted;
        return true;

    }
    public void ActivateNextOrder(CustomerOrderHandler completedOrder)
    {
        if (nextOrderHandler)
        {
            nextOrderHandler.SetAsActiveOrder(completedOrder.currentPlaceData);
            nextOrderHandler.AnimateReplace(completedOrder.transform.position, ()=> {

                currentActiveOrders.Add(nextOrderHandler);
                SendPlantsFromContainer();
                nextOrderHandler = null;
                TryNewNextOrder();
            }
            );


        }
        else
        {
            if (currentActiveOrders.Count == 0)
            {
                winController.LevelWinEvent.Invoke();

            }
        }
    }

    /// <summary>
    /// Bir sipariş tamamlandığında çağrılacak olan metod.
    /// </summary>
    private void HandleOrderCompleted(CustomerOrderHandler completedOrder)
    {
        Debug.Log("Manager: Bir siparişin tamamlandığı haberi geldi. İşlemler yapılıyor...");

        // 1. Olayı dinlemeyi bırak (önemli bir bellek yönetimi adımı)
        completedOrder.OnOrderCompleted -= HandleOrderCompleted;

        // 2. Tamamlanan siparişi listeden çıkar
        currentActiveOrders.Remove(completedOrder);

        completedOrder.currentPlaceData.isPlaceFilled = false; //Order prefabin yerini boş olarak ata.
                                                               // 3. Siparişin GameObject'ini sahneden yok et (bir animasyondan sonra yapılabilir)

        PlayOrderCompleteSound();
        GameManager.Instance.TriggerHaptic(HapticPatterns.PresetType.Success);

        //  Destroy(completedOrder.gameObject);
        completedOrder.CompleteAnimation(ActivateNextOrder);

        // 4. Hemen yeni bir sipariş oluştur
        //if (TryCreateNewRandomOrder())
        //{
        //   SendPlantsFromContainer();

        //}
        //else
        //{
        //    if (currentActiveOrders.Count==0)
        //    {
        //        winController.LevelWinEvent.Invoke();

        //    }
        //}
    }
    public CustomerOrderHandler GetAvailableOrder(int clickedPlantId)
    {
        for (int i = 0; i < currentActiveOrders.Count; i++)
        {
            CustomerOrderHandler orderHandler = currentActiveOrders[i];
            if (orderHandler.OrderedPlantID == clickedPlantId && !orderHandler.IsOrderCompleted)
            {
                return orderHandler;
            }
        }

        return null;
    }

    #region Container Slots
    public ContainerSlot GetAvailableSlot()
    {
       ContainerSlot emptySlot = containerSlots.Find(s => s.IsFilled == false);
        return emptySlot;
    }
    public void CheckSlots()
    {
        float emptySlotCount = 0;
        for (int i = 0; i < containerSlots.Count; i++)
        {
            if (!containerSlots[i].IsFilled)
            {
                emptySlotCount++;
                //Debug.Log("Boş slotlar var");
            }
        }
        if (emptySlotCount>0)
        {
            if (emptySlotCount == 1)
            {
                WarnLastOneEmptySlot();
            }
            return;
        }

        winController.LevelLooseEvent?.Invoke();
       // Debug.Log("Boş Slot kalmadı");

    }
    public void WarnLastOneEmptySlot()
    {
        warningPanel.alpha = 0;
        warningPanel.gameObject.SetActive(true);
        AnimateWarningPanel();
    }
    private void AnimateWarningPanel()
    {
        Sequence anim = DOTween.Sequence();
        anim.Append(warningPanel.DOFade(1, 0.4f)).SetEase(Ease.OutQuad);
        anim.Append(warningPanel.DOFade(0.9f, 0.4f)).SetEase(Ease.InQuad);
        anim.Append(warningPanel.DOFade(1f, 0.4f)).SetEase(Ease.OutQuad);

        anim.AppendInterval(0.3f);
        anim.Append(warningPanel.DOFade(0, 0.4f)).SetEase(Ease.InQuad);

        anim.OnComplete(() => warningPanel.gameObject.SetActive(false));
    }

    public void SendPlantsFromContainer()
    {
        List<ContainerSlot> slots = containerSlots.FindAll(s => s.PlantInSlot != null);
      
        foreach (var slot in slots)
        {
                if (slot.PlantInSlot.TryPlaceToCustomerOrder(false))
                {
                slot.SetEmptySlot();
                }
            
        }
        
        
    }
    public void ClearSlots()
    {
        List<ContainerSlot> slots = containerSlots.FindAll(s => s.PlantInSlot != null);
        foreach (var slot in slots)
        {
            if (slot.PlantInSlot.TryToSendBackGrid())
            {
                slot.SetEmptySlot();
            }

        }
    }
        #endregion Container Slots

        public void AddAvailableOrder()
    {
        availableOrderCount++;

        var lockCustomer = lockOrderView.Find(p => p != null);
        lockOrderView.Remove(lockCustomer);
       lockCustomer.gameObject.SetActive(false);
        if (TryCreateNewRandomOrder())
        {
            SendPlantsFromContainer();

        }
    }

    public void AddEmptySlot()
    {
        ContainerSlot emptySlot = Instantiate(containerSlotPrefab, slotParent);
        emptySlot.transform.position = containerSlots[containerSlots.Count - 1].transform.position + Vector3.right*0.5f;
        containerSlots.Add(emptySlot);
        
        for (int i = 0; i < containerSlots.Count; i++)
        {
            containerSlots[i].transform.position = containerSlots[i].transform.position + Vector3.left * 0.25f;
        }
    }

    #region Sounds
    public void PlayOrderCompleteSound()
    {
        orderSource.Stop();
        orderSource.PlayOneShot(orderCompleteSound);
    }
    #endregion

}
[Serializable]
public class OrderPlaceData
{
    public Transform refTransform;
    public bool isPlaceFilled;
}