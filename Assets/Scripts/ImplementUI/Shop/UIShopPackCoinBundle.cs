using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIShopPackCoinBundle : MonoBehaviour
{
    [SerializeField] private UIShopItem coinUI;
    [SerializeField] private Image noAdsImg;
    private List<ShopItem> itemList = new List<ShopItem>();

    public void Init(List<ShopItem> items)
    {
        itemList.Clear();
        itemList = items;
        SetUpUI();
    }

    private void SetUpUI()
    {
        for (int i = 0; i < itemList.Count; i++)
        {
            if (itemList[i].ItemType == ShopItemType.Coin)
            {
                coinUI.Init(itemList[i]);
            }
            else if (itemList[i].ItemType == ShopItemType.NoAds)
            {
                noAdsImg.gameObject.SetActive(true);
            }
        }
    }

}
