using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class NestedScrollDragRouter : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IInitializePotentialDragHandler
{
    [SerializeField] private ScrollRect verticalScroll;
    [SerializeField] private ScrollRect horizontalScroll;
    [SerializeField] private float directionThreshold = 5f;

    private bool routeToHorizontal;
    private bool routeDecided;
    private bool horizontalBeginSent;
    private bool verticalBeginSent;
    private bool originalVerticalEnabled;
    private bool originalHorizontalEnabled;

    private void Reset()
    {
        verticalScroll = GetComponent<ScrollRect>();
    }

    private void Awake()
    {
        if (verticalScroll != null)
            originalVerticalEnabled = verticalScroll.vertical;

        if (horizontalScroll != null)
            originalHorizontalEnabled = horizontalScroll.horizontal;
    }

    public void OnInitializePotentialDrag(PointerEventData eventData)
    {
        routeDecided = false;
        routeToHorizontal = false;
        horizontalBeginSent = false;
        verticalBeginSent = false;

        RestoreAxisState();

        if (horizontalScroll != null)
            ExecuteEvents.Execute(horizontalScroll.gameObject, eventData, ExecuteEvents.initializePotentialDrag);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        DecideRoute(eventData);

        if (routeDecided)
        {
            SendBeginToSelected(eventData);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!routeDecided)
        {
            DecideRoute(eventData);

            if (routeDecided)
            {
                SendBeginToSelected(eventData);
            }
        }

        if (!routeDecided) return;

        if (routeToHorizontal)
        {
            if (horizontalScroll != null)
                ExecuteEvents.Execute(horizontalScroll.gameObject, eventData, ExecuteEvents.dragHandler);
            return;
        }

        // Vertical path is handled by the local ScrollRect itself.
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (routeToHorizontal)
        {
            if (horizontalScroll != null)
                ExecuteEvents.Execute(horizontalScroll.gameObject, eventData, ExecuteEvents.endDragHandler);
        }

        routeDecided = false;
        routeToHorizontal = false;
        horizontalBeginSent = false;
        verticalBeginSent = false;
        RestoreAxisState();
    }

    private void SendBeginToSelected(PointerEventData eventData)
    {
        if (routeToHorizontal)
        {
            if (horizontalScroll != null && !horizontalBeginSent)
            {
                ExecuteEvents.Execute(horizontalScroll.gameObject, eventData, ExecuteEvents.beginDragHandler);
                horizontalBeginSent = true;
            }
            return;
        }

        verticalBeginSent = true;
    }

    private void DecideRoute(PointerEventData eventData)
    {
        Vector2 delta = eventData.delta;
        if (Mathf.Abs(delta.x) < directionThreshold && Mathf.Abs(delta.y) < directionThreshold)
            return;

        routeToHorizontal = Mathf.Abs(delta.x) > Mathf.Abs(delta.y);
        routeDecided = true;

        if (routeToHorizontal)
        {
            if (verticalScroll != null)
                verticalScroll.vertical = false;

            if (horizontalScroll != null)
                horizontalScroll.horizontal = true;
        }
        else
        {
            if (horizontalScroll != null)
                horizontalScroll.horizontal = false;

            if (verticalScroll != null)
                verticalScroll.vertical = true;
        }
    }

    private void RestoreAxisState()
    {
        if (verticalScroll != null)
            verticalScroll.vertical = originalVerticalEnabled;

        if (horizontalScroll != null)
            horizontalScroll.horizontal = originalHorizontalEnabled;
    }
}
