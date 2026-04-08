using JetBrains.Annotations;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICoinCategoryPrefab : UIShopCategoryBase
{
    [Header("Category Info")]
    [SerializeField] private TextMeshProUGUI txtCategoryName;
    [SerializeField] private UIShopCoinBundle coinBundlePrefab;
    [SerializeField] private Transform bundleRoot;

    [Header("Watch Ads")]
    [SerializeField] private Button btnWatchAds;
    [SerializeField] private Button restorePurchase;
    [SerializeField] private TextMeshProUGUI txtClaimAds;
    [SerializeField] private TextMeshProUGUI txtTimerWatched;
    [SerializeField] private Image imgWatchAds;

    private const int WatchAdsCooldownSeconds = 24 * 60 * 60;
    private const int WatchAdsRewardAmount = 50;
    private Coroutine countdownCoroutine;

    private void Awake()
    {
        if (btnWatchAds != null)
            btnWatchAds.onClick.AddListener(BtnWatchAdsClicked);
    }

    private void OnEnable()
    {
        RefreshWatchAdsUI();
    }

    private void OnDisable()
    {
        if (countdownCoroutine != null)
        {
            StopCoroutine(countdownCoroutine);
            countdownCoroutine = null;
        }
    }

    private void OnDestroy()
    {
        if (btnWatchAds != null)
            btnWatchAds.onClick.RemoveListener(BtnWatchAdsClicked);
    }

    public override void Init(ShopCategory category)
    {
        if (category == null) return;

        txtCategoryName.text = category.CategoryName;
        ClearChildren(bundleRoot);

        for (int i = 0; i < category.Bundles.Count; i++)
        {
            ShopBundle bundle = category.Bundles[i];
            if (bundle == null) continue;
            if (bundle.BundleType != ShopBundleType.CoinBundle) continue;

            GameObject go = PoolManager.Instance.Get(coinBundlePrefab.gameObject);
            go.transform.SetParent(bundleRoot, false);

            UIBundle ui = go.GetComponent<UIBundle>();
            ui.Init(bundle);
        }

        RefreshWatchAdsUI();
    }

    private void BtnWatchAdsClicked()
    {
        if (!TryGetUserData(out UserData userData)) return;

        int nowUnix = GetNowUnix();
        if (!IsWatchAdsClaimable(userData, nowUnix))
            return;

        OnWatchAdsCompleted(userData);
    }

    private void OnWatchAdsCompleted(UserData userData)
    {
        userData.lastWatchAdsUnix = GetNowUnix();
        userData.ApplyCoin(WatchAdsRewardAmount);
        userData.Save();
        RefreshWatchAdsUI();
    }

    private void RefreshWatchAdsUI()
    {
        if (!TryGetUserData(out UserData userData)) return;

        int nowUnix = GetNowUnix();
        bool claimable = IsWatchAdsClaimable(userData, nowUnix);

        if (claimable)
        {
            if (txtTimerWatched != null)
            {
                txtTimerWatched.text = string.Empty;
                txtTimerWatched.gameObject.SetActive(false);
            }

            if (btnWatchAds != null) btnWatchAds.interactable = true;
            if (imgWatchAds != null) imgWatchAds.color = Color.white;

            if (countdownCoroutine != null)
            {
                StopCoroutine(countdownCoroutine);
                countdownCoroutine = null;
            }

            return;
        }

        txtClaimAds.gameObject.SetActive(false);
        txtTimerWatched.gameObject.SetActive(true);
        btnWatchAds.interactable = false;
        imgWatchAds.color = new Color(1f, 1f, 1f, 0.6f);

        if (countdownCoroutine != null) StopCoroutine(countdownCoroutine);
        countdownCoroutine = StartCoroutine(WatchAdsCountdown());
    }

    private IEnumerator WatchAdsCountdown()
    {
        while (true)
        {
            if (!TryGetUserData(out UserData userData))
                yield break;

            int nowUnix = GetNowUnix();
            int remain = GetWatchAdsRemainSeconds(userData, nowUnix);

            if (remain <= 0)
            {
                RefreshWatchAdsUI();
                yield break;
            }

            if (txtTimerWatched != null)
                txtTimerWatched.text = FormatRemainTime(remain);

            yield return new WaitForSeconds(1f);
        }
    }

    private bool IsWatchAdsClaimable(UserData userData, int nowUnix)
    {
        if (userData == null) return false;
        return nowUnix - userData.lastWatchAdsUnix >= WatchAdsCooldownSeconds;
    }

    private int GetWatchAdsRemainSeconds(UserData userData, int nowUnix)
    {
        if (userData == null) return WatchAdsCooldownSeconds;
        int remain = WatchAdsCooldownSeconds - (nowUnix - userData.lastWatchAdsUnix);
        return Mathf.Max(0, remain);
    }

    private bool TryGetUserData(out UserData userData)
    {
        userData = null;

        if (GameManager.Instance != null)
            userData = GameManager.Instance.userData;

        if (userData == null && Game.Data != null)
            userData = Game.Data.Load<UserData>();

        return userData != null;
    }

    private string FormatRemainTime(int seconds)
    {
        if (seconds < 0) seconds = 0;
        TimeSpan t = TimeSpan.FromSeconds(seconds);
        int totalHours = (int)t.TotalHours;
        return $"{totalHours:D2}:{t.Minutes:D2}:{t.Seconds:D2}";
    }

    private int GetNowUnix()
    {
        DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return (int)(DateTime.UtcNow - epoch).TotalSeconds;
    }
}