using System.Collections.Generic;
using UnityEngine;

public class NPCManager : MonoBehaviour
{
    public static NPCManager Instance;

    private Dictionary<string, NPCController> npcs =
        new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        NPCController[] allNPCs = FindObjectsByType<NPCController>(FindObjectsSortMode.None);

        foreach (var npc in allNPCs)
        {
            npcs[npc.NPCId] = npc;
        }
    }

    public void RegisterNPC(NPCController npc)
    {
        npcs[npc.NPCId] = npc;
    }

    public NPCController GetNPC(string id)
    {
        return npcs[id];
    }
}