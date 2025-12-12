using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using DG.Tweening;

public class ScrollPanelController : MonoBehaviour
{
    public Text textCaption;
    public RectTransform scrollContent;

    private void OnDestroy()
    {
        transform.DOKill(true);

    }

    /// <summary>
    /// Open panel
    /// </summary>
    /// <param name="panel"></param>
    public void OpenScrollPanel(Action completeCallBack)
    {
        RectTransform panel = GetComponent<RectTransform>();
        transform.localScale = new Vector3(0, 1, 1);
        if (!panel) return;
        SetControlActivity(false);
        float startX = 0;
        float endX = 1f;
        // Mevcut animasyonları anında tamamlayarak durdur
        transform.DOKill(true);

        // Değeri animasyonla değiştirerek scale'i güncelle
        DOTween.To(() => startX, val => transform.localScale = new Vector3(val, 1, 1), endX, 0.2f)
            .SetEase(Ease.InCubic)
            .OnComplete(() =>
            {
                SetControlActivity(true);
                completeCallBack?.Invoke();
            });

    }

    /// <summary>
    /// Close panel
    /// </summary>
    /// <param name="panel"></param>
    public void CloseScrollPanel(bool destroy, Action completeCallBack)
    {
        RectTransform panel = GetComponent<RectTransform>();
        if (!panel) return;
        SetControlActivity(false);
        float startX = 1;
        float endX = 0f;
        // Bu objeye bağlı mevcut animasyonları anında tamamlayarak durdur
        transform.DOKill(true);

        // Yeni değeri animasyonla değiştirerek scale'i güncelle
        DOTween.To(() => startX, val => transform.localScale = new Vector3(val, 1, 1), endX, 0.2f)
            .SetEase(Ease.InCubic)
            .OnComplete(() =>
            {
        // 'this != null' kontrolü, obje başka bir script tarafından yok edilirse hata vermeyi önler
        if (destroy && this != null)
                {
                    Destroy(gameObject);
                }
                completeCallBack?.Invoke();
            });
    }

    private void SetControlActivity(bool activity)
    {
        Button[] buttons = GetComponentsInChildren<Button>();
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = activity;
        }
    }

}
