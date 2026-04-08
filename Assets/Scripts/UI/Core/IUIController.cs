using System;
using System.Collections;

public interface IUIController
{
    IEnumerator Show(Type elementType, object data, bool forceShowData, bool hideCurrent = true);
    BaseUIElement GetExistElement(Type elementType);
    void Hide(Type elementType);
    void HideAll();
    BaseUIElement CurrentElement { get; }
}
