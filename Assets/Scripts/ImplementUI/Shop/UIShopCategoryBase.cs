using UnityEngine;

public abstract class UIShopCategoryBase : MonoBehaviour
{
    public abstract void Init(ShopCategory category);

    protected void ClearChildren(Transform root)
    {
        for (int i = root.childCount - 1; i >= 0; i--)
        {
            root.GetChild(i).gameObject.SetActive(false);
        }
    }
}