using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems; // Event system için bu kütüphaneyi eklemelisiniz

// 3 farklı arayüzü (interface) implemente ediyoruz
public class UIDragRotate : Singleton<UIDragRotate>, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public Transform circleTransform;


    [Header("Serbest Döndürme Ayarları")]
    [Tooltip("Sürükleme sırasındaki dönüş hassasiyeti")]
    public float rotationSpeed = 5f;
    [Header("Adım Ayarları")]
    [Tooltip("Her bir adımda çemberin kaç derece döneceği")]
    public float stepAngle = 30f;

    [Tooltip("Bir sonraki adımı tetiklemek için gereken minimum sürükleme mesafesi (piksel cinsinden)")]
    public float dragThreshold = 50f;

    // YENİ: DOTween için Snap Ayarları
    [Header("Snap Ayarları (DOTween)")]
    [Tooltip("Hizalanma animasyonunun ne kadar süreceği (saniye)")]
    public float snapDuration = 0.25f;

    [Tooltip("Animasyonun yumuşaklık eğrisi. OutBack, OutExpo, OutCubic gibi seçenekler güzel sonuçlar verir.")]
    public Ease snapEaseType = Ease.OutBack; // Animasyona karakter katan eğri tipi

    private bool isDragging = false;
    private bool canRotate = true;
    public bool CanRotate => canRotate;
    private bool hasDragged = false;
    private float rotationAmount;

    private float lastAngle;

    public GameObject handHelp;
    public GameObject description;
    public GameObject touchBlocker;

    private void Start()
    {
        if (GameLevelHolder.TopPassedLevel == -1 && PlayerPrefs.GetInt(PlayerPrefKeys.ShowHandHelp,0) ==0)
        {
            PlayerPrefs.SetInt(PlayerPrefKeys.ShowHandHelp, 1);
            handHelp.SetActive(true);
            description.SetActive(true);
            touchBlocker.SetActive(true);
        }
    }
   
    /// <summary>
    /// Çarkın merkezinden fare/dokunma pozisyonuna olan açıyı hesaplar.
    /// </summary>
    private float GetAngle(Vector2 screenPosition)
    {
        // Ekran pozisyonunu dünya pozisyonuna çevir
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(screenPosition);

        // Çarkın merkezinden dokunma noktasına olan yön vektörü
        Vector2 direction = worldPos - (Vector2)transform.position;

        // Atan2 ile açıyı hesapla (radyandan dereceye çevir)
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        return angle;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (circleTransform == null || !canRotate) return;
        if (handHelp.activeSelf)
        {
            handHelp.SetActive(false);
        }
        // YENİ: Eğer bu objede çalışan bir DOTween animasyonu varsa, onu anında durdur.
        // Bu, snap animasyonu bitmeden kullanıcı tekrar dokunursa kontrolü anında geri alır.
        circleTransform.DOKill();
        rotationAmount = 0;
        isDragging = true;
        // Sürüklemeye başladığımız anki açıyı kaydet
        lastAngle = GetAngle(Input.mousePosition);
    
    Debug.Log("Sürükleme Başladı!");
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging || circleTransform == null || !canRotate) return;
       // Vector2 dragDirection = eventData.delta;
       // // İsteğiniz üzerine orijinal kodunuz: Yatay sürüklemeye göre serbest döndürme
       // float angle = Mathf.Atan2(dragDirection.y, dragDirection.x) * Mathf.Rad2Deg * rotationSpeed * Time.deltaTime;
       //// rotationAmount =  eventData.delta.x * rotationSpeed * Time.deltaTime;
       // circleTransform.Rotate(0f, 0f, angle);

        // Mevcut açıyı al
        float currentAngle = GetAngle(eventData.position);

        // İki açı arasındaki farkı bul (Mathf.DeltaAngle 360 derece dönüşlerini doğru hesaplar)
        float deltaAngle = Mathf.DeltaAngle(lastAngle, currentAngle);

        // Çarkı doğrudan bu fark kadar döndür
        // Fizik motoru kullanmıyoruz, doğrudan transform'u değiştiriyoruz.
        circleTransform.Rotate(0, 0, deltaAngle);

        // Bir sonraki kare için bu açıyı "son açı" olarak kaydet
        lastAngle = currentAngle;

    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (circleTransform == null || !canRotate) return;

        isDragging = false;

        
        // YENİ: Coroutine yerine DOTween ile snap işlemini yapıyoruz.

        SnapToNearestStepWithDOTween();

        Debug.Log("Sürükleme Bitti! DOTween snap başlıyor...");
    }
    // YENİ: DOTween ile çalışan snap metodu
    public void SnapToNearestStepWithDOTween()
    {
        float currentAngle = circleTransform.eulerAngles.z;
        float targetAngle = Mathf.Round(currentAngle / stepAngle) * stepAngle;

        // Sadece bu tek satır, tüm Coroutine'in yaptığı işi ve daha fazlasını yapar!
        circleTransform.DORotate(new Vector3(0, 0, targetAngle), snapDuration, RotateMode.FastBeyond360)
                     .SetEase(snapEaseType).OnComplete(() =>
                     {
                         EndSnap();
                     });
    }
    private void EndSnap()
    {
        
            CircularGrid.Instance.UpdateOuterCirclePlantsIndex();

        

    }
    public void SetCircleTransformAndRotateAngle(Transform circleToRotate, float angle)
    {
        circleTransform = circleToRotate;
        stepAngle = angle;

    }
    public void RotationAvailable(bool _canRotate)
    {
        canRotate = _canRotate;
    }
}