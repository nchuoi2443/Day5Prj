using System;
using UnityEngine;

[Serializable]
public class UserData : SavePlayerPrefs
{
    public int playerCash;
    public string playerName;
    public int playerAvtID;

    public int reverseBooster;
    public int suffleBooster;
    public int addCarBooster;
    public int healLeft;

    public int maxHeal;
    public int lastHealRefillUnix;

    public bool isOnInfiniteHeal;
    public int infiniteHealthTime;
    public int infiniteHealTimeBought;
    public int infiniteHealStartUnix;
    public bool isNoAds;

    public int lastWatchAdsUnix;

    public bool notificationOn;
    public bool soundOn;
    public bool musicOn;
    public bool vibrateOn;

    public UserData()
    {
        playerName = "Player";
        notificationOn = true;
        soundOn = true;
        musicOn = true;
        vibrateOn = true;
        isNoAds = false;
        isOnInfiniteHeal = false;

        maxHeal = 5;
        healLeft = 5;
        lastHealRefillUnix = 0;
    }

    //Function to apply shop item effects to user data and notify observers about changes
    public void ApplyCoin(int amount)
    {
        if (amount <= 0) return;
        playerCash += amount;
        NotifyObserver(ObserverTopic.PLAYER_CASH_CHANGED, playerCash);
    }

    public void ApplyReverseBooster(int amount)
    {
        if (amount <= 0) return;
        reverseBooster += amount;
        NotifyObserver(ObserverTopic.REVERSE_BOOSTER_CHANGED, reverseBooster);
    }

    public void ApplyShuffleBooster(int amount)
    {
        if (amount <= 0) return;
        suffleBooster += amount;
        NotifyObserver(ObserverTopic.SHUFFLE_BOOSTER_CHANGED, suffleBooster);
    }

    public void ApplyAddCarBooster(int amount)
    {
        if (amount <= 0) return;
        addCarBooster += amount;
        NotifyObserver(ObserverTopic.ADD_CAR_BOOSTER_CHANGED, addCarBooster);
    }

    public void ApplyHealLeft(int amount)
    {
        if (amount <= 0) return;
        healLeft += amount;
        if (healLeft > maxHeal) healLeft = maxHeal;
        NotifyObserver(ObserverTopic.HEAL_CHANGED, healLeft);
    }

    public void ApplyInfiniteHealthMinutes(int minutes)
    {
        if (minutes <= 0) return;

        int now = GetNowUnix();
        int remainingSeconds = GetRemainingInfiniteHealthSeconds(now);
        int addedSeconds = minutes * 60;

        infiniteHealthTime = remainingSeconds + addedSeconds;
        infiniteHealTimeBought += minutes;
        isOnInfiniteHeal = infiniteHealthTime > 0;
        infiniteHealStartUnix = now;

        NotifyObserver(ObserverTopic.INFINITE_HEALTH_CHANGED, infiniteHealthTime);
    }

    public void ApplyNoAds()
    {
        isNoAds = true;
    }

    private void NotifyObserver(ObserverTopic topic, object data)
    {
        if (!Observer.HasInstance) return;
        Observer.Instance.Notify(topic.ToString(), data);
    }

    // Function to calculate remaining infinite health time in seconds and update user data if expired
    public int GetInfiniteHealthRemainingSeconds()
    {
        int now = GetNowUnix();

        if (isOnInfiniteHeal && infiniteHealthTime > 0 && infiniteHealStartUnix <= 0)
        {
            infiniteHealStartUnix = now;
        }

        int remain = GetRemainingInfiniteHealthSeconds(now);

        if (remain <= 0)
        {
            if (isOnInfiniteHeal || infiniteHealthTime > 0)
            {
                isOnInfiniteHeal = false;
                infiniteHealthTime = 0;
                infiniteHealStartUnix = 0;
                NotifyObserver(ObserverTopic.INFINITE_HEALTH_CHANGED, 0);
            }
            return 0;
        }

        isOnInfiniteHeal = true;

        return remain;
    }

    private int GetRemainingInfiniteHealthSeconds(int nowUnix)
    {
        if (infiniteHealthTime <= 0) return 0;
        if (infiniteHealStartUnix <= 0) return Mathf.Max(0, infiniteHealthTime);

        int elapsed = nowUnix - infiniteHealStartUnix;
        if (elapsed <= 0) return infiniteHealthTime;

        int remain = infiniteHealthTime - elapsed;
        return remain > 0 ? remain : 0;
    }

    private static int GetNowUnix()
    {
        DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return (int)(DateTime.UtcNow - epoch).TotalSeconds;
    }

    //Healper function to apply shop item effects based on item type
    public void ApplyShopItem(ShopItem item)
    {
        if (item == null) return;

        switch (item.ItemType)
        {
            case ShopItemType.Coin:
                ApplyCoin(item.Quantity);
                break;
            case ShopItemType.ReverseTurn:
                ApplyReverseBooster(item.Quantity);
                break;
            case ShopItemType.Shuffle:
                ApplyShuffleBooster(item.Quantity);
                break;
            case ShopItemType.AddCar:
                ApplyAddCarBooster(item.Quantity);
                break;
            case ShopItemType.InfiniteHealth:
                ApplyInfiniteHealthMinutes(item.Quantity);
                break;
            case ShopItemType.NoAds:
                ApplyNoAds();
                break;
        }
    }

    public void ApplyShopBundle(ShopBundle bundle)
    {
        if (bundle == null || bundle.Packs == null) return;

        for (int i = 0; i < bundle.Packs.Count; i++)
        {
            ShopPackData pack = bundle.Packs[i];
            if (pack == null || pack.Items == null) continue;

            for (int j = 0; j < pack.Items.Count; j++)
            {
                ApplyShopItem(pack.Items[j]);
            }
        }
    }
}
