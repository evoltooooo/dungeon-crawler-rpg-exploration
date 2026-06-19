using System;
using System.Collections.Generic;
using UnityEngine;

namespace LostMemories.Combat
{
    // Factory methods that preserve the prototype player, companion, shop, and floor enemy data.
    public static class LostMemoriesData
    {
        private const string CharacterDatabaseResourcePath = "Data/CharacterDatabase";
        private const string PlayerDataResourcePath = "Data/PlayerData";

        public static PlayerState CreatePlayer()
        {
            CharacterDatabase characterDatabase = GetCharacterDatabase();
            if (characterDatabase != null && characterDatabase.PlayerData != null)
            {
                return characterDatabase.CreatePlayerState();
            }

            return GetPlayerData().CreatePlayerState();
        }

        public static List<ItemStack> CreateStarterBag()
        {
            return GetPlayerData().CloneStarterBag();
        }

        private static CharacterDatabase GetCharacterDatabase()
        {
            return Resources.Load<CharacterDatabase>(CharacterDatabaseResourcePath);
        }

        private static PlayerDataSO GetPlayerData()
        {
            PlayerDataSO playerData = Resources.Load<PlayerDataSO>(PlayerDataResourcePath);
            return playerData != null ? playerData : PlayerDataSO.CreatePrototypeDefault();
        }

        public static List<Companion> CreateCompanions()
        {
            CharacterDatabase characterDatabase = GetCharacterDatabase();
            if (characterDatabase == null)
            {
                throw new InvalidOperationException("Missing CharacterDatabase at Resources/Data/CharacterDatabase.");
            }

            List<Companion> companions = characterDatabase.CreateRuntimeCompanions();
            if (companions.Count < 8)
            {
                throw new InvalidOperationException("CharacterDatabase must assign the eight combat companions in the expected order.");
            }

            return companions;
        }

        public static List<ItemStack> CreateShop()
        {
            return new List<ItemStack>
            {
                new ItemStack("Health Potion", "Heal 80 HP", ItemKind.Heal, 80, 50, 5, 5),
                new ItemStack("Mega Potion", "Heal 150 HP", ItemKind.Heal, 150, 120, 3, 3),
                new ItemStack("Super Potion", "Heal 300 HP", ItemKind.Heal, 300, 350, 2, 2),
                new ItemStack("Power Shard", "+25% ATK (3 turn)", ItemKind.AttackBuff, 25, 80, 3, 3),
                new ItemStack("Speed Crystal", "+5 SPD (3 turn)", ItemKind.SpeedBuff, 5, 70, 3, 3),
                new ItemStack("Evasion Charm", "+10 EVA (3 turn)", ItemKind.EvasionBuff, 10, 60, 3, 3)
            };
        }

        public static bool IsBossFloor(int level)
        {
            return level == 5 || level == 10 || level == 12;
        }

        public static List<EnemyState> GenerateLevel(int level, System.Random random = null)
        {
            if (level < 1 || level > 12)
            {
                throw new ArgumentOutOfRangeException(nameof(level), "Lost Memories currently supports floors 1 through 12.");
            }

            if (IsBossFloor(level))
            {
                return GenerateBossLevel(level);
            }

            return GenerateRandomEncounter(level, random ?? new System.Random());
        }

        private static List<EnemyState> GenerateBossLevel(int level)
        {
            var enemies = new List<EnemyState>();
            switch (level)
            {
                case 5:
                    enemies.Add(Boss(Mk("The Forgotten King", EnemyPosition.Mid, DamageType.Physical, 900, 45, 20, 12, 88, 6, 100)));
                    enemies.Add(Mk("Memory Shade", EnemyPosition.Front, DamageType.Physical, 180, 30, 10, 10, 82, 5));
                    enemies.Add(Mk("Echo Specter", EnemyPosition.Back, DamageType.Range, 140, 28, 5, 12, 88, 9));
                    break;
                case 10:
                    enemies.Add(Boss(Mk("The Architect of Silence", EnemyPosition.Mid, DamageType.Magic, 1500, 52, 25, 14, 90, 6)));
                    enemies.Add(Mk("Suppressed Memory", EnemyPosition.Mid, DamageType.Magic, 320, 40, 12, 11, 88, 5));
                    enemies.Add(Mk("Erased Thought", EnemyPosition.Back, DamageType.Range, 260, 36, 5, 13, 90, 8));
                    break;
                case 12:
                    enemies.Add(Boss(Mk("Denial", EnemyPosition.Front, DamageType.Physical, 1800, 48, 28, 11, 82, 4)));
                    enemies.Add(Mk("Grief", EnemyPosition.Mid, DamageType.Magic, 650, 46, 13, 14, 88, 6));
                    enemies.Add(Mk("Fear", EnemyPosition.Back, DamageType.Range, 560, 40, 5, 17, 92, 14));
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(level), "Boss levels are 5, 10, and 12.");
            }

            return enemies;
        }

        private static List<EnemyState> GenerateRandomEncounter(int level, System.Random random)
        {
            var enemies = new List<EnemyState>();
            int tier = Math.Max(0, Math.Min(2, (level - 1) / 4));
            float scale = 1f + (level - 1) * 0.11f;

            enemies.Add(Pick(FrontlineEnemies[tier], random).Create(scale));

            if (level <= 2)
            {
                EnemyTemplate[][] supportPools = random.Next(2) == 0 ? MidlineEnemies : BacklineEnemies;
                enemies.Add(Pick(supportPools[tier], random).Create(scale));
                return enemies;
            }

            enemies.Add(Pick(MidlineEnemies[tier], random).Create(scale));
            enemies.Add(Pick(BacklineEnemies[tier], random).Create(scale));

            if (level >= 4 && random.Next(100) < 65)
            {
                EnemyTemplate[][] extraPool = random.Next(3) switch
                {
                    0 => FrontlineEnemies,
                    1 => MidlineEnemies,
                    _ => BacklineEnemies
                };
                enemies.Add(Pick(extraPool[tier], random).Create(scale));
            }

            return enemies;
        }

        private static EnemyState Boss(EnemyState enemy)
        {
            enemy.IsBoss = true;
            return enemy;
        }

        private static EnemyState Mk(string name, EnemyPosition pos, DamageType dmgType, int hp, int atk, int def, int spd, int acc, int eva, int mxMp = 0)
        {
            return new EnemyState(name, pos, dmgType, hp, atk, def, spd, acc, eva, mxMp);
        }

        private static EnemyTemplate Pick(EnemyTemplate[] pool, System.Random random)
        {
            return pool[random.Next(pool.Length)];
        }

        private struct EnemyTemplate
        {
            private readonly string name;
            private readonly EnemyPosition position;
            private readonly DamageType damageType;
            private readonly int hp;
            private readonly int attack;
            private readonly int defense;
            private readonly int speed;
            private readonly int accuracy;
            private readonly int evasion;
            private readonly int maxMagicPoints;

            public EnemyTemplate(string name, EnemyPosition position, DamageType damageType, int hp, int attack, int defense, int speed, int accuracy, int evasion, int maxMagicPoints = 0)
            {
                this.name = name;
                this.position = position;
                this.damageType = damageType;
                this.hp = hp;
                this.attack = attack;
                this.defense = defense;
                this.speed = speed;
                this.accuracy = accuracy;
                this.evasion = evasion;
                this.maxMagicPoints = maxMagicPoints;
            }

            public EnemyState Create(float scale)
            {
                int scaledHp = Math.Max(1, CombatMath.FloorToInt(hp * scale));
                int scaledAttack = Math.Max(1, CombatMath.FloorToInt(attack * (0.95f + scale * 0.05f)));
                int scaledDefense = Math.Max(0, CombatMath.FloorToInt(defense * (0.95f + scale * 0.05f)));
                return Mk(name, position, damageType, scaledHp, scaledAttack, scaledDefense, speed, accuracy, evasion, maxMagicPoints);
            }
        }

        private static readonly EnemyTemplate[][] FrontlineEnemies =
        {
            new[]
            {
                new EnemyTemplate("Goblin Guard",   EnemyPosition.Front, DamageType.Physical, 100, 22,  8, 8, 80, 3),
                new EnemyTemplate("Orc Warrior",    EnemyPosition.Front, DamageType.Physical, 125, 28, 10, 8, 80, 3),
                new EnemyTemplate("Stone Knight",   EnemyPosition.Front, DamageType.Physical, 150, 32, 14, 8, 82, 5),
                new EnemyTemplate("Void Crusher",   EnemyPosition.Front, DamageType.Physical, 150, 30, 12, 9, 80, 3),
                // Skeleton (Scythe) — PHY Front, muncul mulai Floor 3-4
                // Diexclude dari floor 1-2 via GenerateRandomEncounter (level <= 2 hanya spawn 2 musuh)
                new EnemyTemplate("Skeleton",       EnemyPosition.Front, DamageType.Physical, 140, 30, 11, 9, 82, 4),
            },
            new[]
            {
                new EnemyTemplate("Withered Sentinel", EnemyPosition.Front, DamageType.Physical, 250, 38, 18, 9, 82, 4),
                new EnemyTemplate("Tome Colossus", EnemyPosition.Front, DamageType.Physical, 290, 40, 20, 8, 80, 4),
                new EnemyTemplate("War Revenant", EnemyPosition.Front, DamageType.Physical, 340, 42, 22, 9, 82, 4),
                new EnemyTemplate("Siege Phantom", EnemyPosition.Front, DamageType.Physical, 300, 38, 18, 10, 80, 3)
            },
            new[]
            {
                new EnemyTemplate("Siegebreaker", EnemyPosition.Front, DamageType.Physical, 410, 44, 24, 9, 82, 3),
                new EnemyTemplate("Ash Vanguard", EnemyPosition.Front, DamageType.Physical, 360, 40, 20, 10, 80, 3),
                new EnemyTemplate("Abyssal Paladin", EnemyPosition.Front, DamageType.Physical, 500, 46, 26, 10, 82, 4),
                new EnemyTemplate("Void Echo", EnemyPosition.Front, DamageType.Physical, 450, 42, 22, 11, 80, 4)
            }
        };

        private static readonly EnemyTemplate[][] MidlineEnemies =
        {
            new[]
            {
                new EnemyTemplate("Dark Acolyte", EnemyPosition.Mid, DamageType.Magic, 95,  24, 5, 10, 88, 0, 60),
                new EnemyTemplate("Hexblade",     EnemyPosition.Mid, DamageType.Magic, 115, 28, 6, 11, 88, 0, 80),
                new EnemyTemplate("Soul Wraith",  EnemyPosition.Mid, DamageType.Magic, 125, 32, 7, 11, 90, 0, 90),
                // Vampire — MAG Mid, resource terbatas; tidak menggantikan Dark Acolyte
                new EnemyTemplate("Vampire",      EnemyPosition.Mid, DamageType.Magic, 120, 30, 6, 12, 90, 5, 70),
            },
            new[]
            {
                new EnemyTemplate("Sorrow Witch", EnemyPosition.Mid, DamageType.Magic, 210, 36, 8, 12, 88, 4),
                new EnemyTemplate("Dream Reader", EnemyPosition.Mid, DamageType.Magic, 235, 38, 9, 12, 90, 6),
                new EnemyTemplate("Bone Shaman", EnemyPosition.Mid, DamageType.Magic, 250, 40, 10, 12, 88, 5)
            },
            new[]
            {
                new EnemyTemplate("Chaos Mage", EnemyPosition.Mid, DamageType.Magic, 300, 42, 11, 13, 90, 6),
                new EnemyTemplate("Null Scholar", EnemyPosition.Mid, DamageType.Magic, 350, 44, 12, 14, 90, 6),
                new EnemyTemplate("Grief", EnemyPosition.Mid, DamageType.Magic, 650, 46, 13, 14, 88, 6)
            }
        };

        private static readonly EnemyTemplate[][] BacklineEnemies =
        {
            new[]
            {
                new EnemyTemplate("Goblin Archer", EnemyPosition.Back, DamageType.Range, 80, 18, 2, 9, 85, 8),
                new EnemyTemplate("Hawk Scout", EnemyPosition.Back, DamageType.Range, 95, 24, 3, 13, 90, 10),
                new EnemyTemplate("Plague Sniper", EnemyPosition.Back, DamageType.Range, 110, 26, 3, 13, 92, 11)
            },
            new[]
            {
                new EnemyTemplate("Ash Drifter", EnemyPosition.Back, DamageType.Range, 190, 30, 4, 14, 90, 10),
                new EnemyTemplate("Script Phantom", EnemyPosition.Back, DamageType.Range, 210, 32, 4, 15, 90, 11),
                new EnemyTemplate("Ruin Archer", EnemyPosition.Back, DamageType.Range, 230, 34, 4, 15, 92, 12)
            },
            new[]
            {
                new EnemyTemplate("Phantom Sniper", EnemyPosition.Back, DamageType.Range, 260, 36, 4, 16, 92, 13),
                new EnemyTemplate("Extinction Archer", EnemyPosition.Back, DamageType.Range, 300, 38, 5, 17, 92, 14),
                new EnemyTemplate("Fear", EnemyPosition.Back, DamageType.Range, 560, 40, 5, 17, 92, 14)
            }
        };
    }
}