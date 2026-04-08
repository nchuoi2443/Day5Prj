using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public UserData userData { get; private set; }

    public override void Awake()
    {
        base.Awake();
        Game.Launch();
    }

    private void Start()
    {
        userData = Game.Data.Load<UserData>();
        Debug.Log(userData);
    }

    [Button("Reset UserData")]
    public void ResetUserData()
    {
        PlayerPrefs.DeleteKey(nameof(UserData));
        PlayerPrefs.Save();

        userData = Game.Data.Load<UserData>();

        if (Observer.HasInstance)
        {
            Observer.Instance.Notify(ObserverTopic.PLAYER_CASH_CHANGED.ToString(), userData.playerCash);
            Observer.Instance.Notify(ObserverTopic.AVATAR_CHANGED.ToString(), userData.playerAvtID);
            Observer.Instance.Notify(ObserverTopic.HEAL_CHANGED.ToString(), userData.healLeft);
            Observer.Instance.Notify(ObserverTopic.INFINITE_HEALTH_CHANGED.ToString(), userData.infiniteHealthTime);
        }
    }
}
