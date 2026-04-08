using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIShopPackBundle : MonoBehaviour
{
    [SerializeField] private List<HorizontalLayoutGroup> layoutBundleHandle = new List<HorizontalLayoutGroup>();
    [SerializeField] private UIShopItem itemPrefab;
    [SerializeField] private Image bgImg;
    [SerializeField] private List<Sprite> bgSprite = new List<Sprite>();
    private List<ShopItem> itemList = new List<ShopItem>();


    public void Init(List<ShopItem> packItem, ShopBundleType bundleType)
    {
        itemList.Clear();
        itemList = packItem;
        GetBgByType(bundleType);
        SetUpUI();
    }

    private void SetUpUI()
    {
        int count = 0; //for limit the number of items in each column
        int indexLayout = 0; //for switch to next column
        ClearPackUI();
        if (itemList.Count > 2) layoutBundleHandle[1].gameObject.SetActive(true);

        for (int i = 0; i < itemList.Count; i++)
        {
            GameObject itemGO = PoolManager.Instance.Get(itemPrefab.gameObject);
            itemGO.transform.SetParent(layoutBundleHandle[indexLayout].transform, false);
            UIShopItem item = itemGO.GetComponent<UIShopItem>();
            item.Init(itemList[i]);
            count++;
            if (count >= 2) indexLayout++;
        }

        foreach (var layout in layoutBundleHandle)
        {
            if (layout.transform.childCount == 0)
            {
                layout.gameObject.SetActive(false);
            }
        }
    }

    private void GetBgByType(ShopBundleType bundleType)
    {
        switch (bundleType)
        {
            case ShopBundleType.NornalBundle:
                bgImg.sprite = bgSprite[0];
                break;
            case ShopBundleType.StarterPack:
                bgImg.sprite = bgSprite[1];
                break;
            default:
                break;
        }
    }

    private void ClearPackUI()
    {
        for (int i = layoutBundleHandle.Count - 1; i >= 0; i--)
        {
            HorizontalLayoutGroup layout = layoutBundleHandle[i];
            for (int j = layout.transform.childCount - 1; j >= 0; j--)
            {
                layout.transform.GetChild(j).gameObject.SetActive(false);
            }
        }
    }
}
