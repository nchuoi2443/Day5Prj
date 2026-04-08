using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UISettingPopup : BasePopup
{
    [Header("Toggles / Buttons")]
    [SerializeField] private Toggle toggleNotification;
    [SerializeField] private Slider sliderNotification;
    [SerializeField] private Button btnSound;
    [SerializeField] private Button btnHaptic;
    [SerializeField] private Button btnMusic;
    [SerializeField] private Button btnExit;
    
    [Header("Links")]
    [SerializeField] private Button btnSupport;
    [SerializeField] private Button btnTerms;
    [SerializeField] private Button btnPrivacy;

    [Header("Off Slash Visual")]
    [SerializeField] private Image imgSoundOff;
    [SerializeField] private Image imgHapticOff;
    [SerializeField] private Image imgMusicOff;

    private UserData userData;
    private Tween notificationTween;

    public override void Init()
    {
        base.Init();

        btnSound.onClick.AddListener(OnSoundClicked);
        btnHaptic.onClick.AddListener(OnHapticClicked);
        btnMusic.onClick.AddListener(OnMusicClicked);
        btnExit.onClick.AddListener(OnExitClicked);

        toggleNotification.onValueChanged.AddListener(OnNotificationChanged);
    }

    public override void Show(object data)
    {
        this.gameObject.SetActive(true);
        this._isHide = false;
        this.CanvasGroup.blocksRaycasts = true;

        userData = GameManager.Instance.userData;
        if (userData == null) return;

        toggleNotification.SetIsOnWithoutNotify(userData.notificationOn);
        SetNotificationVisual(userData.notificationOn, false);
        RefreshStateUI();
    }

    private void OnDestroy()
    {
        btnSound.onClick.RemoveListener(OnSoundClicked);
        btnHaptic.onClick.RemoveListener(OnHapticClicked);
        btnMusic.onClick.RemoveListener(OnMusicClicked);
        btnExit.onClick.RemoveListener(OnExitClicked);

        toggleNotification.onValueChanged.RemoveListener(OnNotificationChanged);
        notificationTween?.Kill();
        notificationTween = null;
    }

    private void OnNotificationChanged(bool isOn)
    {
        if (userData == null) return;

        SetNotificationVisual(isOn, true);
        userData.notificationOn = isOn;
        userData.Save();
    }

    private void SetNotificationVisual(bool isOn, bool animate)
    {
        if (sliderNotification == null) return;

        notificationTween?.Kill();
        notificationTween = null;

        if (animate && sliderNotification != null)
        {
            notificationTween = sliderNotification.DOValue(isOn ? 1f : 0f, 0.1f).SetEase(Ease.Linear);
            notificationTween.OnComplete(() =>
            {
                notificationTween = null;
            });
            return;
        }

        if (sliderNotification != null)
        {
            sliderNotification.SetValueWithoutNotify(isOn ? 1f : 0f);
        }
    }

    private void OnSoundClicked()
    {
        if (userData == null) return;
        userData.soundOn = !userData.soundOn;
        userData.Save();
        RefreshStateUI();
    }

    private void OnHapticClicked()
    {
        if (userData == null) return;
        userData.vibrateOn = !userData.vibrateOn;
        userData.Save();
        RefreshStateUI();
    }

    private void OnMusicClicked()
    {
        if (userData == null) return;
        userData.musicOn = !userData.musicOn;
        userData.Save();
        RefreshStateUI();
    }

    private void RefreshStateUI()
    {
        SetOffSlashUI(imgSoundOff, userData.soundOn);
        SetOffSlashUI(imgHapticOff, userData.vibrateOn);
        SetOffSlashUI(imgMusicOff, userData.musicOn);
    }

    private void SetOffSlashUI(Image offSlashImage, bool isOn)
    {
        if (offSlashImage != null)
        {
            offSlashImage.gameObject.SetActive(!isOn);
        }
    }

    private void OnExitClicked()
    {
        this._isHide = true;
        this.gameObject.SetActive(false);
        this.CanvasGroup.blocksRaycasts = false;
        OnHidded();
    }

}