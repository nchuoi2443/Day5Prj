using Sirenix.OdinInspector;
using UnityEngine;

public class BaseUIElement : SerializedMonoBehaviour
{
    protected CanvasGroup CanvasGroup;
    protected UIType _uiType = UIType.Unknow;
    protected bool _isHide;
    private bool _isInited;
    public bool IsInited => _isInited;
    public bool IsHide => _isHide;
    public UIType UIType => _uiType;

    public virtual void Init()
    {
        _isInited = true;
        if (!TryGetComponent(out CanvasGroup))
        {
            CanvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
    }

    public void SetUIType(UIType type)
    {
        this._uiType = type;
    }

    public virtual void Show(object data)
    {
        this.gameObject.SetActive(true);
        this._isHide = false;
    }

    public virtual void Hide()
    {
        this._isHide = true;
        this.gameObject.SetActive(false);
    }
}
