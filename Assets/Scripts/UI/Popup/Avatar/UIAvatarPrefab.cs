using System;
using UnityEngine;
using UnityEngine.UI;

public class UIAvatarPrefab : MonoBehaviour
{
    [SerializeField] private Button btnSelect;
    [SerializeField] private Image imgAvatar;
    [SerializeField] private GameObject selectedState;
    [SerializeField] private Sprite currentChooseSprite;
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private Image imgFrame;

    private int avatarId;
    private Action<int, UIAvatarPrefab> onSelect;
    public int AvatarId => avatarId;

    public void Init(AvatarEntry entry, bool isSelected, Action<int, UIAvatarPrefab> onSelect)
    {
        avatarId = entry.avatarId;
        this.onSelect = onSelect;

        imgAvatar.sprite = entry.avatarSprite;
        SetSelected(isSelected);

        btnSelect.onClick.RemoveAllListeners();
        btnSelect.onClick.AddListener(OnClick);
    }

    private void OnDisable()
    {
        btnSelect.onClick.RemoveAllListeners();
    }

    public void SetSelected(bool selected)
    {
        if (btnSelect != null && btnSelect.image != null)
        {
            imgFrame.sprite = selected ? currentChooseSprite : defaultSprite;
        }

        if (selectedState != null)
            selectedState.SetActive(selected);
    }

    private void OnClick()
    {
        onSelect?.Invoke(avatarId, this);
    }
}