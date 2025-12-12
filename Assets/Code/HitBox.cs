        using System;
        using System.Collections;
        using System.Collections.Generic;
        using UnityEngine;


public class HitBox : MonoBehaviour
{
    // Bu hitbox'ın grid'deki koordinatları
    public int rayIndex;   // Hangi ışın (sütun) üzerinde olduğu
    public int circleIndex; // Hangi çember (satır) üzerinde olduğu

    // Ana grid script'ine referans
    private CircularGrid _mainGrid;

    // Bu hitbox'ı kuran ana metot
    public void Initialize(CircularGrid grid, int rIndex, int cIndex)
    {
        _mainGrid = grid;
        rayIndex = rIndex;
        circleIndex = cIndex;
    }

    // Fare ile üzerine tıklandığında bu metot otomatik olarak çalışır.
    // Bu metodun çalışması için objede bir Collider bileşeni olması GEREKİR.
    private void OnMouseDown()
    {
        // Eğer bir grid'e bağlıysa, tıklandığını haber ver.
        if (_mainGrid != null)
        {
          //  _mainGrid.OnHitboxClicked(rayIndex, circleIndex);
        }
    }
}