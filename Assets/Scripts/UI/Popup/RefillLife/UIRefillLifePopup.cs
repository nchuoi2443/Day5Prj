using Sirenix.Serialization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIRefillLifePopup : BasePopup
{
    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI txtHealPoint;
    [SerializeField] private TextMeshProUGUI txtTimeToNextLife;

    [Header("Buttons")]
    [SerializeField] private Button btnWatchAds;
    [SerializeField] private Button btnRefillByGold;
    [SerializeField] private Button btnExit;

    [Header("Config")]
    [SerializeField] private int refillByGoldPrice = 900;
    [SerializeField] private int watchAdsHealAmount = 1;
    [SerializeField] private int refillSecondsPerHeal = 30 * 60;

    [SerializeField] private RectTransform bottomButtonRoot;

    private bool isRefreshTaskRegistered;
    private LifeRefillTimerUtility.CountdownTimer refreshTimer;

    public override void Init()
    {
        base.Init();

        btnWatchAds.onClick.AddListener(OnWatchAdsClicked);
        btnRefillByGold.onClick.AddListener(OnRefillByGoldClicked);
        btnExit.onClick.AddListener(OnExitClicked);
    }

    public override void Show(object data)
    {
        base.Show(data);

        if (data is int seconds && seconds > 0)
        {
            refillSecondsPerHeal = seconds;
        }

        RegisterRefreshTask();
        RefreshUI();
    }

    public override void Hide()
    {
        UnregisterRefreshTask();
        base.Hide();
    }

    private void OnDestroy()
    {
        btnWatchAds.onClick.RemoveListener(OnWatchAdsClicked);
        btnRefillByGold.onClick.RemoveListener(OnRefillByGoldClicked);
        btnExit.onClick.RemoveListener(OnExitClicked);
        UnregisterRefreshTask();
    }

    private void OnWatchAdsClicked()
    {
        UserData userData = GameManager.Instance.userData;
        if (userData == null) return;

        LifeRefillTimerUtility.RefreshHealByTime(userData, refillSecondsPerHeal);
        if (userData.healLeft >= userData.maxHeal) return;

        userData.healLeft = Mathf.Min(userData.maxHeal, userData.healLeft + Mathf.Max(1, watchAdsHealAmount));
        if (userData.healLeft >= userData.maxHeal)
        {
            userData.lastHealRefillUnix = 0;
        }
        else if (userData.lastHealRefillUnix <= 0)
        {
            userData.lastHealRefillUnix = LifeRefillTimerUtility.GetNowUnix();
        }

        userData.Save();
        RefreshUI();
    }

    private void OnRefillByGoldClicked()
    {
        UserData userData = GameManager.Instance.userData;
        if (userData == null) return;

        LifeRefillTimerUtility.RefreshHealByTime(userData, refillSecondsPerHeal);
        if (userData.healLeft >= userData.maxHeal) return;
        if (userData.playerCash < refillByGoldPrice)
        {
            Observer.Instance.Notify(MenuManager.NavigateTabTopic, MenuTabType.Shop);
            Hide();
            return;
        }

        userData.playerCash -= refillByGoldPrice;
        userData.healLeft = Mathf.Min(userData.maxHeal, userData.healLeft + 1);
        userData.Save();

        RefreshUI();
    }

    private void OnExitClicked()
    {
        Hide();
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

        txtHealPoint.text = $"{userData.healLeft}";
        txtTimeToNextLife.text = LifeRefillTimerUtility.GetRefillText(userData, refillSecondsPerHeal, false);

        bottomButtonRoot.gameObject.SetActive(userData.healLeft < userData.maxHeal);
    }
}
