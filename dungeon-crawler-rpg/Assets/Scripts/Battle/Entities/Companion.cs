using System;
using UnityEngine;

namespace LostMemories.Combat
{
    // Serializable runtime companion state. Static character data lives in CompanionData.
    [Serializable]
    public sealed class Companion
    {
        public CompanionData Data;

        [Header("Runtime Resources")]
        public int CurrentHp;
        public int CurrentSp;
        public bool Unlocked;

        [Header("Temporary Combat State")]
        public int BuffTurns;
        public int DebuffTurns;
        public int CooldownTurns;
        public int TemporaryEffectTurns;

        public Companion()
        {
        }

        public Companion(CompanionData data)
        {
            Data = data;
            CurrentHp = data != null ? data.BaseMaxHp : 0;
            CurrentSp = data != null ? data.BaseMaxSp : 0;
            Unlocked = data != null && data.IsUnlockedByDefault;
        }
    }
}
