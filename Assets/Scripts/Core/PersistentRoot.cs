using UnityEngine;

[DisallowMultipleComponent]
public class PersistentRoot : MonoBehaviour
{
    private static PersistentRoot instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}