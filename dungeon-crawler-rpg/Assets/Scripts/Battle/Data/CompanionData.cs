using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace LostMemories.Combat
{
    [Serializable]
    public enum CompanionType
    {
        Physical = 0,
        Magic = 1,
        Range = 2
    }

    [CreateAssetMenu(fileName = "CompanionData", menuName = "Lost Memories/Characters/Companion Data")]
    public sealed class CompanionData : ScriptableObject
    {
        [Header("Identity")]
        [FormerlySerializedAs("CharacterName")]
        public string Name;

        [TextArea]
        public string Description;

        public Sprite PortraitSprite;
        public CompanionType CompanionType;

        [Header("Base Stats")]
        public int BaseMaxHp;
        public int BaseMaxSp;
        public int BaseAttack;
        public int BaseDefense;
        public int BaseSpeed;

        [Header("Equipment")]
        public string WeaponName;
        public int WeaponAttackBonus;
        public int WeaponAccuracyBonus;
        public float WeaponDamageMultiplier = 1f;
        public Sprite WeaponSprite;

        [Header("Skill")]
        public string SkillName;

        [TextArea]
        public string SkillDescription;

        public int SkillPointCost = 2;

        [Header("Unlocking")]
        public int UnlockFloor;
        public bool IsUnlockedByDefault;

        public DamageType DamageType
        {
            get
            {
                return ToDamageType(CompanionType);
            }
        }

        public Companion CreateRuntimeCompanion()
        {
            return new Companion(this);
        }

        public static CompanionData CreatePrototypeDefault(
            string characterName,
            string description,
            string weaponName,
            int weaponAttackBonus,
            int weaponAccuracyBonus,
            float weaponDamageMultiplier,
            string skillName,
            string skillDescription,
            CompanionType companionType,
            int skillPointCost,
            int unlockFloor,
            bool isUnlockedByDefault)
        {
            CompanionData data = CreateInstance<CompanionData>();
            data.name = $"{characterName}CompanionData";
            data.Name = characterName;
            data.Description = description;
            data.WeaponName = weaponName;
            data.WeaponAttackBonus = weaponAttackBonus;
            data.WeaponAccuracyBonus = weaponAccuracyBonus;
            data.WeaponDamageMultiplier = weaponDamageMultiplier;
            data.SkillName = skillName;
            data.SkillDescription = skillDescription;
            data.CompanionType = companionType;
            data.SkillPointCost = skillPointCost;
            data.UnlockFloor = unlockFloor;
            data.IsUnlockedByDefault = isUnlockedByDefault;
            return data;
        }

        private static DamageType ToDamageType(CompanionType companionType)
        {
            switch (companionType)
            {
                case CompanionType.Physical:
                    return DamageType.Physical;
                case CompanionType.Magic:
                    return DamageType.Magic;
                case CompanionType.Range:
                    return DamageType.Range;
                default:
                    throw new ArgumentOutOfRangeException(nameof(companionType), companionType, null);
            }
        }
    }
}
