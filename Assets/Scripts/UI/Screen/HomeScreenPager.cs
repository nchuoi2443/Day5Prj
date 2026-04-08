using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HomeScreenPager : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform content;
    [SerializeField] private RectTransform viewport;
    [SerializeField] private List<RectTransform> pages = new List<RectTransform>();

    [Header("Snap")]
    [SerializeField] private float snapDuration = 0.25f;
    [SerializeField] private float swipeThreshold = 50f;

    private int currentIndex = 1;
    private float pageWidth;
    private float dragStartX;
    private Tween snapTween;
    private HorizontalLayoutGroup horizontalLayout;

    public event Action<int> OnPageChanged;
    public int CurrentIndex => currentIndex;

    private void Awake()
    {
        content = scrollRect.content;
        viewport = scrollRect.viewport;

        horizontalLayout = content.GetComponent<HorizontalLayoutGroup>();

        RecalculatePageWidth();
        ApplyPageSizes();
    }

    private void Start()
    {
        currentIndex = Mathf.Clamp(currentIndex, 0, pages.Count - 1);

        GoToPage(currentIndex, true, false);
    }   

    private void OnRectTransformDimensionsChange()
    {
        RecalculatePageWidth();
        ApplyPageSizes();
        GoToPage(currentIndex, true, false);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        dragStartX = eventData.position.x;
        snapTween?.Kill();
        snapTween = null;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (pages == null || pages.Count == 0) return;

        float dragDelta = eventData.position.x - dragStartX;
        int targetIndex = currentIndex;

        if (Mathf.Abs(dragDelta) >= swipeThreshold)
        {
            targetIndex = dragDelta < 0 ? currentIndex + 1 : currentIndex - 1;
        }
        else
        {
            targetIndex = GetNearestIndex();
        }

        GoToPage(targetIndex);
    }

    public void GoToPage(int index, bool instant = false)
    {
        GoToPage(index, instant, true);
    }

    private void GoToPage(int index, bool instant, bool notify)
    {
        if (pages == null || pages.Count == 0 || content == null) return;

        index = Mathf.Clamp(index, 0, pages.Count - 1);
        bool changed = currentIndex != index;
        currentIndex = index;

        float targetNormalized = pages.Count <= 1 ? 0f : (float)currentIndex / (pages.Count - 1);

        snapTween?.Kill();
        snapTween = null;

        if (instant)
        {
            if (scrollRect != null)
            {
                scrollRect.horizontalNormalizedPosition = targetNormalized;
            }
        }
        else
        {
            if (scrollRect != null)
            {
                snapTween = DOTween.To(
                        () => scrollRect.horizontalNormalizedPosition,
                        x => scrollRect.horizontalNormalizedPosition = x,
                        targetNormalized,
                        snapDuration)
                    .SetEase(Ease.OutCubic);

                snapTween.OnComplete(() => snapTween = null);
            }
        }

        if (notify && changed)
        {
            OnPageChanged?.Invoke(currentIndex);
        }
    }

    private int GetNearestIndex()
    {
        if (pageWidth <= 0.001f || pages.Count <= 1) return currentIndex;

        if (scrollRect != null)
        {
            float value = scrollRect.horizontalNormalizedPosition * (pages.Count - 1);
            return Mathf.RoundToInt(value);
        }

        float normalized = -content.anchoredPosition.x / pageWidth;
        return Mathf.RoundToInt(normalized);
    }

    private void RecalculatePageWidth()
    {
        if (viewport != null)
        {
            pageWidth = viewport.rect.width;
        }
        else if (scrollRect != null)
        {
            RectTransform rt = scrollRect.transform as RectTransform;
            pageWidth = rt != null ? rt.rect.width : 0f;
        }
    }

    private void ApplyPageSizes()
    {
        if (pages == null || pages.Count == 0 || viewport == null) return;

        float width = viewport.rect.width;
        float height = viewport.rect.height;

        content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width * pages.Count);

        for (int i = 0; i < pages.Count; i++)
        {
            RectTransform page = pages[i];
            if (page == null) continue;

            page.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            page.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);

            LayoutElement layout = page.GetComponent<LayoutElement>();
            if (layout == null)
            {
                layout = page.gameObject.AddComponent<LayoutElement>();
            }

            layout.preferredWidth = width;
            layout.preferredHeight = height;
            layout.flexibleWidth = 0f;
            layout.flexibleHeight = 0f;

        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
    }
}
