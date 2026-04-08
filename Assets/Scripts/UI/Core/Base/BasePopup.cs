using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BasePopup : BaseUIElement
{
    protected Image Overlay;
    protected RectTransform Container;
    private Sequence _animationSequence;

    public override void Init()
    {
        base.Init();
        var overlayTransform = transform.Find("Overlay");
        if (overlayTransform != null)
        {
            Overlay = overlayTransform.GetComponent<Image>();
        }
        var containerTransform = transform.Find("Container");
        if (containerTransform != null)
        {
            Container = containerTransform.GetComponent<RectTransform>();
        }
        if (Overlay != null)
        {
            Overlay.raycastTarget = true;
        }
    }

    public override void Show(object data)
    {
        base.Show(data);
        if (_animationSequence != null) return;
        this.CanvasGroup.blocksRaycasts = true;
        _animationSequence = CreateShowAnimation();
        _animationSequence.OnComplete(() =>
        {
            OnShowed();
            _animationSequence = null;
        });
    }

    public override void Hide()
    {
        if (_animationSequence != null) return;
        this.CanvasGroup.blocksRaycasts = false;
        _animationSequence = CreateHideAnimation();
        _animationSequence.OnComplete(() =>
        {
            base.Hide();
            OnHidded();
            _animationSequence = null;
        });
    }

    public virtual Sequence CreateShowAnimation()
    {
        Overlay.color = new Color(Overlay.color.r, Overlay.color.g, Overlay.color.b, 0);
        Container.anchoredPosition = new Vector2(-Screen.width / 2 - Container.rect.width, 0);
        var seq = DOTween.Sequence();
        seq.Join(Container.DOAnchorPosX(0, 0.3f).SetEase(Ease.OutCubic));
        seq.Join(Overlay.DOFade(0.95f, 0.3f));
        return seq;
    }

    public virtual Sequence CreateHideAnimation()
    {
        var seq = DOTween.Sequence();
        seq.Join(Overlay.DOFade(0f, 0.3f));
        seq.Join(Container.DOAnchorPosX(-Screen.width / 2 - Container.rect.width, 0.3f).SetEase(Ease.InCubic));
        return seq;
    }
    public virtual void OnHidded()
    {

    }
    public virtual void OnShowed()
    {

    }
}
