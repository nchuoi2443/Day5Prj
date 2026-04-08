using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
[HideReferenceObjectPicker]
public class CustomToggle
{
    public Toggle Toggle;
    public Slider Slider;
    public TextMeshProUGUI Label;
}
public class SettingsPopup : BasePopup
{
    [SerializeField] private Slider _music;
    [SerializeField] private Slider _sfx;
    [SerializeField] private CustomToggle _shake;
    private Tween _shakeTween;

    public override void Init()
    {
        base.Init();
        _music.value = AudioManager.Instance.GetVolumeBG();
        _sfx.value = AudioManager.Instance.GetVolumeSFX();
        _music.onValueChanged.AddListener(value =>
        {
            AudioManager.Instance.SetVolumeBG(value);
        });
        _sfx.onValueChanged.AddListener(value =>
        {
            AudioManager.Instance.SetVolumeSFX(value);
        });
        _shake.Toggle.onValueChanged.AddListener(value =>
        {
            _shakeTween?.Kill();
            _shakeTween = _shake.Slider.DOValue(value ? 1 : 0, 0.1f).SetEase(Ease.Linear);
            _shakeTween.OnComplete(() =>
            {
                _shake.Label.text = value ? "ON" : "OFF";
                _shakeTween = null;
            });
        });
    }
    public override void Show(object data)
    {
        base.Show(data);
        // GameManager.Instance.SetState(GameStateInGame.Pause);
    }
    public void OnContinueClick()
    {
        Hide();
        // GameManager.Instance.SetState(GameStateInGame.Playing);
    }
    public void OnReStartClick()
    {
        DOTween.KillAll();
        Hide();
        // GameManager.Instance.RestartCurrentLevel();
    }
}
