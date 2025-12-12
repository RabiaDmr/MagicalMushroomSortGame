using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RayIndexHolder : MonoBehaviour
{
    public int initRayIndex;
    public int rayIndex;

    public TextMeshProUGUI text;

    private void Awake()
    {
#if UNITY_EDITOR
       // text.gameObject.SetActive(true);
#endif
    }
    private void Update()
    {
        text.text = initRayIndex.ToString();
    }

    public void UpdateRayIndex(int totalRayLine, float angleStep, float currentAngle)
    {
        //int addedIndex = (int)(currentAngle / angleStep);
        //int divider = initRayIndex + addedIndex;

        //Debug.Log(gameObject.name + ", init ray index : " + initRayIndex + ", added index : " + addedIndex);
        //rayIndex = divider % totalRayLine;

        int addedIndex = Mathf.RoundToInt(currentAngle / angleStep);
        rayIndex = (initRayIndex + addedIndex + totalRayLine) % totalRayLine;
    }
}
