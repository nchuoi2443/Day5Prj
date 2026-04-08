using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIMainPanel : BaseScreen
{
    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button btnPlayerCash;
    [SerializeField] private Button btnCurrentHealth;
    [SerializeField] private Button btnAvatarPopup;
    [SerializeField] private Button btnSettingPopup;

    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI txtPlayerCash;
    [SerializeField] private TextMeshProUGUI txtRefillTime;
    [SerializeField] private TextMeshProUGUI txtCurrentHeal;

    [Header("Config")]
    [SerializeField] private int refillSecondsPerHeal = 30 * 60;
    [SerializeField] private AvatarCatalogSO avatarCatalog;
    [SerializeField] private string healIconName = "heal";
    [SerializeField] private string infiniteHealIconName = "heal_infinite";

    [SerializeField] private Image imgPlayerAvatar;
    [SerializeField] private Image imgHealth;

    private bool isRefreshTaskRegistered;
    private LifeRefillTimerUtility.CountdownTimer refreshTimer;
    private bool isAvatarObserverRegistered;
    private int currentInfiniteRemainSeconds;
    
    private void Start()
    {
        Init();
        RegisterObserver();
        RegisterRefreshTask();
        RefreshUI();
    }

    public override void Init()
    {
        base.Init();

        playButton.onClick.AddListener(OnPlayClicked);
        btnCurrentHealth.onClick.AddListener(OnRefillLifeClicked);
        btnPlayerCash.onClick.AddListener(OnClickPlayerCash);
        btnAvatarPopup.onClick.AddListener(OnAvatarClicked);
        btnSettingPopup.onClick.AddListener(OnSettingClicked);
    }

    public override void Hide()
    {
        UnregisterRefreshTask();
        base.Hide();
    }

    private void OnDestroy()
    {
        playButton.onClick.RemoveListener(OnPlayClicked);
        btnCurrentHealth.onClick.RemoveListener(OnRefillLifeClicked);
        btnPlayerCash.onClick.RemoveListener(OnClickPlayerCash);
        btnAvatarPopup.onClick.RemoveListener(OnAvatarClicked);
        btnSettingPopup.onClick.RemoveListener(OnSettingClicked);

        Observer.Instance.RemoveObserver(ObserverTopic.AVATAR_CHANGED.ToString(), OnAvatarChanged);
        Observer.Instance.RemoveObserver(ObserverTopic.PLAYER_CASH_CHANGED.ToString(), ListenPlayerCashChanged);

        isAvatarObserverRegistered = false;

        UnregisterRefreshTask();
    }

    private void OnPlayClicked()
    {
        UserData userData = GameManager.Instance.userData;
        if (userData == null) return;

        LifeRefillTimerUtility.RefreshHealByTime(userData, refillSecondsPerHeal);

        currentInfiniteRemainSeconds = userData.GetInfiniteHealthRemainingSeconds();

        if (!userData.isOnInfiniteHeal)
        {
            if (userData.healLeft <= 0)
                return;

            userData.healLeft--;
            if (userData.healLeft < userData.maxHeal && userData.lastHealRefillUnix <= 0)
            {
                userData.lastHealRefillUnix = LifeRefillTimerUtility.GetNowUnix();
            }
        }

        userData.Save();
        RefreshUI();
    }

    private void OnAvatarClicked()
    {
        UIManager.Instance.ShowUI<UIAvatarPopup>();
    }

    private void OnRefillLifeClicked()
    {
        UIManager.Instance.ShowUI<UIRefillLifePopup>(refillSecondsPerHeal);
    }

    private void OnClickPlayerCash()
    {
        Observer.Instance.Notify(MenuManager.NavigateTabTopic, MenuTabType.Shop);
    }

    private void OnSettingClicked()
    {
        UIManager.Instance.ShowUI<UISettingPopup>();
    }

    private void ListenPlayerCashChanged(object data)
    {
        if (data is int newCash)
        {
            txtPlayerCash.text = newCash.ToString();
        }
    }

    private void RegisterRefreshTask()
    {
        if (isRefreshTaskRegistered || Game.Update == null) return;

        refreshTimer = new LifeRefillTimerUtility.CountdownTimer(1, Game.Update.Current, OnRefreshTimerCompleted);
        Game.Update.AddTask(OnGameUpdate);
        isRefreshTaskRegistered = true;
    }

    private void UnregisterRefreshTask()
    {
        if (!isRefreshTaskRegistered || Game.Update == null) return;

        Game.Update.RemoveTask(OnGameUpdate);
        isRefreshTaskRegistered = false;
        refreshTimer = null;
    }

    private void OnGameUpdate()
    {
        if (Game.Update == null) return;

        refreshTimer?.Tick(Game.Update.Current);
    }

    private void OnRefreshTimerCompleted()
    {
        RefreshUI();
        if (Game.Update != null)
        {
            refreshTimer?.Restart(Game.Update.Current);
        }
    }

    private void RefreshUI()
    {
        UserData userData = GameManager.Instance.userData;
        if (userData == null) return;

        LifeRefillTimerUtility.RefreshHealByTime(userData, refillSecondsPerHeal);
        currentInfiniteRemainSeconds = userData.GetInfiniteHealthRemainingSeconds();

        RefreshPlayerAvatar(userData);
        RefreshHealthStateVisual(userData.isOnInfiniteHeal ? infiniteHealIconName : healIconName, userData.isOnInfiniteHeal);

        txtPlayerCash.text = userData.playerCash.ToString();

        if (userData.isOnInfiniteHeal)
        {
            txtRefillTime.text = LifeRefillTimerUtility.GetInfiniteHealthText(userData, true);
        }
        else
        {
            txtCurrentHeal.text = $"{userData.healLeft}";
            txtRefillTime.text = LifeRefillTimerUtility.GetRefillText(userData, refillSecondsPerHeal, false);
        }
    }

    private void RegisterObserver()
    {
        if (isAvatarObserverRegistered || !Observer.HasInstance) return;

        Observer.Instance.AddObserver(ObserverTopic.AVATAR_CHANGED.ToString(), OnAvatarChanged);
        isAvatarObserverRegistered = true;
        Observer.Instance.AddObserver(ObserverTopic.PLAYER_CASH_CHANGED.ToString(), ListenPlayerCashChanged);
    }

    private void OnAvatarChanged(object data)
    {
        if (imgPlayerAvatar == null) return;

        if (data is int avatarId)
        {
            RefreshPlayerAvatar(avatarId);
            return;
        }

        UserData userData = GameManager.Instance.userData;
        if (userData == null) return;
        RefreshPlayerAvatar(userData.playerAvtID);
    }

    private void RefreshPlayerAvatar(UserData userData)
    {
        RefreshPlayerAvatar(userData.playerAvtID);
    }

    private void RefreshPlayerAvatar(int avatarId)
    {
        if (avatarCatalog.TryGetAvatar(avatarId, out AvatarEntry entry) && entry != null)
        {
            imgPlayerAvatar.sprite = entry.avatarSprite;
        }
    }

    private void RefreshHealthStateVisual(string imageName, bool isInInfiniteHealth)
    {
        if (imgHealth != null && UIIconRegistry.Instance != null)
        {
            imgHealth.sprite = UIIconRegistry.Instance.GetSprite(imageName);
        }

        if (txtCurrentHeal != null)
        {
            txtCurrentHeal.gameObject.SetActive(!isInInfiniteHealth);
        }

        if (txtRefillTime != null)
        {
            txtRefillTime.gameObject.SetActive(true);
        }
    }
}