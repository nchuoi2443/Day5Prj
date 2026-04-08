using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIShopCoinBundle : UIBundle
{
    [Header("Content")]
    [SerializeField] private TextMeshProUGUI txtPrice;
    [SerializeField] private UIShopItem coinItemUI;
    [SerializeField] private Image imgNoAds;
    [SerializeField] private Button btnBuy;

    private ShopBundle _currentBundle;

    private void Start()
    {
        btnBuy.onClick.AddListener(BuyBtnOnClick);
    }

    private void OnDestroy()
    {
        btnBuy.onClick.RemoveListener(BuyBtnOnClick);
    }

    public override void Init(ShopBundle bundle)
    {
        if (bundle == null) return;

        _currentBundle = bundle;

        if (txtPrice != null)
            txtPrice.text = $"{bundle.Price.ToString("0.##")} VND";

        ShopPackData coinPack = bundle.GetCoinPack();
        if (coinPack != null && coinPack.Items != null)
        {
            for (int i = 0; i < coinPack.Items.Count; i++)
            {
                if (coinPack.Items[i].ItemType == ShopItemType.Coin)
                {
                    coinItemUI.Init(coinPack.Items[i]);
                    break;
                }
            }
        }

        List<ShopPackData> itemPack = bundle.GetItemPacks();
        imgNoAds.gameObject.SetActive(itemPack != null && itemPack.Count > 0);
    }

    public override void BuyBtnOnClick()
    {
        if (_currentBundle == null) return;

        UserData userData = Game.Data.Load<UserData>();
        userData.ApplyShopBundle(_currentBundle);
        userData.Save();
    }
}