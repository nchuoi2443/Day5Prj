using System.Collections;
using TMPro;
using UnityEngine;

public class UIShop : BaseScreen
{
    [SerializeField] private ShopDataSO shopDataSO;
    [SerializeField] private UIBundleCategoryPrefab bundleCategoryPrefab;
    [SerializeField] private UICoinCategoryPrefab coinCategoryPrefab;
    [SerializeField] private Transform categoryRoot;
    [SerializeField] private TextMeshProUGUI txtPlayerCash;

    private void Start()
    {
        Init();
        Observer.Instance.AddObserver(ObserverTopic.PLAYER_CASH_CHANGED.ToString(), OnPlayerCashChanged);
    }

    private void OnDestroy()
    {
        Observer.Instance.RemoveObserver(ObserverTopic.PLAYER_CASH_CHANGED.ToString(), OnPlayerCashChanged);
    }

    public override void Init()
    {
        ClearCategoryUI();

        for (int i = 0; i < shopDataSO.ShopData.Categories.Count; i++)
        {
            ShopCategory category = shopDataSO.ShopData.Categories[i];

            UIShopCategoryBase prefab = GetCategoryPrefab(category.CategoryType);
            if (prefab == null) continue;

            GameObject categoryGO = PoolManager.Instance.Get(prefab.gameObject);
            categoryGO.transform.SetParent(categoryRoot, false);

            UIShopCategoryBase categoryUI = categoryGO.GetComponent<UIShopCategoryBase>();
            categoryUI.Init(category);
        }

        StartCoroutine(WaitForUserDataLoaded());
    }

    private UIShopCategoryBase GetCategoryPrefab(CategoryType categoryType)
    {
        switch (categoryType)
        {
            case CategoryType.Bundle:
                return bundleCategoryPrefab;
            case CategoryType.CoinBundle:
                return coinCategoryPrefab;
            default:
                return null;
        }
    }

    private void ClearCategoryUI()
    {
        for (int i = categoryRoot.childCount - 1; i >= 1; i--)
        {
            categoryRoot.GetChild(i).gameObject.SetActive(false);
        }
    }

    IEnumerator WaitForUserDataLoaded()
    {
        while (GameManager.Instance.userData == null)
        {
            yield return null;
        }
        txtPlayerCash.text = GameManager.Instance.userData.playerCash.ToString();
    }

    private void OnPlayerCashChanged(object data)
    {
        if (data is int playerCash)
        {
            txtPlayerCash.text = playerCash.ToString();
        }
    }
}