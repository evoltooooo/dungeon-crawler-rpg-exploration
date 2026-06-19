using System;
using System.Collections.Generic;
using UnityEngine;

namespace LostMemories.Combat
{
    [CreateAssetMenu(fileName = "CharacterDatabase", menuName = "Lost Memories/Characters/Character Database")]
    public sealed class CharacterDatabase : ScriptableObject
    {
        [Header("Player")]
        public PlayerDataSO PlayerData;

        [Header("Companions")]
        public List<CompanionData> Companions = new List<CompanionData>();

        public PlayerState CreatePlayerState()
        {
            if (PlayerData == null)
            {
                throw new InvalidOperationException("CharacterDatabase requires a PlayerDataSO asset assigned to PlayerData.");
            }

            return PlayerData.CreatePlayerState();
        }

        public List<Companion> CreateRuntimeCompanions()
        {
            var runtimeCompanions = new List<Companion>();
            if (Companions == null)
            {
                return runtimeCompanions;
            }

            foreach (CompanionData companionData in Companions)
            {
                if (companionData != null)
                {
                    runtimeCompanions.Add(companionData.CreateRuntimeCompanion());
                }
            }

            return runtimeCompanions;
        }
    }
}
