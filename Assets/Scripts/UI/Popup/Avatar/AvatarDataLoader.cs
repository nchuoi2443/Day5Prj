using UnityEngine;

public class AvatarDataLoader
{
    private readonly AvatarCatalogSO avatarCatalog;
    private readonly UserData userData;

    public AvatarDataLoader(AvatarCatalogSO avatarCatalog, UserData userData)
    {
        this.avatarCatalog = avatarCatalog;
        this.userData = userData;
        EnsureDefaultData();
    }

    public string CurrentPlayerName => string.IsNullOrWhiteSpace(userData.playerName) ? "Player" : userData.playerName;
    public int CurrentAvatarId => userData.playerAvtID;

    public AvatarEntry GetCurrentAvatar()
    {
        if (avatarCatalog.TryGetAvatar(CurrentAvatarId, out AvatarEntry entry))
            return entry;

        avatarCatalog.TryGetAvatar(avatarCatalog.defaultAvatarId, out entry);
        return entry;
    }

    public void SaveProfile(string playerName, int avatarId)
    {
        userData.playerName = string.IsNullOrWhiteSpace(playerName) ? "Player" : playerName.Trim();
        userData.playerAvtID = avatarId;
        userData.Save();
    }

    private void EnsureDefaultData()
    {
        if (string.IsNullOrWhiteSpace(userData.playerName))
            userData.playerName = "Player";

        if (!avatarCatalog.TryGetAvatar(userData.playerAvtID, out _))
            userData.playerAvtID = avatarCatalog.defaultAvatarId;

        userData.Save();
    }
}