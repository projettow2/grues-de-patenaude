using UnityEngine;

public class EntryPoint : MonoBehaviour
{
    [Header("Elements a activer")]
    public GameObject Canvas;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("L'application est bien demarree.");
        Canvas.SetActive(true);
    }
}
