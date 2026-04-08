using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class MenuScreenPair
{
    public Transform originnalParents;
    public BaseScreen UIScreen; //UIScreen
}

public enum MenuTabType
{
    Shop,
    Main,
    Team
}

public class MenuManager : MonoBehaviour
{
    public const string NavigateTabTopic = "menu.navigate.tab";

    [Header("Pager (Optional)")]
    [SerializeField] private HomeScreenPager screenPager;

    [SerializeField] private RectTransform selectionFrame;
    [SerializeField] private Transform iconContainer;
    [SerializeField] private List<RectTransform> anchors;
    [SerializeField] private List<MenuScreenPair> listScreenPair;
    [SerializeField] private List<RectTransform> icons;
    private int _currentIndex = -1;
    private readonly List<Button> buttons = new List<Button>();

    private void Start()
    {
        buttons.Clear();

        for (int i = 0; i < listScreenPair.Count; i++)
        {
            int index = i;
            Button menuButton = listScreenPair[i].originnalParents != null
                ? listScreenPair[i].originnalParents.GetComponent<Button>()
                : null;

            if (menuButton != null)
            {
                menuButton.onClick.AddListener(() => OnMenuButtonClicked(index));
                buttons.Add(menuButton);
            }
        }

        int startIndex = GetMainScreenIndex();

        if (screenPager == null)
        {
            Debug.LogError("[MenuManager] screenPager is required. Screen navigation is pager-driven.");
            return;
        }

        screenPager.OnPageChanged += OnPagerPageChanged;

        Observer.Instance.AddObserver(NavigateTabTopic, OnNavigateTabRequested);

        screenPager.GoToPage(startIndex, true);
        Canvas.ForceUpdateCanvases();
        ApplySelectionInstant(startIndex);
    }

    private void OnDestroy()
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            int index = i;
            if (buttons[i] == null) continue;
            buttons[i].onClick.RemoveAllListeners();
        }

        screenPager.OnPageChanged -= OnPagerPageChanged;
        Observer.Instance.RemoveObserver(NavigateTabTopic, OnNavigateTabRequested);
    }


    public void SelectButton(int index)
    {
        if (index < 0 || index >= anchors.Count || index >= icons.Count) return;

        if (_currentIndex == index) return;

        if (_currentIndex != -1)
        {

            icons[_currentIndex].DOMove(anchors[_currentIndex].position, 0.2f);
            icons[_currentIndex].DOScale(1f, 0.2f);
        }

        float targetX = GetAnchorXForSelectionFrame(index);
        selectionFrame.DOAnchorPosX(targetX, 0.3f)
            .SetEase(Ease.OutBack)
            .OnComplete(() => {
                _currentIndex = index;

                icons[index].DOMove(iconContainer.position, 0.2f);
                icons[index].DOScale(1.3f, 0.2f).SetEase(Ease.OutBack);
                icons[index].SetAsLastSibling();
            });
    }

    private void ApplySelectionInstant(int index)
    {
        if (index < 0 || index >= anchors.Count || index >= icons.Count) return;

        if (_currentIndex >= 0 && _currentIndex < anchors.Count && _currentIndex < icons.Count)
        {
            icons[_currentIndex].position = anchors[_currentIndex].position;
            icons[_currentIndex].localScale = Vector3.one;
        }

        _currentIndex = index;

        Vector2 framePos = selectionFrame.anchoredPosition;
        framePos.x = GetAnchorXForSelectionFrame(index);
        selectionFrame.anchoredPosition = framePos;

        icons[index].position = iconContainer.position;
        icons[index].localScale = Vector3.one * 1.3f;
        icons[index].SetAsLastSibling();
    }

    private float GetAnchorXForSelectionFrame(int index)
    {
        if (index < 0 || index >= anchors.Count || anchors[index] == null) return selectionFrame.anchoredPosition.x;

        RectTransform frameParent = selectionFrame.parent as RectTransform;
        if (frameParent == null || anchors[index].parent == frameParent)
        {
            return anchors[index].anchoredPosition.x;
        }

        Vector3 localPos = frameParent.InverseTransformPoint(anchors[index].position);
        return localPos.x;
    }

    private void OnMenuButtonClicked(int index)
    {
        if (_currentIndex == index) return;

        if (index < 0 || index >= listScreenPair.Count) return;

        if (screenPager == null) return;
        screenPager.GoToPage(index);
    }

    private void OnPagerPageChanged(int index)
    {
        SelectButton(index);
    }

    private int GetMainScreenIndex()
    {
        for (int i = 0; i < listScreenPair.Count; i++)
        {
            if (listScreenPair[i] != null && listScreenPair[i].UIScreen is UIMainPanel)
            {
                return i;
            }
        }

        return 0;
    }

    private void OnNavigateTabRequested(object data)
    {
        if (screenPager == null) return;
        if (data is not MenuTabType tabType) return;

        int tabIndex = GetTabIndex(tabType);
        if (tabIndex < 0) return;

        screenPager.GoToPage(tabIndex);
    }

    private int GetTabIndex(MenuTabType tabType)
    {
        for (int i = 0; i < listScreenPair.Count; i++)
        {
            BaseScreen screen = listScreenPair[i] != null ? listScreenPair[i].UIScreen : null;
            if (screen == null) continue;

            if (tabType == MenuTabType.Shop && screen is UIShop) return i;
            if (tabType == MenuTabType.Main && screen is UIMainPanel) return i;
            if (tabType == MenuTabType.Team && screen is UITeamScreen) return i;
        }

        return -1;
    }

    public void ScaleIcon(int index, float scale)
    {
        if (index < 0 || index >= icons.Count) return;
        icons[index].DOScale(scale, 0.2f).SetEase(Ease.OutBack);
    }
}
