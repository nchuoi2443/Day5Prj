using Sirenix.OdinInspector;
using UnityEngine;

public abstract class Singleton<T> : SerializedMonoBehaviour where T : Singleton<T>
{
    public static T Instance;
    public virtual void Awake()
    {
        if (Instance == null)
        {
            Instance = (T)this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    public static bool HasInstance
    {
        get
        {
            return Instance != null;
        }
    }
    void OnDestroy()
    {
        Instance = null;
    }
}