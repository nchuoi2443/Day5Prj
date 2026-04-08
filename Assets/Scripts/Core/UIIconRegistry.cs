using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class IconEntry
{
    public string spriteName;
    public Sprite sprite;
}

public class UIIconRegistry : MonoBehaviour
{
    public static UIIconRegistry Instance;

    [SerializeField] private List<IconEntry> icons = new List<IconEntry>();
    [SerializeField] private Sprite defaultSprite;

    private Dictionary<string, Sprite> iconMap;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildMap();
    }

    private void BuildMap()
    {
        iconMap = new Dictionary<string, Sprite>(StringComparer.Ordinal);

        for (int i = 0; i < icons.Count; i++)
        {
            if (icons[i] == null) continue;
            if (string.IsNullOrEmpty(icons[i].spriteName)) continue;
            if (icons[i].sprite == null) continue;

            iconMap[icons[i].spriteName] = icons[i].sprite;
        }
    }

    public Sprite GetSprite(string spriteName)
    {
        if (string.IsNullOrEmpty(spriteName))
            return defaultSprite;

        if (iconMap == null)
            BuildMap();

        if (iconMap.TryGetValue(spriteName, out var sprite))
            return sprite;

        return defaultSprite;
    }

    public bool TryGetSprite(string spriteName, out Sprite sprite)
    {
        sprite = null;

        if (string.IsNullOrEmpty(spriteName))
            return false;

        if (iconMap == null)
            BuildMap();

        return iconMap.TryGetValue(spriteName, out sprite);
    }
}