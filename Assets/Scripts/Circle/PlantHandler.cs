using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Lofelt.NiceVibrations;

public class PlantHandler : MonoBehaviour
{
    
    // --Değişkenler --
    [SerializeField] private SpriteRenderer plantSprite;
    [SerializeField] private GameObject outline;
    private Vector3 initScale;
    private float scaleOffset = 0.2f;


    [Header("Animation Values")]
    [SerializeField] private float moveDuration = 0.5f;
    [SerializeField] private float rotateDuration = 0.1f;
    [SerializeField] private Ease scaleEase = Ease.OutSine;

    [Header("Particles")]
    [SerializeField] private GameObject particle;

    [Header("Sounds")]
    [SerializeField] private AudioSource plantSource;
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip moveSound;

    // --- Durum Değişkenleri ---
    // Şu anda bu objeye dokunuluyor mu?
    private bool isTouching = false;
    // Bu dokunma süreci boyunca hiç sürüklendi mi?
    private bool hasDragged = false;
    //Bu obje seçildi mi ?
    private bool isSelected = false;
    //Bu obje seçilebilir mi ?
    private bool canSelect = false;
    // Bir önceki frame'deki mouse pozisyonu
    private Vector3 lastMousePosition;
    // Oluşturulan Bitkinin IDsi
    private int plantId;
    private Sprite activePlantSprite;
    private Sprite deactivePlantSprite;
    [SerializeField] private Color activeColor;
    [SerializeField] private Color deactiveColor;

    // -- Public değişkenler --
    public int PlantId => plantId;


    // Bu hitbox'ın grid'deki koordinatları
    public int rayIndex;   // Hangi ışın (sütun) üzerinde olduğu
    public int circleIndex; // Hangi çember (satır) üzerinde olduğu
    private int initRayIndex;
    public int InitRayIndex => initRayIndex;

 

    // Ana grid script'ine referans
    private CircularGrid _mainGrid;

    //Değişkneler

    public bool Canselect => canSelect;

    private FeatureHandler ivyObstacle;
    public bool CanMove => ivyObstacle ==null;

    private Camera mainCamera;
    private CustomerManager customerManager;
    private void Awake()
    {
        // Performans için kamerayı başlangıçta değişkene atıyoruz.
        mainCamera = Camera.main;
      // initScale = transform.localScale;
        
    }
    

    public  void Initialize(PlantData plantData, float initScaleX, float _scaleOffset)
    {
        if (plantData)
        {
            activePlantSprite = plantData.plantSprite;
            plantSprite.sprite = activePlantSprite;
            initScale = Vector3.one * initScaleX;
            scaleOffset = _scaleOffset;
           // deactivePlantSprite = plantData.deactivePlantSprite;
            SetSpriteByCircleIndex(circleIndex);
            plantId = plantData.plantID;
        }
      
    }
    public void SetAsGridObejct(CircularGrid grid, int rIndex, int cIndex)
    {
        _mainGrid = grid;
        rayIndex = rIndex;
        initRayIndex = rIndex;
        circleIndex = cIndex;
    }

    void Update()
    {
        if (GameBoard.GMode == GameMode.Pause)
        {
            return;
        }
        //if (!canSelect)
        //{
        //    ClickAnimate();
        //    return;
        //}
        // 1. Dokunma başladığında (Sadece ilk frame çalışır)
        if (Input.GetMouseButtonDown(0))
        {
            // Ekrana dokunulan yerden bir ışın (ray) göndererek hangi objeye çarptığını bulalım.
            RaycastHit2D hit = Physics2D.GetRayIntersection(mainCamera.ScreenPointToRay(Input.mousePosition));

            // Eğer ışın bir objeye çarptıysa VE bu obje bizim script'i taşıyan objemiz ise...
            if (hit.collider != null && hit.collider.gameObject == this.gameObject)
            {
                // Takip etmeye başla
                isTouching = true;
                // Yeni bir dokunma başladığı için "sürüklendi" bayrağını sıfırla
                hasDragged = false;
                // Delta hesaplaması için ilk pozisyonu kaydet
                lastMousePosition = Input.mousePosition;

                
            }
        }

        // 2. Dokunma devam ederken (Basılı tutulduğu her frame çalışır)
        if (Input.GetMouseButton(0) && isTouching)
        {
            // Mevcut mouse pozisyonu ile son kaydedilen pozisyon arasındaki farkı (delta) bul
            Vector3 delta = Input.mousePosition - lastMousePosition;

            // Eğer mouse/parmak herhangi bir yönde hareket ettiyse...
            // Not: delta.sqrMagnitude, delta.magnitude'dan daha performanslıdır çünkü karekök almaz.
            // Ufacık titreşimleri saymamak için 0'dan biraz büyük bir değerle karşılaştırıyoruz.
//            Debug.Log(delta.sqrMagnitude);
            if (delta.sqrMagnitude > 1.5f)
            {
                // Sürüklendi bayrağını "true" olarak işaretle.
                // Bu dokunma bitene kadar bu değer bir daha false olmayacak.
                hasDragged = true;
            }

            // Bir sonraki frame'de kullanılmak üzere son pozisyonu güncelle.
            lastMousePosition = Input.mousePosition;
        }

        // 3. Dokunma bittiğinde (Sadece bırakıldığı frame çalışır)
        if (Input.GetMouseButtonUp(0) && isTouching)
        {
            // Eğer bu dokunma süreci boyunca "sürüklendi" bayrağı hiç true olmadıysa...
            if (!hasDragged)
            {
                // Bu bir tıklamadır. Bitkiyi seç.
               // SelectPlant();

                if (canSelect)
                {
                    SelectPlant();
                }
                else
                {
                    ClickAnimate();
                }
            }
            else
            {
                Debug.Log("Sürükleme bitti, seçim yapılmadı.");
            }

            // Dokunma bittiği için takip durumunu sıfırla.
            isTouching = false;
            hasDragged = false;
        }
    }

    // Bu metod, bitkiye başarıyla tıklandığında çağrılacak.
    public void SelectPlant()
    {
        if (isSelected) // Eğer seçildiyse bir daha seçilemesin;
        {
            return;
        }
        GameManager.Instance.TriggerHaptic(HapticPatterns.PresetType.Selection);


        outline.SetActive(false);
        _mainGrid.RotateController.RotationAvailable(false);
        _mainGrid.MovingPlantCount++;
        // Seçilme efektini veya mantığını buraya yazabilirsiniz.
        // Örnek olarak konsola mesaj yazdıralım ve rengini değiştirelim.
      //  Debug.Log(gameObject.name + " seçildi!");

        PlacePlant();

        isSelected = true;
        
    }
    public void PlacePlant()
    {
        customerManager ??= CustomerManager.Instance;
        if (customerManager == null) return;

        if (!TryPlaceToCustomerOrder(true) && !TryPlaceToEmptyContainer())
        {
            Debug.LogWarning("No valid place found for plant.");
        }
    }
    // --- CUSTOMER ORDER ---
    public bool TryPlaceToCustomerOrder(bool isFromGrid)
    {
        var orderHandler = customerManager.GetAvailableOrder(plantId);
        if (orderHandler == null) return false;

        ContainerSlot slot = orderHandler.GetAvailableOrderSlot();
        if (slot) slot.FillSlot();
        else return false;

        AnimatePlacement(slot.transform,isFromGrid, () =>
        {
            orderHandler.IncreaseFilledSlotCount();

            if (orderHandler.IsOrderCompleted)
            {
                orderHandler.OnOrderCompleted?.Invoke(orderHandler);

            }
        });

        return true;
    }
    public bool TryToSendBackGrid()
    {
        if (!_mainGrid)
        {
            return false;
        }
        _mainGrid.AddToGrid(this);
        isSelected = false;
        transform.localScale = initScale;
        return true;
        
    }
    // --- EMPTY CONTAINER ---
    private bool TryPlaceToEmptyContainer()
    {
        var slot = customerManager.GetAvailableSlot();
        if (slot == null) return false;

        slot.FillSlot(this);

        AnimatePlacement(slot.transform,true, () =>
        {
            customerManager.CheckSlots();
        });

        return true;
    }

    // --- SHARED ANIMATION LOGIC ---
    private void AnimatePlacement(Transform targetSlot,bool isNeedNotify, System.Action onComplete)
    {
        particle.SetActive(true);

        plantSprite.transform.DOLocalMoveY(1f, .4f).SetEase(Ease.OutBounce).OnComplete(()=>
        {
            plantSprite.transform.DOLocalMove(Vector3.zero, 0.1f);

            transform.SetParent(targetSlot);
            transform.DORotateQuaternion(Quaternion.identity, rotateDuration);

            transform.DOLocalMove(Vector3.zero, moveDuration);
            transform
                        .DOScale(1.1f, moveDuration)
                        .SetEase(scaleEase)
                        .OnComplete(() => {

                            particle.SetActive(false);
                            if (isNeedNotify)
                            {
                                NotifyGridIfNeeded();

                            }
                            onComplete?.Invoke();

                        });

           
        });
        
    }
    private void ClickAnimate() //Mantar seçilemiyorsa sadece bounce animasyonu oynatır.
    {
        
        plantSprite.transform.DOComplete();
        PlayClickSound();
        // Ölçeğe bir "vurgu" uygula
        // (punchAmount, duration, vibrato, elasticity)
        plantSprite.transform.DOPunchScale(Vector3.one*.2f, 0.2f, 10, 1);
    }
    private void NotifyGridIfNeeded()
    {
        _mainGrid?.OnPlantClicked(this);
    }

    public void UpdateRayIndex(int totalRayLine, float angleStep, float currentAngle)
    {
        int addedIndex = Mathf.RoundToInt(currentAngle / angleStep);
        rayIndex = (initRayIndex + addedIndex + totalRayLine) % totalRayLine;
    }

    public int CalculateInitIndex(int totalRayLine, float angleStep, float currentAngle, int currentRayIndex)
    {
        int addedIndex = Mathf.FloorToInt((currentAngle % 360f) / angleStep);
        if (addedIndex < 0) addedIndex += totalRayLine;

        int initIndex = (currentRayIndex - addedIndex + totalRayLine) % totalRayLine;
        return initIndex;
    }


    public void SetInitRayIndex(int initIndex)
    {
        initRayIndex = initIndex;
    }
    public void SetSelectable( bool _canSelect)
    {
        canSelect = _canSelect;
    }
    public void UpdatePlantByCircleIndex(int circleIndex, float scaleDuration) // Çembere göre mantarda değişmesi gerekenler değişir.
    {
        //transform.localScale = initScale + Vector3.one * (circleIndex * 0.05f);
        float scaleF = initScale.x - ((_mainGrid.CircleCount - circleIndex) * scaleOffset);
            Mathf.Clamp(scaleF, 0.1f, initScale.x);
        transform.DOScale(scaleF, scaleDuration).SetEase(Ease.OutBounce);
        SetSpriteByCircleIndex(circleIndex);
    }
    public void SetSpriteByCircleIndex(int circleInd) // Mantarın görselini circle indexe göre değiştirir .
    {
        if (circleInd == _mainGrid.CircleCount - 1)
        {
            outline.SetActive(true);
            plantSprite.color = activeColor;
        }
        else
        {
            outline.SetActive(false);
            plantSprite.color = deactiveColor;
        }
    }

    #region Features

    public void SetIvyObstacle(FeatureHandler ivy)
    {
        ivyObstacle = ivy;
        ivyObstacle.transform.SetParent(transform);

        if (ivyObstacle is IvyObstackeFeature ivySubclass)
        {
            // Alanı (field) alt sınıf referansıyla doldur
            this.ivyObstacle = ivySubclass;

            var v = ivyObstacle as IvyObstackeFeature;
            v.SetInitTransform();
            // Transform ayarını yap

            
        }
        
    }
    public void RemoveIvy()
    {
        if (ivyObstacle)
        {
            var ivy = ivyObstacle as IvyObstackeFeature;
            ivy.PlayAnimation();
            ivyObstacle = null;
        }
    }
    #endregion Features

    #region Sounds

    public void PlayClickSound()
    {
        plantSource.Stop();
        plantSource.PlayOneShot(clickSound);
    }
    public void PlayMoveSound()
    {
        plantSource.Stop();
        plantSource.PlayOneShot(moveSound);
    }
    #endregion Sounds

    private void OnDestroy()
    {
        transform.DOComplete();
    }
}
