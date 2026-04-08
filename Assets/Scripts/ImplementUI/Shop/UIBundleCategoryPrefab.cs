using TMPro;
using UnityEngine;

public class UIBundleCategoryPrefab : UIShopCategoryBase
{
    [SerializeField] private TextMeshProUGUI txtCategoryName;
    [SerializeField] private UIShopBundle starterBundlePrefab;
    [SerializeField] private UIShopBundle normalBundlePrefab;
    [SerializeField] private Transform bundleRoot;

    public override void Init(ShopCategory category)
    {
        if (category == null) return;

        txtCategoryName.text = category.CategoryName;
        ClearChildren(bundleRoot);

        for (int i = 0; i < category.Bundles.Count; i++)
        {
            ShopBundle bundle = category.Bundles[i];
            if (bundle == null || !bundle.IsValidPackRule()) continue;
            if (bundle.BundleType == ShopBundleType.CoinBundle) continue;

            UIShopBundle prefab = bundle.BundleType == ShopBundleType.StarterPack
                ? starterBundlePrefab
                : normalBundlePrefab;

            GameObject go = PoolManager.Instance.Get(prefab.gameObject);
            go.transform.SetParent(bundleRoot, false);

            UIBundle ui = go.GetComponent<UIBundle>();
            ui.Init(bundle);
        }
    }
}