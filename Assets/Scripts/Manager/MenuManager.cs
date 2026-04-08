using DG.Tweening;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class MenuScreenPair
{
    public RectTransform originnalParents; //icon and button
    public TextMeshProUGUI txtLabelName;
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

    private List<RectTransform> _icons = new List<RectTransform>();
    private int _currentIndex = -1;
    private readonly List<Button> _buttons = new List<Button>();
    private readonly List<ButtonBehavior> _buttonBehaviors = new List<ButtonBehavior>();

    private void Start()
    {
        _buttons.Clear();
        _buttonBehaviors.Clear();

        for (int i = 0; i < listScreenPair.Count; i++)
        {
            int index = i;

            RectTransform origin = listScreenPair[i].originnalParents;
            if (origin == null)
            {
                _icons.Add(null);
                _buttonBehaviors.Add(null);
                continue;
            }

            Button menuButton = origin.GetComponent<Button>();
            ButtonBehavior buttonBehavior = origin.GetComponent<ButtonBehavior>();

            _icons.Add(origin);
            _buttonBehaviors.Add(buttonBehavior);

            if (menuButton != null)
            {
                menuButton.onClick.AddListener(() => OnMenuButtonClicked(index));
                _buttons.Add(menuButton);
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
        for (int i = 0; i < _buttons.Count; i++)
        {
            if (_buttons[i] == null) continue;
            _buttons[i].onClick.RemoveAllListeners();
        }

        screenPager.OnPageChanged -= OnPagerPageChanged;
        Observer.Instance.RemoveObserver(NavigateTabTopic, OnNavigateTabRequested);
    }

    public void SelectButton(int index)
    {
        if (index < 0 || index >= anchors.Count || index >= _icons.Count) return;
        if (_currentIndex == index) return;

        if (_currentIndex != -1)
        {
            _icons[_currentIndex].DOMove(anchors[_currentIndex].position, 0.2f);
            _icons[_currentIndex].DOScale(1f, 0.2f);

            if (_currentIndex < _buttonBehaviors.Count && _buttonBehaviors[_currentIndex] != null)
            {
                _buttonBehaviors[_currentIndex].SetSelected(false);
            }
        }

        float targetX = GetAnchorXForSelectionFrame(index);
        selectionFrame.DOAnchorPosX(targetX, 0.3f)
            .SetEase(Ease.OutBack)
            .OnComplete(() =>
            {
                _currentIndex = index;

                _icons[index].DOMove(iconContainer.position, 0.2f);
                _icons[index].DOScale(1.3f, 0.2f).SetEase(Ease.OutBack);
                _icons[index].SetAsLastSibling();

                if (index < _buttonBehaviors.Count && _buttonBehaviors[index] != null)
                {
                    _buttonBehaviors[index].SetSelected(true);
                }
            });
    }

    private void ApplySelectionInstant(int index)
    {
        if (index < 0 || index >= anchors.Count || index >= _icons.Count) return;

        if (_currentIndex >= 0 && _currentIndex < anchors.Count && _currentIndex < _icons.Count)
        {
            _icons[_currentIndex].position = anchors[_currentIndex].position;
            _icons[_currentIndex].localScale = Vector3.one;
        }

        _currentIndex = index;

        Vector2 framePos = selectionFrame.anchoredPosition;
        framePos.x = GetAnchorXForSelectionFrame(index);
        selectionFrame.anchoredPosition = framePos;

        _icons[index].position = iconContainer.position;
        _icons[index].localScale = Vector3.one * 1.3f;
        _icons[index].SetAsLastSibling();

        for (int i = 0; i < _buttonBehaviors.Count; i++)
        {
            if (_buttonBehaviors[i] == null) continue;
            _buttonBehaviors[i].SetSelected(i == index, true);
        }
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
        if (index < 0 || index >= _icons.Count) return;
        _icons[index].DOScale(scale, 0.2f).SetEase(Ease.OutBack);
    }
}
