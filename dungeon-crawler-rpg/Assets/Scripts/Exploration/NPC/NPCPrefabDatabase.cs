using System.Collections.Generic;
using UnityEngine;

public class NPCPrefabDatabase : MonoBehaviour
{
    public static NPCPrefabDatabase Instance;

    [SerializeField]
    private NPCController[] npcPrefabs;

    private Dictionary<string, NPCController> lookup =
        new();

    private void Awake()
    {
        Instance = this;

        foreach (var npc in npcPrefabs)
        {
            lookup[npc.NPCId] = npc;
        }
    }

    public NPCController GetPrefab(string id)
    {
        return lookup[id];
    }
}