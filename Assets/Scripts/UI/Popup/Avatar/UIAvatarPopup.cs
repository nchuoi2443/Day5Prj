using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIAvatarPopup : BasePopup
{
    public const string AvatarChangedTopic = "AVATAR_CHANGED";

    [Header("Data")]
    [SerializeField] private AvatarCatalogSO avatarCatalog;

    [Header("Current")]
    [SerializeField] private Image imgCurrentAvatar;
    [SerializeField] private TextMeshProUGUI txtPlayerName;
    [SerializeField] private TMP_InputField inputPlayerName;

    [Header("Buttons")]
    [SerializeField] private Button btnRename;
    [SerializeField] private Button btnSave;
    [SerializeField] private Button btnExit;

    [Header("Avatar List")]
    [SerializeField] private Transform avatarRoot;
    [SerializeField] private UIAvatarPrefab avatarPrefab;

    private readonly List<UIAvatarPrefab> avatarItems = new List<UIAvatarPrefab>();
    private AvatarDataLoader dataLoader;
    private int selectedAvatarId;
    private UIAvatarPrefab currentSelectedButton;

    public override void Init()
    {
        base.Init();

        btnRename.onClick.AddListener(OnRenameClicked);
        btnSave.onClick.AddListener(OnSaveClicked);
        btnExit.onClick.AddListener(OnExitClicked);
    }

    public override void Show(object data)
    {
        base.Show(data);

        dataLoader = new AvatarDataLoader(avatarCatalog, GameManager.Instance.userData);
        selectedAvatarId = dataLoader.CurrentAvatarId;

        txtPlayerName.text = dataLoader.CurrentPlayerName;
        inputPlayerName.text = dataLoader.CurrentPlayerName;

        BuildAvatarList();
        RefreshCurrentAvatar();
    }

    private void BuildAvatarList()
    {
        currentSelectedButton = null;

        for (int i = avatarItems.Count - 1; i >= 0; i--)
        {
            if (avatarItems[i] != null)
            {
                avatarItems[i].gameObject.SetActive(false);
            }
        }
        avatarItems.Clear();

        for (int i = 0; i < avatarCatalog.avatars.Count; i++)
        {
            AvatarEntry entry = avatarCatalog.avatars[i];
            if (entry == null || entry.avatarSprite == null) continue;

            UIAvatarPrefab item = PoolManager.Instance.Get(avatarPrefab);
            item.transform.SetParent(avatarRoot, false);
            item.Init(entry, false, OnSelectAvatar);


            avatarItems.Add(item);
        }
    }

    private void OnSelectAvatar(int avatarId, UIAvatarPrefab clickedButton)
    {
        if (clickedButton == currentSelectedButton)
        {
            return;
        }

        if (currentSelectedButton != null)
        {
            currentSelectedButton.SetSelected(false);
        }

        clickedButton.SetSelected(true);
        currentSelectedButton = clickedButton;
        selectedAvatarId = avatarId;
        RefreshCurrentAvatar();
    }

    private void RefreshCurrentAvatar()
    {
        if (avatarCatalog.TryGetAvatar(selectedAvatarId, out AvatarEntry entry))
            imgCurrentAvatar.sprite = entry.avatarSprite;
    }

    private void OnRenameClicked()
    {
        inputPlayerName.ActivateInputField();
        inputPlayerName.Select();
    }

    private void OnSaveClicked()
    {
        dataLoader.SaveProfile(inputPlayerName.text, selectedAvatarId);

        Observer.Instance.Notify(AvatarChangedTopic, selectedAvatarId);
        Hide();
    }

    private void OnExitClicked()
    {
        Hide();
    }
}