using System.Collections.Generic;
using UnityEngine;

public class EventFlagManager : MonoBehaviour
{
    public static EventFlagManager Instance;

    private Dictionary<string, bool> flags = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    public void SetFlag(
        string flagId,
        bool value = true)
    {
        flags[flagId] = value;

        Debug.Log($"FLAG SET: {flagId} = {value}");
    }

    public bool GetFlag(string flagId)
    {
        if (flags.TryGetValue(
            flagId,
            out bool value))
        {
            return value;
        }

        return false;
    }
}