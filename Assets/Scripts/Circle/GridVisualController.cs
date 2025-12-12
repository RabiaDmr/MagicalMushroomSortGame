//using UnityEngine;
//using System.Collections.Generic;

//[RequireComponent(typeof(Renderer))]
//public class GridVisualController : MonoBehaviour
//{
//    [Tooltip("Sahnedeki CircularGrid objesini buraya sürükleyin.")]
//    public CircularGrid circularGrid;

//    [Tooltip("Resimdeki gibi çember renkleri (içten dışa doğru).")]
//    public Color[] circleColors; // Örn: [0]=Tan, [1]=Green, [2]=Brown

//    [Tooltip("Tüm çemberlerin dışındaki varsayılan renk.")]
//    public Color backgroundColor = new Color(0, 0, 0, 0); // Şeffaf

//    private Material _gridMaterial; // Shader'ın atandığı malzeme

//    // Shader'a gönderirken kullanacağımız ID'ler (performans için)
//    private static readonly int CircleCountID = Shader.PropertyToID("_CircleCount");
//    private static readonly int RadiiID = Shader.PropertyToID("_Radii");
//    private static readonly int ColorsID = Shader.PropertyToID("_Colors");
//    private static readonly int BackgroundColorID = Shader.PropertyToID("_BackgroundColor");

//    private static readonly int CenterID = Shader.PropertyToID("_GridCenter");

//    void Start()
//    {
//        // Renderer'dan malzemenin bir kopyasını al (diğer objeleri etkilememek için)
//        _gridMaterial = GetComponent<Renderer>().material;

//        if (circularGrid == null)
//        {
//            Debug.LogError("CircularGrid referansı atanmamış!", this);
//            return;
//        }

//        // CircularGrid'in ayarları değiştiğinde shader'ı güncellemek için event'e abone ol.
//        // Bu event'i bir sonraki adımda CircularGrid.cs'e ekleyeceğiz.
//        circularGrid.OnGridParametersCalculated += UpdateShaderProperties;

//        // Başlangıçta bir kez çalıştır
//        UpdateShaderProperties();
//    }

//    private void OnDestroy()
//    {
//        // Event aboneliğini kaldır
//        if (circularGrid != null)
//        {
//            circularGrid.OnGridParametersCalculated -= UpdateShaderProperties;
//        }
//    }

//    /// <summary>
//    /// CircularGrid'den güncel verileri alır ve shader'a gönderir.
//    /// </summary>
//    public void UpdateShaderProperties()
//    {
//        if (circularGrid == null || _gridMaterial == null) return;

//        int count = circularGrid.CircleCount;
//        if (count == 0) return;

//        // Shader'daki 10'luk dizi limitini aşmamak için kontrol
//        if (count > 10)
//        {
//            Debug.LogWarning("Çember sayısı shader limitini (10) aşıyor!");
//            count = 10;
//        }

//        // CircularGrid'den yarıçap bilgilerini al (bunları bir sonraki adımda public yapacağız)
//        float firstRadius = circularGrid.CurrentFirstRadius;
//        float radiusOffset = circularGrid.CurrentRadiusOffset;

//        // Shader'a göndereceğimiz dizileri hazırla
//        float[] radii = new float[10]; // Her zaman 10 elemanlı olmalı
//        Vector4[] colors = new Vector4[10]; // Shader'da Color[] yerine Vector4[] beklenir

//        for (int i = 0; i < count; i++)
//        {
//            // Yarıçapı hesapla
//            radii[i] = firstRadius + (radiusOffset * i);

//            // Rengi ata (Inspector'da yeterli renk yoksa sonuncuyu kullan)
//            if (circleColors.Length > 0)
//            {
//                colors[i] = circleColors[Mathf.Min(i, circleColors.Length - 1)];
//            }
//        }

//        // Verileri shader'a gönder
//        _gridMaterial.SetInt(CircleCountID, count);
//        _gridMaterial.SetFloatArray(RadiiID, radii);
//        _gridMaterial.SetVectorArray(ColorsID, colors); // Renkler Vector4 dizisi olarak gönderilir
//        _gridMaterial.SetColor(BackgroundColorID, backgroundColor);

//        _gridMaterial.SetVector(CenterID, circularGrid.transform.position);
//    }
//}