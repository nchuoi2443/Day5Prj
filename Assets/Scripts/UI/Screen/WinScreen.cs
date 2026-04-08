using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class WinScreen : BaseScreen
{
    [SerializeField] private CanvasGroup _container;
    [SerializeField] private Image _overlay;
    public void OnContinueClick()
    {
        DOTween.KillAll();
        Hide();
    }
    public override Sequence CreateShowAnimation()
    {
        _container.blocksRaycasts = false;
        _container.alpha = 0f;
        _overlay.color = new Color(0, 0, 0, 0.1f);
        CanvasGroup.alpha = 1;
        var seq = DOTween.Sequence();
        seq.AppendInterval(2f);
        seq.Append(_overlay.DOFade(0.75f, 0.2f));
        seq.Join(_container.DOFade(1, 0.2f));
        seq.AppendCallback(() =>
        {
            _container.blocksRaycasts = true;
        });
        return seq;
    }
}
