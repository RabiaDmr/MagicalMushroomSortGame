using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CameraMoveForCpi : MonoBehaviour
{
    public GameObject hand;
    private void Start()
    {
        hand.SetActive(false);
    }
    public void CameraMove()
    {
        Camera.main.orthographicSize = .4f;
        Camera.main.transform.DOMoveY(-1.53f, 0);
        Camera.main.DOOrthoSize(5.9f, 4f);
        Camera.main.transform.DOMoveY(0, 1f).SetDelay(3f).OnComplete(()=>hand.SetActive(true));
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            CameraMove();
        }
    }
}
