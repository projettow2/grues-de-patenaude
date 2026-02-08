using UnityEngine;

public class PrefabLibrary : MonoBehaviour
{
    public static PrefabLibrary Instance { get; private set; }

    [Header("UI Prefabs")]
    public FieldDisplay fieldDisplayPrefab;
    public GameObject panelSection;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
}