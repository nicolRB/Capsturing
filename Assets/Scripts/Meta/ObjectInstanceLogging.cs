using UnityEngine;

public class ObjectInstanceLogging : MonoBehaviour
{
    void Awake()
    { 
        Debug.Log($"PlayerController Awake: {name}, cena do objeto: {gameObject.scene.name}, ID: {GetInstanceID()}", this);
    }

    void OnEnable()
    {
        Debug.Log($"PlayerController OnEnable: {name}, cena do objeto: {gameObject.scene.name}, ID: {GetInstanceID()}", this);
    }

    void OnDestroy()
    {
        Debug.Log($"PlayerController OnDestroy: {name}, cena do objeto: {gameObject.scene.name}, ID: {GetInstanceID()}", this);
    }
}
