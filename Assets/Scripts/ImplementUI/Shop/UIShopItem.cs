using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIShopItem : MonoBehaviour
{
    [SerializeField] private Image spriteRenderer;
    [SerializeField] private TextMeshProUGUI txtItemQuantity;

    public void Init(ShopItem item)
    {
        if (spriteRenderer != null)
        {
            if (UIIconRegistry.Instance != null)
                spriteRenderer.sprite = UIIconRegistry.Instance.GetSprite(item.ItemName);
            else
                Debug.LogWarning("UIIconRegistry.Instance is null. Please add UIIconRegistry to a bootstrap scene object.");
        }

        string itemQuantityTxt = $"x{item.Quantity}";

        if (item.ItemType == ShopItemType.NoAds)
        {
            txtItemQuantity.gameObject.SetActive(false);
            return;
        }

        if (item.Quantity == 0)
        {
            itemQuantityTxt = string.Empty;
            return;
        }

        if (item.ItemType == ShopItemType.InfiniteHealth && item.Quantity != 0)
            itemQuantityTxt = ConvertMinToHour(item.Quantity);

        txtItemQuantity.text = itemQuantityTxt;
    }

    private string ConvertMinToHour(int totalMinutes)
    {
        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;

        if (hours == 0) return $"{minutes}m";
        if (minutes == 0) return $"{hours}h";

        return $"{hours}h {minutes}m";
    }
}
