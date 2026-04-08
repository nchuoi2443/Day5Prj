using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIShopBundle : UIBundle
{
    [SerializeField] private Image imgCoinType;
    [SerializeField] private TextMeshProUGUI txtQuantity;
    [SerializeField] private TextMeshProUGUI txtBundleName;
    [SerializeField] private UIShopPackBundle itemPackPrefab;
    [SerializeField] private Transform itemPackRoot;

    private ShopBundle currentBundle;

    private void OnEnable()
    {
        BuyBundleButton.onClick.AddListener(BuyBtnOnClick);
    }

    private void OnDisable()
    {
        BuyBundleButton.onClick.RemoveListener(BuyBtnOnClick);
    }

    public override void Init(ShopBundle bundle)
    {
        if (bundle == null) return;

        currentBundle = bundle;
        ClearItemPackUI();

        ShopPackData coinPack = bundle.GetCoinPack();
        if (coinPack != null && coinPack.Items != null && coinPack.Items.Count > 0)
        {
            imgCoinType.sprite = UIIconRegistry.Instance.GetSprite(coinPack.Items[0].ItemName);
            txtQuantity.text = coinPack.Items[0].Quantity.ToString();
        }

        txtBundleName.text = bundle.BundleName;
        TxtBundlePrice.text = $"{bundle.Price} VND";

        List<ShopPackData> itemPacks = bundle.GetItemPacks();
        if (itemPacks == null || itemPacks.Count == 0) return;

        int itemPackCount = Mathf.Min(2, itemPacks.Count);
        for (int i = 0; i < itemPackCount; i++)
        {
            GameObject itemPackGO = PoolManager.Instance.Get(itemPackPrefab.gameObject);
            itemPackGO.transform.SetParent(itemPackRoot, false);

            UIShopPackBundle itemPackUI = itemPackGO.GetComponent<UIShopPackBundle>();
            itemPackUI.Init(itemPacks[i].Items, bundle.BundleType);
        }
    }

    public override void BuyBtnOnClick()
    {
        if (currentBundle == null) return;

        GameManager.Instance.userData.ApplyShopBundle(currentBundle);
    }

    private void ClearItemPackUI()
    {
        for (int i = itemPackRoot.childCount - 1; i >= 0; i--)
        {
            itemPackRoot.GetChild(i).gameObject.SetActive(false);
        }
    }
}
