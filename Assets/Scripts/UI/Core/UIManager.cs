using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class UIManager : Singleton<UIManager>
{
    [Header("UI Root")]
    public Transform cScreen;
    public Transform cPopup;
    public Transform cNotify;
    public Transform cOverlap;

    [Header("UI Elements")]
    public UITopPanel TopPanel;

    private readonly Dictionary<Type, IUIController> _baseControllerMap = new Dictionary<Type, IUIController>();
    private readonly Dictionary<Type, IUIController> _resolvedControllerCache = new Dictionary<Type, IUIController>();

    private const string SCREEN_RESOURCES_PATH = "Prefabs/UI/Screen/";
    private const string POPUP_RESOURCES_PATH = "Prefabs/UI/Popup/";
    private const string NOTIFY_RESOURCES_PATH = "Prefabs/UI/Notify/";
    private const string OVERLAP_RESOURCES_PATH = "Prefabs/UI/Overlap/";

    public override void Awake()
    {
        base.Awake();
        var goLoader = new ResoucesLoadAsync<GameObject>();
        var screenController = new UIController<BaseScreen>(cScreen, SCREEN_RESOURCES_PATH, UIType.Screen, goLoader);
        var popupController = new UIController<BasePopup>(cPopup, POPUP_RESOURCES_PATH, UIType.Popup, goLoader);
        var notifyController = new UIController<BaseNotify>(cNotify, NOTIFY_RESOURCES_PATH, UIType.Notify, goLoader);
        var overlapController = new UIController<BaseOverlap>(cOverlap, OVERLAP_RESOURCES_PATH, UIType.Overlap, goLoader);

        _baseControllerMap[typeof(BaseScreen)] = screenController;
        _baseControllerMap[typeof(BasePopup)] = popupController;
        _baseControllerMap[typeof(BaseNotify)] = notifyController;
        _baseControllerMap[typeof(BaseOverlap)] = overlapController;
    }

    public void ShowUI<T>(object data = null, bool forceShowData = true, bool hideCurrent = true) where T : BaseUIElement
    {
        if (TryGetController<T>(out var controller))
        {
            StartCoroutine(controller.Show(typeof(T), data, forceShowData, hideCurrent));
        }
    }

    public T GetExistUI<T>() where T : BaseUIElement
    {
        if (TryGetController<T>(out var controller))
        {
            return controller.GetExistElement(typeof(T)) as T;
        }
        return null;
    }

    public void HideUI<T>() where T : BaseUIElement
    {
        if (TryGetController<T>(out var controller))
        {
            controller.Hide(typeof(T));
        }
    }

    private bool TryGetController<T>(out IUIController controller) where T : BaseUIElement
    {
        var type = typeof(T);

        if (_resolvedControllerCache.TryGetValue(type, out controller))
        {
            return true;
        }

        if (type.IsSubclassOf(typeof(BaseScreen)) || type == typeof(BaseScreen))
        {
            controller = _baseControllerMap[typeof(BaseScreen)];
            _resolvedControllerCache[type] = controller;
            return true;
        }
        if (type.IsSubclassOf(typeof(BasePopup)) || type == typeof(BasePopup))
        {
            controller = _baseControllerMap[typeof(BasePopup)];
            _resolvedControllerCache[type] = controller;
            return true;
        }
        if (type.IsSubclassOf(typeof(BaseNotify)) || type == typeof(BaseNotify))
        {
            controller = _baseControllerMap[typeof(BaseNotify)];
            _resolvedControllerCache[type] = controller;
            return true;
        }
        if (type.IsSubclassOf(typeof(BaseOverlap)) || type == typeof(BaseOverlap))
        {
            controller = _baseControllerMap[typeof(BaseOverlap)];
            _resolvedControllerCache[type] = controller;
            return true;
        }
        controller = null;
        return false;
    }

    public void HideAll(UIType uiType)
    {
        switch (uiType)
        {
            case UIType.Screen:
                _baseControllerMap[typeof(BaseScreen)].HideAll();
                break;
            case UIType.Popup:
                _baseControllerMap[typeof(BasePopup)].HideAll();
                break;
            case UIType.Notify:
                _baseControllerMap[typeof(BaseNotify)].HideAll();
                break;
            case UIType.Overlap:
                _baseControllerMap[typeof(BaseOverlap)].HideAll();
                break;
        }
    }

    public BaseScreen CurScreen => _baseControllerMap[typeof(BaseScreen)].CurrentElement as BaseScreen;
    public BasePopup CurPopup => _baseControllerMap[typeof(BasePopup)].CurrentElement as BasePopup;
    public BaseNotify CurNotify => _baseControllerMap[typeof(BaseNotify)].CurrentElement as BaseNotify;
    public BaseOverlap CurOverlap => _baseControllerMap[typeof(BaseOverlap)].CurrentElement as BaseOverlap;
}

public enum UIType
{
    Unknow,
    Screen,
    Popup,
    Notify,
    Overlap
}
