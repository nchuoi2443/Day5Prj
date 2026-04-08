using System;
using System.Collections.Generic;

public enum ObserverTopic
{
    None,
    PLAYER_CASH_CHANGED,
    AVATAR_CHANGED,
    PLAYER_NAME_CHANGED,
    PLAYER_AVATAR_CHANGED,
    REVERSE_BOOSTER_CHANGED,
    SHUFFLE_BOOSTER_CHANGED,
    ADD_CAR_BOOSTER_CHANGED,
    HEAL_CHANGED,
    INFINITE_HEALTH_CHANGED,
    NOTIFICATION_CHANGED,
    SOUND_CHANGED,
    MUSIC_CHANGED,
    VIBRATE_CHANGED,
}

public class Observer : Singleton<Observer>
{
    public delegate void CallBackObserver(object data);

    private readonly Dictionary<string, HashSet<CallBackObserver>> dictObserver = new Dictionary<string, HashSet<CallBackObserver>>();

    public void AddObserver(string topicName, CallBackObserver callbackObserver)
    {
        ValidateTopicName(topicName);
        if (callbackObserver == null) throw new ArgumentNullException(nameof(callbackObserver));

        HashSet<CallBackObserver> listObserver = this.CreateListObserverForTopic(topicName);
        listObserver.Add(callbackObserver);
    }

    public void RemoveObserver(string topicName, CallBackObserver callbackObserver)
    {
        ValidateTopicName(topicName);
        if (callbackObserver == null) throw new ArgumentNullException(nameof(callbackObserver));
        if (!this.dictObserver.TryGetValue(topicName, out HashSet<CallBackObserver> listObserver))
            return;

        listObserver.Remove(callbackObserver);
        if (listObserver.Count == 0)
            this.dictObserver.Remove(topicName);
    }

    public void Notify(string topicName, object Data)
    {
        ValidateTopicName(topicName);
        if (!this.dictObserver.TryGetValue(topicName, out HashSet<CallBackObserver> listObserver))
            return;

        foreach (CallBackObserver observer in new List<CallBackObserver>(listObserver))
        {
            observer(Data);
        }
    }

    public void Notify(string topicName)
    {
        ValidateTopicName(topicName);
        if (!this.dictObserver.TryGetValue(topicName, out HashSet<CallBackObserver> listObserver))
            return;

        foreach (CallBackObserver observer in new List<CallBackObserver>(listObserver))
        {
            observer(null);
        }
    }

    protected HashSet<CallBackObserver> CreateListObserverForTopic(string topicName)
    {
        if (!this.dictObserver.ContainsKey(topicName))
            this.dictObserver.Add(topicName, new HashSet<CallBackObserver>());
        return this.dictObserver[topicName];
    }

    private static void ValidateTopicName(string topicName)
    {
        if (string.IsNullOrWhiteSpace(topicName))
            throw new ArgumentException("Topic name cannot be null or whitespace.", nameof(topicName));
    }

}
