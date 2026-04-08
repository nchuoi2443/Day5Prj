using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ShopItemType
{
    Coin,
    AddCar,
    Shuffle,
    ReverseTurn,
    InfiniteHealth,
    NoAds,
}

public enum ShopBundleType
{
    StarterPack,
    CoinBundle,
    NornalBundle,
}

public enum PurchaseLimitType
{
    None,
    Daily,
    Weekly,
    Monthly,
    OneTime,
}

public enum ShopPackType
{
    CoinPack,
    ItemPack,
}

public enum CategoryType
{
    Bundle,
    CoinBundle,
}

[CreateAssetMenu(fileName = "ShopData", menuName = "ScriptableObjects/ShopData", order = 1)]
public class ShopDataSO : ScriptableObject
{
    public ShopData ShopData;
}

[Serializable]
public class ShopData
{
    public List<ShopCategory> Categories = new List<ShopCategory>();
}

[Serializable]
public class ShopCategory
{
    public string CategoryName;
    public CategoryType CategoryType;
    public List<ShopBundle> Bundles = new List<ShopBundle>();
}

[Serializable]
public class ShopBundle
{
    public string BundleName;
    public ShopBundleType BundleType;
    public double Price;
    public float Discount;
    public bool IsSpecialOffer;
    public bool IsPurchased;
    public PurchaseLimitType PurchaseLimitType;
    public List<ShopPackData> Packs = new List<ShopPackData>();

    public ShopPackData GetCoinPack()
    {
        for (int i = 0; i < Packs.Count; i++)
        {
            if (Packs[i].ShopPackType == ShopPackType.CoinPack)
            {
                return Packs[i];
            }
        }

        return null;
    }

    public List<ShopPackData> GetItemPacks()
    {
        List<ShopPackData> result = new List<ShopPackData>();
        for (int i = 0; i < Packs.Count; i++)
        {
            if (Packs[i].ShopPackType == ShopPackType.ItemPack)
            {
                result.Add(Packs[i]);
            }
        }

        return result;
    }

    public bool IsValidPackRule()
    {
        int coinPackCount = 0;
        int itemPackCount = 0;

        for (int i = 0; i < Packs.Count; i++)
        {
            if (Packs[i].ShopPackType == ShopPackType.CoinPack) coinPackCount++;
            else if (Packs[i].ShopPackType == ShopPackType.ItemPack) itemPackCount++;
        }

        return coinPackCount == 1 && itemPackCount >= 1 && itemPackCount <= 2;
    }
}

[Serializable]
public class ShopPackData
{
    public ShopPackType ShopPackType;
    public List<ShopItem> Items = new List<ShopItem>();
}

[Serializable]
public class ShopItem
{
    public string ItemName;
    public string ItemId;
    public ShopItemType ItemType;
    public int Quantity;
}

