using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AvatarEntry
{
    public int avatarId;
    public Sprite avatarSprite;
}

[CreateAssetMenu(fileName = "AvatarCatalog", menuName = "ScriptableObjects/AvatarCatalog", order = 10)]
public class AvatarCatalogSO : ScriptableObject
{
    public int defaultAvatarId = 0;
    public List<AvatarEntry> avatars = new List<AvatarEntry>();

    public bool TryGetAvatar(int avatarId, out AvatarEntry entry)
    {
        for (int i = 0; i < avatars.Count; i++)
        {
            if (avatars[i].avatarId == avatarId)
            {
                entry = avatars[i];
                return true;
            }
        }

        entry = null;
        return false;
    }
}