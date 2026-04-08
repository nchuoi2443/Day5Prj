using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITopPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _level;
    [SerializeField] private CanvasGroup _group;
    [SerializeField] private Button _settingsButton;
    void Start()
    {
        _settingsButton.onClick.AddListener(() =>
        {
            UIManager.Instance.ShowUI<SettingsPopup>();
        });
    }
    public void SetLevel(int level)
    {
        _level.text = $"Lv. {level}";
    }
}
