using System.Collections.Generic;
using UnityEngine;

namespace LostMemories.Combat
{
    [CreateAssetMenu(fileName = "PlayerData", menuName = "Lost Memories/Player Data")]
    public sealed class PlayerDataSO : ScriptableObject
    {
        [Header("Progression")]
        public int Level = 1;
        public int Experience;
        public int NextExperience = 100;
        public int GrowthPoints;
        public int Gold = 200;
        public int ClearedFloor;

        [Header("Base Stats")]
        public int MaxHp = 200;
        public int Attack = 30;
        public int Defense = 5;
        public int Speed = 10;
        public int Accuracy = 85;
        public int Evasion = 10;

        [Header("Combat Resources")]
        public int MaxSkillPoints = 3;
        public int MaxGauge = 1000;
        public DamageType ActiveStance = DamageType.Physical;

        [Header("Travel Resources")]
        public int Tp = 20;
        public int MaxTp = 20;

        [Header("Loadout")]
        public int[] Loadout = { 0, 1, 2 };

        [Header("Starter Bag")]
        public List<ItemStack> StarterBag = new List<ItemStack>();

        public PlayerState CreatePlayerState()
{
    return new PlayerState
    {
        Level = Level,
        Experience = Experience,
        NextExperience = NextExperience,
        GrowthPoints = GrowthPoints,
        Gold = Gold,
        ClearedFloor = ClearedFloor,

        MaxHp = MaxHp,
        Hp = MaxHp,

        MaxTp = MaxTp,
        Tp = MaxTp,

        Attack = Attack,
        Defense = Defense,
        Speed = Speed,
        Accuracy = Accuracy,
        Evasion = Evasion,

        ActiveStance = ActiveStance,
        MaxSkillPoints = MaxSkillPoints,
        MaxGauge = MaxGauge,

        Loadout = CloneLoadout(),
        Bag = CloneStarterBag()
    };
}
        public List<ItemStack> CloneStarterBag()
        {
            var bag = new List<ItemStack>();
            List<ItemStack> sourceBag = StarterBag != null && StarterBag.Count > 0
                ? StarterBag
                : CreateDefaultStarterBag();

            foreach (ItemStack item in sourceBag)
            {
                if (item != null)
                {
                    bag.Add(item.Clone());
                }
            }

            return bag;
        }

        public int[] CloneLoadout()
        {
            if (Loadout == null || Loadout.Length == 0)
            {
                return new[] { 0, 1, 2 };
            }

            var loadout = new int[Loadout.Length];
            Loadout.CopyTo(loadout, 0);
            return loadout;
        }

        public static PlayerDataSO CreatePrototypeDefault()
        {
            PlayerDataSO data = CreateInstance<PlayerDataSO>();
            data.name = "PlayerData";
            data.StarterBag = CreateDefaultStarterBag();
            return data;
        }

        private static List<ItemStack> CreateDefaultStarterBag()
        {
            return new List<ItemStack>
            {
                new ItemStack("Health Potion", "Heal 80 HP", ItemKind.Heal, 80, 50, 3, 5),
                new ItemStack("Power Shard", "+25% ATK (3 turn)", ItemKind.AttackBuff, 25, 80, 1, 3),
                new ItemStack("Speed Crystal", "+5 SPD (3 turn)", ItemKind.SpeedBuff, 5, 70, 1, 3)
            };
        }
    }
}
