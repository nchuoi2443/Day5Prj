using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class UIController<T> : IUIController where T : BaseUIElement
{
    private readonly Dictionary<Type, T> elements = new Dictionary<Type, T>();
    private readonly HashSet<Type> _loadingSet = new HashSet<Type>();
    private readonly Dictionary<Type, List<Action<T>>> _pendingCallbacks = new Dictionary<Type, List<Action<T>>>();
    private readonly StringBuilder pathBuilder = new StringBuilder();
    private readonly StringBuilder nameBuilder = new StringBuilder();
    private T currentElement;
    private Transform container;
    private string resourcePath;
    private UIType uiType;
    private readonly ILoadAsync<GameObject> loader;

    public UIController(Transform container, string resourcePath, UIType uiType, ILoadAsync<GameObject> loader)
    {
        this.container = container;
        this.resourcePath = resourcePath;
        this.uiType = uiType;
        this.loader = loader;
    }

    public BaseUIElement CurrentElement => currentElement;

    IEnumerator IUIController.Show(Type elementType, object data, bool forceShowData, bool hideCurrent)
    {
        yield return Show(elementType, data, forceShowData, hideCurrent);
    }

    BaseUIElement IUIController.GetExistElement(Type elementType)
    {
        return GetExistElement(elementType);
    }

    void IUIController.Hide(Type elementType)
    {
        Hide(elementType);
    }

    public IEnumerator Show(Type elementType, object data = null, bool forceShowData = false, bool hideCurrent = true)
    {
        if (!typeof(T).IsAssignableFrom(elementType))
        {
            throw new ArgumentException($"{elementType.Name} is not assignable to {typeof(T).Name}");
        }

        T result = null;

        if (currentElement != null)
        {
            var curType = currentElement.GetType();
            if (curType == elementType)
            {
                result = currentElement;
            }
            else if (hideCurrent && !currentElement.IsHide)
            {
                currentElement.Hide();
            }
        }

        if (result == null)
        {
            yield return GetOrLoadElement(elementType, r => result = r);
        }

        bool isShow = false;
        if (result != null)
        {
            if (forceShowData)
            {
                isShow = true;
            }
            else
            {
                if (result.IsHide)
                {
                    isShow = true;
                }
            }
        }

        if (isShow)
        {
            currentElement = result;
            result.transform.SetAsLastSibling();
            result.Show(data);
        }
    }

    private IEnumerator GetOrLoadElement(Type elementType, Action<T> onComplete)
    {
        // Already loaded
        if (elements.TryGetValue(elementType, out var element))
        {
            onComplete?.Invoke(element);
            yield break;
        }

        // Already loading — queue callback and wait
        if (_loadingSet.Contains(elementType))
        {
            _pendingCallbacks[elementType].Add(onComplete);
            while (_loadingSet.Contains(elementType))
                yield return null;
            // onComplete was already invoked by the active loader
            yield break;
        }

        // Start new load
        _loadingSet.Add(elementType);
        _pendingCallbacks[elementType] = new();

        T newElement = null;
        yield return GetNewElement(elementType, r => newElement = r);

        if (newElement != null && !elements.ContainsKey(elementType))
        {
            elements.Add(elementType, newElement);
        }

        _loadingSet.Remove(elementType);

        // Notify queued callers then the current caller
        elements.TryGetValue(elementType, out var loaded);
        var callbacks = _pendingCallbacks[elementType];
        _pendingCallbacks.Remove(elementType);

        foreach (var cb in callbacks)
            cb?.Invoke(loaded);

        onComplete?.Invoke(loaded);
    }

    private IEnumerator GetNewElement(Type elementType, Action<T> onComplete)
    {
        string nameElement = elementType.Name;
        GameObject pfElement = null;

        pathBuilder.Clear();
        pathBuilder.Append(resourcePath).Append(nameElement);
        yield return loader.LoadAsync(pathBuilder.ToString(), go => pfElement = go);

        if (pfElement == null || !pfElement.GetComponent(elementType))
        {
            throw new MissingReferenceException($"Cannot find prefab for {nameElement} of type {uiType}");
        }

        GameObject ob = UnityEngine.Object.Instantiate(pfElement, container);
        ob.transform.localScale = Vector3.one;
        ob.transform.localPosition = Vector3.zero;
#if UNITY_EDITOR
        nameBuilder.Clear();
        nameBuilder.Append(uiType.ToString().ToUpper()).Append("_").Append(nameElement);
        ob.name = nameBuilder.ToString();
#endif
        T elementScr = ob.GetComponent(elementType) as T;
        elementScr.Init();
        elementScr.SetUIType(uiType);
        onComplete?.Invoke(elementScr);
    }

    public T GetExistElement(Type elementType)
    {
        if (!typeof(T).IsAssignableFrom(elementType))
        {
            throw new ArgumentException($"{elementType.Name} is not assignable to {typeof(T).Name}");
        }
        if (elements.ContainsKey(elementType))
        {
            return elements[elementType];
        }
        return null;
    }

    public void Hide(Type elementType)
    {
        if (elements.TryGetValue(elementType, out T elementToHide))
        {
            elementToHide.Hide();
            if (currentElement == elementToHide)
            {
                currentElement = null;
            }
        }
    }

    public void HideAll()
    {
        foreach (KeyValuePair<Type, T> item in elements)
        {
            if (item.Value != null && !item.Value.IsHide)
            {
                item.Value.Hide();
            }
        }
    }

    public void Remove(Type elementType)
    {
        if (elements.ContainsKey(elementType))
        {
            UnityEngine.Object.Destroy(elements[elementType].gameObject);
            elements.Remove(elementType);
        }
    }
}
