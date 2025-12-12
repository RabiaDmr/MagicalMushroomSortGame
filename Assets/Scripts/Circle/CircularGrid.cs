using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// NOT: Bu sınıf artık sadece grid'in yapısını ve verisini yönetir.
// UI etkileşimleri ve obje oluşturma gibi görevler ayrılmıştır.
public class CircularGrid : Singleton<CircularGrid>
{
    [Header("Grid Object References")]
    [SerializeField] private GameObject _plantPrefab; // "Hitbox" yerine daha anlamlı bir isim: "PlantPrefab"
    [SerializeField] private Transform _gridParent;   // "Parent" yerine daha anlamlı bir isim: "GridParent"
    [SerializeField] private GridLogTest _gridTest;
    [SerializeField] private Transform _gridTestParent;
    [SerializeField] private GameObject _gridCircleParentPrefab;
    [SerializeField] private float percentForCircleScale = 0.1f;
    public RayIndexHolder rayIndexHolder;
    private List<RayIndexHolder> rayIndexesList = new();

    [Header("UI Controls")]
    [SerializeField] private Slider _circleCountSlider; // İsimler netleştirildi
    [SerializeField] private Slider _rayCountSlider;      // İsimler netleştirildi
    [SerializeField] private Slider _gridSizeSlider;
    [SerializeField] private Slider _firstCircleRatioSlider;

    #region temp vars
    private GameConstructSet GCSet { get { return GameConstructSet.Instance; } }
    private LevelConstructSet LCSet { get { return GCSet.GetLevelConstructSet(GameLevelHolder.CurrentLevel); } }
    #endregion temp vars

    [Header("GridValues")]
    private int circleCount;
    private int rayCount;
    private float gridSize;
    private float firstCircleRatio;

    public int CircleCount => circleCount;

    [Header("Grid Settings")]
    [SerializeField, Range(0.1f, 1f)] private float _screenCoverage = 0.9f;

    [Header("Grid Sprite Visuals")]
    [Tooltip("Daire görselleri için kullanılacak prefab (SpriteRenderer bileşeni olmalı)")]
    [SerializeField] private GameObject _circleSpritePrefab;
    [Tooltip("Oluşturulan daire görsellerinin ebeveyni (parent) olacak transform")]
    [SerializeField] private Transform _circleVisualsParent;
    [Tooltip("Çember renkleri (içten dışa doğru)")]
    [SerializeField] private Color[] _circleColors;
    [SerializeField] private Sprite[] _circleSprites;
    private float outerCircleScale;

    // Grid verisini tutan tek ve merkezi liste. Artık private.
    private  List<PlantHandler> _allPlantHandlers = new();
    public List<PlantHandler> AllPlantHandlers => _allPlantHandlers; // Dışarıdan sadece okunabilir erişim
    private List<PlantHandler> outerCirclePlants = new();
    
    private GridState[,] _gridStates; // Grid'in veri modelini tutacak olan 2 boyutlu dizi.

    // Mevcut grid parametreleri
    private float _currentFirstRadius;
    private float _currentRadiusOffset;
    private int _currentRayCount;
    private float _anglePerRay;

    // Bu privat değişkenlere dışarıdan kontrollü erişim için public "getter"lar:
    public float CurrentFirstRadius => _currentFirstRadius;
    public float CurrentRadiusOffset => _currentRadiusOffset;

    private Transform outerCircle;
    private Transform[] circleParents;


    #region Features
    private List< FeatureHandler> wallObstList = new();
    private List< FeatureHandler> ivyObstList = new();
    #endregion Features

    private Camera _mainCamera;
    private UIDragRotate _rotateController;
    public UIDragRotate RotateController => _rotateController;
   

    public Action<List<OrderData>> OnGridReady;

   

   
    #region Unity Lifecycle Methods

    protected override void Awake()
    {
        base.Awake();
        _mainCamera = Camera.main;
        if (_mainCamera == null)
        {
            Debug.LogError("Sahnenizde 'MainCamera' tag'ine sahip bir kamera bulunamadı!");
        }
        OnGridReady += SetPlantDatas;

    }

    // LC set hazırlandıktan sonra çağırılır.
    public void InitStart()
    {
        _rotateController = UIDragRotate.Instance;

        SetLevelCircleData();
      
        // Grid'i başlangıç değerleriyle oluştur
        GenerateGrid();

       
    }
    public void ClearObstacles(List<FeatureHandler> obstacleList)
    {
        for (int i = 0; i < obstacleList.Count; i++)
        {
            Destroy(obstacleList[i].gameObject);
        }
        obstacleList.Clear();
    }
    public void ClearWallObstacle()
    {
        if (wallObstList.Count >= 0)
        {
            ClearObstacles(wallObstList);
        }
    }
    public void ClearIvyObstacle()
    {
        if (ivyObstList.Count >= 0)
        {
            ClearObstacles(ivyObstList);
        }
    }
    public void AddWallObstList(FeatureHandler featureHandler)
    {
        wallObstList.Add(featureHandler);
    }
    public void AddIvyObstList(FeatureHandler featureHandler)
    {
        ivyObstList.Add(featureHandler);
    }
    private void SetWallObstacleTransformValues()
    {
        if (wallObstList.Count==0)
        {
            return;
        }
        for (int i = 0; i < wallObstList.Count; i++)
        {
            wallObstList[i].SetGridPosition(_anglePerRay);
            ObstacleFeature wall = wallObstList[i] as ObstacleFeature;
            wall.SetScale(outerCircleScale);
        }
    }
    
    private void SetIvyObstaclePositionAndRot()
    {
        for (int i = 0; i < ivyObstList.Count; i++)
        {
            PlantHandler obstacledPlant = _allPlantHandlers.Find(p => p.rayIndex == ivyObstList[i].rayIndex && p.circleIndex == ivyObstList[i].circleIndex);
            if (obstacledPlant)
            {
                obstacledPlant.SetIvyObstacle(ivyObstList[i]);

            }
        }
    }

    private void SetLevelCircleData() //Şuanki levelin circle değerlerini set eder.
    {
        circleCount = LCSet.circleData.circleCount;
        rayCount = LCSet.circleData.rayCount;
        gridSize = LCSet.circleData.gridSize;
        firstCircleRatio = LCSet.circleData.firstCircleRatio;
    }

    private void OnDestroy()
    {
        OnGridReady -= SetPlantDatas;
    }

    #endregion

    #region Grid Generation and Management

    /// <summary>
    /// UI'dan gelen değerlerle grid'i yeniden oluşturur.
    /// </summary>
    public void OnSettingsChanged()
    {
        InitStart();
        OnGridReady(LCSet.levelOrders);

    }

    /// <summary>
    /// Mevcut ayarlara göre dairesel grid'i temizler ve yeniden oluşturur.
    /// </summary>
    public void GenerateGrid()
    {
        if (_mainCamera == null) return;

        ClearGrid();

        CalculateGridParameters();

        CreateCircleSprites();
        
        
        _currentRayCount = rayCount;

        if (circleCount <= 0 || _currentRayCount <= 0) return;
        _gridStates = new GridState[circleCount, _currentRayCount];

        CreateCircleParentTransforms();
        
        for (int circleIdx = 0; circleIdx < circleCount; circleIdx++)
        {
            for (int rayIdx = 0; rayIdx < _currentRayCount; rayIdx++)
            {
                // 2. Her hücre için yeni bir GridState nesnesi oluştur
                _gridStates[circleIdx, rayIdx] = new GridState();
                _gridStates[circleIdx, rayIdx].SetInitRayIdx(rayIdx);

#if UNITY_EDITOR
                // CreateTestLog(rayIdx,circleIdx, _gridStates[circleIdx, rayIdx]);
#endif
                // Obje oluşturma ve konumlandırma
                Vector3 position = GetPositionForGridCoordinates(circleIdx, rayIdx);
                GameObject plantInstance = Instantiate(_plantPrefab,_gridParent);
                plantInstance.name = $"Plant_{circleIdx}-{rayIdx}";
                plantInstance.transform.SetParent(circleParents[circleIdx]);
                plantInstance.transform.localPosition = position;
                // Obje rotasyonunu ayarla
                plantInstance.transform.rotation = GetRotationTowardsCenter(plantInstance.transform.position);
                

                if (circleIdx == circleCount-1)
                {
                   RayIndexHolder indexHolder = Instantiate(rayIndexHolder, _gridParent);
                    indexHolder.name = $"InitIndex{rayIdx}";
                    indexHolder.initRayIndex = rayIdx;
                    indexHolder.rayIndex = rayIdx;
                    indexHolder.transform.SetParent(circleParents[circleIdx]);
                    indexHolder.transform.localPosition = position;
                    rayIndexesList.Add(indexHolder);

                }
                // PlantHandler'ı al ve ayarla
                var handler = plantInstance.GetComponent<PlantHandler>();
                if (handler != null)
                {

                    handler.SetAsGridObejct(this, rayIdx, circleIdx);
                    _allPlantHandlers.Add(handler);
                    _gridStates[circleIdx, rayIdx].SetOccupyingPlant(handler) ;
                    if (circleIdx==circleCount-1)
                    {
                        outerCirclePlants.Add(handler);
                        handler.SetSelectable(true);
                    }
                }
            }
        }

        SetIvyObstaclePositionAndRot();
        SetWallObstacleTransformValues();

        // En dış çemberi döndürme kontrolcüsüne ata
        if (circleCount > 0)
        {
             outerCircle = circleParents[circleCount - 1];  // en dış çemberi transforma atar.
            _rotateController.SetCircleTransformAndRotateAngle(outerCircle, _anglePerRay);  // Ui inputta döndürelecek circle'ı set eder.
        }
    }
    private void CreateTestLog(int ray, int cirlce, GridState state)
    {
        GridLogTest temp = Instantiate(_gridTest, _gridTestParent);
        temp.state = state;
        temp.SetText("Grid[" + cirlce + "," + ray + "]");
    }

    /// <summary>
    /// Grid'i oluşturan tüm objeleri temizler.
    /// </summary>
    private void ClearGrid()
    {
        foreach (Transform child in _gridParent)
        {
            Destroy(child.gameObject);
        }
        _allPlantHandlers.Clear();
        // --- YENİ EKLENEN KISIM ---
        if (_circleVisualsParent != null)
        {
            foreach (Transform child in _circleVisualsParent)
            {
                Destroy(child.gameObject);
            }
        }
        // --- YENİ KISIM SONU ---
    }

    private void CreateCircleSprites()
    {
        if (_circleSpritePrefab != null && _circleVisualsParent != null)
        {
            // Daireleri oluştur (içten dışa doğru)
            for (int i = 0; i < circleCount; i++)
            {
                // 1. Objeyi oluştur ve parent'a ata
                GameObject circleInstance = Instantiate(_circleSpritePrefab, _circleVisualsParent);
                circleInstance.name = $"Circle_Visual_{i}";
                // Pozisyonunu parent'ın merkezi yap
                circleInstance.transform.localPosition = Vector3.zero;

                // 2. Yarıçapı hesapla
                float radius = _currentFirstRadius + (_currentRadiusOffset * (i + 1));

                // 3. Scale (Ölçek) ayarla
                // Sprite'ınız 1x1 birimlik bir daire ise (Unity'nin varsayılanı gibi),
                // scale = çap (diameter) olmalıdır. Çap = yarıçap * 2.
                float diameter = radius ;
                diameter = diameter * (1 + i * percentForCircleScale);
                circleInstance.transform.localScale = new Vector3(diameter, diameter, 1f);
                outerCircleScale = circleInstance.transform.localScale.x;
                // 4. SpriteRenderer bileşenini al
                SpriteRenderer sr = circleInstance.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    // 5. Rengi ata
                    //if (_circleColors.Length > i)
                    //{
                    //    sr.color = _circleColors[i];
                    //}
                    if (_circleColors.Length > i)
                    {
                        sr.sprite = _circleSprites[i];
                    }

                    // 6. ÇOK ÖNEMLİ: Sorting Order (Sıralama Katmanı)
                    // En içteki çemberin (i=0) en üstte görünmesi gerekir.
                    // Yüksek Sorting Order değeri, daha üstte çizer.
                    // i=0 için -> circleCount
                    // i=1 için -> circleCount - 1
                    // ...
                    sr.sortingOrder = -i;
                }
            }
        }

    }
    private void CreateCircleParentTransforms()
    {
        // Her çember için bir parent obje oluşturarak hiyerarşiyi düzenli tutuyoruz.
        circleParents = new Transform[circleCount];
        for (int i = 0; i < circleCount; i++)
        {
            var circleParentObj = new GameObject($"Circle_{i}");

            circleParents[i] = circleParentObj.transform;
            circleParents[i].SetParent(_gridParent);
            circleParents[i].transform.localScale = Vector3.one;
            circleParents[i].transform.localPosition = Vector3.zero;
            // SetCircleSprites(i);
        }
        
    }

    public void UpdateOuterCirclePlantsIndex()
    {
        // Güvenlik kontrolü: Hiç çember yoksa devam etme.
        if (circleCount <= 0) return;

        int outerCircleIdx = circleCount - 1;
       
        // 1) Temizle — tüm geçerli sütunları temizle (gridColumnCount kullanmak daha güvenli)
        for (int i = 0; i < _currentRayCount; i++)
        {
            if (_gridStates[outerCircleIdx, i] == null) Debug.Log("_gridState null");
            _gridStates[outerCircleIdx, i].SetOccupyingPlant(null);
            _gridStates[outerCircleIdx, i].UpdateRayIndex(_currentRayCount, _anglePerRay, outerCircle.eulerAngles.z);

        }
        for (int i = 0; i < rayIndexesList.Count; i++)
        {
            rayIndexesList[i].UpdateRayIndex(_currentRayCount, _anglePerRay, outerCircle.eulerAngles.z);

        }

        // 2. ADIM: Şimdi, var olan bitkileri bul.
        var plantsOnOuterCircle = _allPlantHandlers.FindAll(p => p.circleIndex == outerCircleIdx);
       

        foreach (var plant in plantsOnOuterCircle)
            {
                // Bu metot bitkinin kendi içindeki rayIndex'ini günceller.
            plant.UpdateRayIndex(_currentRayCount, _anglePerRay, outerCircle.eulerAngles.z);
            // Güvenlik: rayIndex'in geçerli aralıkta olduğundan emin ol
//            Debug.Log("plant ray index" + plant.rayIndex);
            _gridStates[outerCircleIdx, plant.rayIndex].SetOccupyingPlant(plant);
         }

       
        for (int i = 0; i < _currentRayCount; i++)
        {
            var cell = _gridStates[outerCircleIdx, i];
            string occ = (cell != null && cell.OccupyingPlant != null) ? cell.OccupyingPlant.name : "EMPTY";
            //Debug.Log($"Outer[{outerCircleIdx},{i}] => {occ} , InitRayIdx: {cell?.InitRayIdx}");
        }
       


        var emptyRay = GetEmptyRayIndicesOnOuterCircle();
        if (emptyRay.Count != 0)
        {
            _rotateController.RotationAvailable(false);
            for (int i = 0; i < emptyRay.Count; i++)
            {
              var initIndex=  rayIndexesList.Find(p => p.rayIndex == emptyRay[i]).initRayIndex;
               // Debug.Log($"emptyray: {emptyRay[i]} , _gridstates[{outerCircleIdx},{emptyRay[i]}] init ray index :{_gridStates[outerCircleIdx, emptyRay[i]].InitRayIdx} ");
              StartCoroutine(  MoveToUpperCircle(outerCircleIdx, emptyRay[i], initIndex,false));
            }
        }


      
    }
    /// <summary>
    /// Dış çember üzerinde boş olan tüm pozisyonların (ray'lerin) indekslerini bir liste olarak döndürür.
    /// </summary>
    /// <returns>Boş olan ray indekslerinin bir listesi.</returns>
    public List<int> GetEmptyRayIndicesOnOuterCircle()
    {
        // Boş indeksleri depolayacağımız bir liste oluşturuyoruz.
        List<int> emptyRayIndices = new List<int>();

        // Eğer grid henüz oluşturulmadıysa veya hiç çember yoksa, boş bir liste döndür.
        if (_gridStates == null || circleCount <= 0)
        {
            Debug.LogWarning("GridState mevcut değil veya çember sayısı sıfır. Boş ray aranamıyor.");
            return emptyRayIndices; // Boş listeyi döndür
        }

        int outerCircleIndex = circleCount - 1;

        // Dış çemberdeki tüm ray'leri (sütunları) tek tek kontrol et.
        for (int rayIndex = 0; rayIndex < _currentRayCount; rayIndex++)
        {
            // İlgili grid hücresinin durumunu al.
            GridState currentState = _gridStates[outerCircleIndex, rayIndex];

            // Hücrenin "dolu olmadığını" (yani içinde bir bitki olmadığını) kontrol et.
            if (currentState == null || !currentState.IsOccupied) // IsOccupied property'si 'OccupyingPlant != null' kontrolü yapar.
            {
                // Eğer boşsa, bu ray'in indeksini listemize ekle.
                emptyRayIndices.Add(rayIndex);
            }
        }

        // Topladığımız boş ray indekslerinin listesini döndür.
        return emptyRayIndices;
    }
    #endregion

    #region Calculations and Helpers

    /// <summary>
    /// Slider değerlerine göre grid'in yarıçap ve ofset gibi temel parametrelerini hesaplar.
    /// </summary>
    private void CalculateGridParameters()
    {
        //float maxRadiusInWorldUnits = CalculateMaxRadius();
        //float outerRadius = maxRadiusInWorldUnits * gridSize;
        float outerRadius = gridSize;
        _currentFirstRadius = outerRadius * firstCircleRatio;

        _currentRadiusOffset = 0;
        if (circleCount > 1)
        {
            _currentRadiusOffset = (outerRadius - _currentFirstRadius) / (circleCount - 1);
        }

        
        _anglePerRay = 360f / rayCount;
    }
  

    /// <summary>
    /// Verilen grid koordinatları (çember ve ışın indeksi) için dünya uzayındaki pozisyonu hesaplar.
    /// KOD TEKRARINI ÖNLER.
    /// </summary>
    /// <param name="circleIndex">Çember indeksi (0'dan başlar)</param>
    /// <param name="rayIndex">Işın indeksi (0'dan başlar)</param>
    /// <returns>Hesaplanan Vector3 pozisyonu</returns>
    public Vector3 GetPositionForGridCoordinates(int circleIndex, int rayIndex)
    {
        float radius = _currentFirstRadius + (_currentRadiusOffset * circleIndex);
        radius = radius * (1 + circleIndex * percentForCircleScale);
        float angleInRad = (rayIndex * _anglePerRay) * Mathf.Deg2Rad;

        float x = radius * Mathf.Cos(angleInRad);
        float y = radius * Mathf.Sin(angleInRad);

        // Pozisyonu grid parent'ına göreceli hesapla
        return  new Vector3(x, y, 0);
    }
    



    /// <summary>
    /// Bir objenin merkezden dışarıya doğru bakmasını sağlayan rotasyonu hesaplar.
    /// </summary>
    private Quaternion GetRotationTowardsCenter(Vector3 position)
    {
        Vector3 directionToCenter = position - _gridParent.position;

        // 2. Bu yön vektörünün açısını hesapla.
        //    Mathf.Atan2(y, x) bize radyan cinsinden açıyı verir, bunu dereceye çeviriyoruz.
        float angle = Mathf.Atan2(directionToCenter.y, directionToCenter.x) * Mathf.Rad2Deg;

        // 3. Sprite'ın 'yukarı' yönünü (Y ekseni) bu açıya denk getirmek için 90 derece çıkar.
        //    (Çünkü 0 derecelik bir rotasyon, objenin 'sağ' yönünü (X ekseni) hedefe baktırır)
        return  Quaternion.Euler(0f, 0f, angle - 90f);

       
    }

    /// <summary>
    /// Ekran boyutuna göre grid'in olabileceği maksimum yarıçapı hesaplar.
    /// </summary>
    private float CalculateMaxRadius()
    {
        float halfScreenSizeWorld;
        if (_mainCamera.orthographic)
        {
            float screenHeightWorld = _mainCamera.orthographicSize;
            float screenWidthWorld = screenHeightWorld * _mainCamera.aspect;
            halfScreenSizeWorld = Mathf.Min(screenWidthWorld, screenHeightWorld);
        }
        else // Perspective
        {
            float distanceToGrid = Mathf.Abs(_gridParent.position.z - _mainCamera.transform.position.z);
            Vector3 centerPoint = _mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, distanceToGrid));
            Vector3 rightPoint = _mainCamera.ViewportToWorldPoint(new Vector3(1f, 0.5f, distanceToGrid));
            Vector3 topPoint = _mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 1f, distanceToGrid));

            float screenWidthWorld = Vector3.Distance(centerPoint, rightPoint);
            float screenHeightWorld = Vector3.Distance(centerPoint, topPoint);
            halfScreenSizeWorld = Mathf.Min(screenWidthWorld, screenHeightWorld);
        }
        return halfScreenSizeWorld * _screenCoverage;
    }


    #endregion

    #region Game Logic

    public int MovingPlantCount = 0;
    /// <summary>
    /// Bir bitkiye tıklandığında çağrılır. İlgili sütunu yeniden düzenler.
    /// Bu metodun PlantHandler tarafından çağrılması beklenir.
    /// </summary>
    public void OnPlantClicked(PlantHandler clickedPlant)
    {

        int rayIndex = clickedPlant.rayIndex;
        int circleIndex = clickedPlant.circleIndex;

        // Veri modelini güncelle: Tıklanan hücre artık boş.
        _gridStates[circleIndex, rayIndex].SetOccupyingPlant(null);
        // Objeyi listeden ve sahneden kaldır
        _allPlantHandlers.Remove(clickedPlant);
        outerCirclePlants.Remove(clickedPlant);
        // Destroy(clickedPlant.gameObject);

      StartCoroutine(  MoveToUpperCircle(circleIndex, rayIndex, clickedPlant.InitRayIndex,true));
        
    }
    IEnumerator MoveToUpperCircle(int circleIndex,int rayIndex,int initRayIndex, bool isPlantClicked)
    {
        int shiftingCount = 0;
        // Tıklanan hücrenin içinden en dışa doğru diğer hücreleri kaydır.
        // (circleIndex'i daha küçük olanları bir dışa taşı)
        for (int c = circleIndex - 1; c >= 0; c--)
        {
            GridState stateToMove = _gridStates[c, rayIndex];
            if (stateToMove.IsOccupied)
            {
                PlantHandler plantToMove = stateToMove.OccupyingPlant;
                if (!plantToMove.CanMove)
                {
                    plantToMove.RemoveIvy();

                    yield return new WaitForSeconds(.6f);
                }
                //if (isPlantClicked)
                //{
                //    if (!plantToMove.CanMove)
                //    {
                //        plantToMove.RemoveIvy();

                //        yield return new WaitForSeconds(.6f);
                //    }
                //}
                //else
                //{
                //    if (!plantToMove.CanMove)
                //    {
                //        yield break;
                //    }
                //}
               
               // Debug.Log($"_gridStates {c},{rayIndex}");
                if (!_gridStates[c + 1, rayIndex].IsOccupied)
                {
                    _gridStates[c + 1, rayIndex].SetOccupyingPlant(plantToMove);
                    _gridStates[c, rayIndex].SetOccupyingPlant(null);
                }
                else
                {
                    Debug.LogWarning($"Hedef hücre zaten dolu: [{c + 1},{rayIndex}]");
                }

                // 2. BİTKİNİN KENDİ BİLGİSİNİ GÜNCELLE
                plantToMove.circleIndex++;
                plantToMove.SetInitRayIndex(initRayIndex);


                // 3. GÖRSELİ (POZİSYONU) GÜNCELLE
                Vector3 newPosition = GetPositionForGridCoordinates(plantToMove.circleIndex, plantToMove.rayIndex);
                plantToMove.UpdatePlantByCircleIndex(plantToMove.circleIndex, 0.2f);
                if (plantToMove)
                {
                    shiftingCount++;
                }
               StartCoroutine(MoveToPosition(plantToMove, newPosition, 0.2f));
            }
            

            
        }
         yield return new WaitForSeconds(.2f*shiftingCount + 0.1f);

        if (isPlantClicked)
        {

            MovingPlantCount--;
           // Mathf.Clamp(movingPlantCount, 0, 100);
           // Debug.Log("moving plan coutn : " + MovingPlantCount)
                ;
            if (MovingPlantCount == 0)
            {
                
                _rotateController.RotationAvailable(true);

            }
        }
        else
        {
          //  Debug.Log("Dönüşten izin verdi");
            _rotateController.RotationAvailable(true);

        }




    }

    private IEnumerator MoveToPosition(PlantHandler plantToMove, Vector3 targetPos, float duration)
    {
        if (plantToMove)
        {
            Transform objectToMove = plantToMove.transform;
        
            float timer = 0;
            Vector3 startPos = objectToMove.localPosition;
            plantToMove.PlayMoveSound();
            while (timer < duration)
            {
                timer += Time.deltaTime;
                float t = timer / duration;
                t = t * t * (3f - 2f * t); // Smoothstep interpolasyonu
                if (objectToMove != null)
                    objectToMove.localPosition = Vector3.Lerp(startPos, targetPos, t);
                yield return null;
            }

            if (objectToMove != null)
                objectToMove.localPosition = targetPos;

            if (plantToMove.circleIndex == circleCount - 1)
            {
                plantToMove.transform.SetParent(outerCircle);
                plantToMove.SetSelectable(true);

            }

        }
        

    }

    // Veri doldurma ve karıştırma metodları
    public void SetPlantDatas(List<OrderData> orderDatas)
    {
        // Bu kısım büyük ölçüde aynı kalabilir, çünkü oyun mantığına özel.
        // Sadece isimler daha anlaşılır hale getirilebilir.
        List<PlantData> allPlantDatas = new();
        foreach (var orderData in orderDatas)
        {
            for (int j = 0; j < 3; j++) // Bu '3' sihirli bir sayı, ne anlama geldiği belirsiz.
            {
                allPlantDatas.Add(orderData.orderPlant);
            }
        }

        ShuffleList(allPlantDatas);

        for (int i = 0; i < _allPlantHandlers.Count; i++)
        {
            if (i < allPlantDatas.Count)
            {
                _allPlantHandlers[i].Initialize(allPlantDatas[i],LCSet.plantInitScaleX,LCSet.plantScaleOffset);
                _allPlantHandlers[i].UpdatePlantByCircleIndex(_allPlantHandlers[i].circleIndex, 0);

            }
            else
            {
                Debug.LogWarning($"Yeterli PlantData yok. Plant {i} için veri atanamadı.");
            }
        }
    }

    private void ShuffleList<T>(List<T> list)
    {
        // System.Random'ı her seferinde oluşturmak yerine statik bir örnek kullanmak daha iyidir.
        // Ama bu küçük bir proje için büyük bir sorun teşkil etmez.
        System.Random rng = new System.Random();
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            (list[k], list[n]) = (list[n], list[k]); // Modern C# ile daha temiz swap
        }
    }

    public void AddToGrid(PlantHandler plant)
    {
        GridState availableGrid = null;
        int circleInd = 0;
        int rayInd = 0;
        for (int c = circleCount - 1; c >= 0; c--)
        {
            for (int i = 0; i < _currentRayCount; i++)
            {
                if (!_gridStates[c, i].IsOccupied)
                {
                    circleInd = c;
                    rayInd = i;
                    //Debug.Log($"circle index : {c}, ray index : {i}");
                    availableGrid = _gridStates[c, i];
                   
                    break;
                }
            }
            if (availableGrid !=null)
            {
                break;
            }
        }
        if (availableGrid == null)
        {
           // Debug.Log("available grid yok");
            return;
        }
        availableGrid.SetOccupyingPlant(plant);
        Vector3 position = GetPositionForGridCoordinates(circleInd, rayInd);
        plant.name = $"Plant_{circleInd}-{rayInd}";

        plant.transform.SetParent(circleParents[circleInd]);
        plant.transform.localPosition = position;

        // Obje rotasyonunu ayarla
        plant.transform.rotation = GetRotationTowardsCenter(plant.transform.position);

        plant.SetAsGridObejct(this, rayInd, circleInd);
        _allPlantHandlers.Add(plant);
        if (circleInd == circleCount - 1)
        {
            outerCirclePlants.Add(plant);
            plant.SetSelectable(true);
        }

    }
    
    #endregion
}
[Serializable]
public class GridState
{
    // Bu koordinatlar artık gereksiz çünkü dizinin kendisi bu bilgiyi tutacak.
    // public int rayIndex;
    // public int circleIndex;

    // Hücrenin dolu olup olmadığını bu referansın null olup olmamasına göre anlayacağız.
    public PlantHandler OccupyingPlant { get; private set; }

    // Artık bu property'yi kullanabiliriz.
    public bool IsOccupied => OccupyingPlant != null;
    private int ownRayIndx;
    private int initRayIdx;
    public int InitRayIdx => initRayIdx;
    public void SetInitRayIdx(int initRayIndex)
    {
        ownRayIndx = initRayIndex;
        initRayIdx = initRayIndex;
    }
    public void UpdateRayIndex(int totalRayLine, float angleStep, float currentAngle)
    {
        int addedIndex = Mathf.RoundToInt(currentAngle / angleStep);
        initRayIdx = (ownRayIndx + addedIndex + totalRayLine) % totalRayLine;
    }
    public GridState()
    {
        OccupyingPlant = null;
    }

    public void SetOccupyingPlant(PlantHandler occupiedPlant)
    {
        if (OccupyingPlant!=null)
        {
            OccupyingPlant = null;
        }
        OccupyingPlant = occupiedPlant;
    }
}