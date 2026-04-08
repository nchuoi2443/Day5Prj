using UnityEngine;
using UnityEngine.UI;

public class ScrollStretch : MonoBehaviour
{
    [SerializeField] private ScrollRect scrollRect;

    [Header("References (Wrappers)")]
    [SerializeField] private RectTransform headerWrapper;
    [SerializeField] private RectTransform footerWrapper;

    [Header("Config")]
    [SerializeField] private float stretchMultiplier = 0.4f;
    [SerializeField] private float maxStretch = 250f;
    [SerializeField] private float maxOverscroll = 120f;

    private LayoutElement headerLE;
    private LayoutElement footerLE;
    private float headerOriginalHeight;
    private float footerOriginalHeight;

    private RectTransform content;
    private RectTransform viewport;

    private const float HeightEpsilon = 0.1f;
    private const float PositionEpsilon = 0.1f;

    void Awake()
    {
        content = scrollRect.content;
        viewport = scrollRect.viewport;

        headerLE = headerWrapper.GetComponent<LayoutElement>();
        footerLE = footerWrapper.GetComponent<LayoutElement>();

        headerOriginalHeight = headerLE.preferredHeight;
        footerOriginalHeight = footerLE.preferredHeight;

        scrollRect.movementType = ScrollRect.MovementType.Elastic;

        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
    }

    void LateUpdate()
    {
        HandleOverscrollAndStretch();
    }

    void HandleOverscrollAndStretch()
    {
        float viewportHeight = viewport.rect.height;
        float contentHeight = LayoutUtility.GetPreferredHeight(content);
        float maxScroll = Mathf.Max(0f, contentHeight - viewportHeight);

        float offset = content.anchoredPosition.y;

        float minY = -maxOverscroll;
        float maxY = maxScroll + maxOverscroll;

        bool needsRebuild = false;

        // Hard limit overscroll range
        if (offset < minY)
        {
            content.anchoredPosition = new Vector2(content.anchoredPosition.x, minY);
            scrollRect.StopMovement();
            offset = minY;
        }
        else if (offset > maxY)
        {
            content.anchoredPosition = new Vector2(content.anchoredPosition.x, maxY);
            scrollRect.StopMovement();
            offset = maxY;
        }

        // Top stretch
        if (offset < 0f)
        {
            float overscroll = Mathf.Min(-offset, maxOverscroll);
            float stretch = CalculateStretch(overscroll);
            needsRebuild |= ApplyHeightIfNeeded(headerLE, headerOriginalHeight + stretch);
        }
        else
        {
            needsRebuild |= ApplyHeightIfNeeded(headerLE, headerOriginalHeight);
        }

        // Bottom stretch
        if (offset > maxScroll)
        {
            float overscroll = Mathf.Min(offset - maxScroll, maxOverscroll);
            float stretch = CalculateStretch(overscroll);
            needsRebuild |= ApplyHeightIfNeeded(footerLE, footerOriginalHeight + stretch);
        }
        else
        {
            needsRebuild |= ApplyHeightIfNeeded(footerLE, footerOriginalHeight);
        }

        if (needsRebuild)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
        }
    }

    float CalculateStretch(float overscroll)
    {
        float clamped = Mathf.Min(overscroll, maxOverscroll);
        return Mathf.Min(Mathf.Pow(clamped, 0.85f) * stretchMultiplier, maxStretch);
    }

    bool ApplyHeightIfNeeded(LayoutElement le, float newHeight)
    {
        if (Mathf.Abs(le.preferredHeight - newHeight) <= HeightEpsilon) return false;
        le.preferredHeight = newHeight;
        return true;
    }

    void SetContentYIfNeeded(float y)
    {
        float currentY = content.anchoredPosition.y;
        if (Mathf.Abs(currentY - y) <= PositionEpsilon) return;

        content.anchoredPosition = new Vector2(content.anchoredPosition.x, y);
    }
}