using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseFollowerHand : MonoBehaviour
{
    private Camera mainCamera;
    private float objectZDepth;

    void Start()
    {
        // Ana kamerayı bul ve referans al
        mainCamera = Camera.main;

        // Objenin Z derinliğini kameranın ekran koordinat sistemine göre al.
        // Bu, objenin kameraya olan mesafesini oyun boyunca sabit tutar.
        objectZDepth = mainCamera.WorldToScreenPoint(transform.position).z;
    }

    void Update()
    {
        // 1. Mouse'un mevcut ekran pozisyonunu al (x, y)
        Vector3 mousePosition = Input.mousePosition;

        // 2. Mouse pozisyonunu ekran sınırları içinde kısıtla (Clamp)
        // X ekseni için: 0 (sol kenar) ile Screen.width (sağ kenar) arası
        mousePosition.x = Mathf.Clamp(mousePosition.x, 0f, Screen.width);

        // Y ekseni için: 0 (alt kenar) ile Screen.height (üst kenar) arası
        mousePosition.y = Mathf.Clamp(mousePosition.y, 0f, Screen.height);

        // 3. Kısıtlanmış x, y pozisyonuna objenin orijinal Z derinliğini ekle
        // Bu, 3D dünyada doğru derinlikte olmasını sağlar.
        Vector3 screenPosWithDepth = new Vector3(mousePosition.x, mousePosition.y, objectZDepth);

        // 4. Bu 3D ekran pozisyonunu Dünya (World) koordinatlarına çevir
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(screenPosWithDepth);

        // 5. Objenin pozisyonunu bu yeni dünya pozisyonu olarak güncelle
        transform.position = worldPosition;
    }
}
