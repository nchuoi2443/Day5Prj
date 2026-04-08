using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class UIBundle : MonoBehaviour
{
    public Button BuyBundleButton;
    public TextMeshProUGUI TxtBundlePrice;
    public abstract void Init(ShopBundle bundle);
    public abstract void BuyBtnOnClick();
}