using UnityEngine;

public class EntryPoint : MonoBehaviour
{
    [Header("Elements a activer")]
    public GameObject Canvas;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("L'application est bien demarree.");
        OnStart_Display();
    }

    private void OnStart_Display()
    {
        // Affiche Canvas et panels
        foreach (Transform t in Canvas.transform)
            if (t.childCount > 0) t.gameObject.SetActive(true);
    }
}
