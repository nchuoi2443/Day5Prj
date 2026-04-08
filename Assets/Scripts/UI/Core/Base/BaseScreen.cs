
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BaseScreen : BaseUIElement
{
    private Sequence _animationSequence;

    public override void Init()
    {
        base.Init();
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
        CanvasGroup.alpha = 0;
        var seq = DOTween.Sequence();
        seq.Append(CanvasGroup.DOFade(1f, 0.3f));
        return seq;
    }

    public virtual Sequence CreateHideAnimation()
    {
        var seq = DOTween.Sequence();
        seq.Append(CanvasGroup.DOFade(0f, 0.3f));
        return seq;
    }
    public virtual void OnHidded()
    {

    }
    public virtual void OnShowed()
    {

    }
}
