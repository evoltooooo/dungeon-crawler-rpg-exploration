using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LostMemories.Combat
{

    [System.Serializable]
    public class EnemyAnimatorEntry
    {
        public string enemyName;                  // Nama enemy, misal "Goblin Guard"
        public RuntimeAnimatorController animController;  // Drag OrcAnimController, dll
    }

    [System.Serializable]
    public class EnemyTypeFallback
    {
        public DamageType damageType;             // Physical / Magic / Range
        public RuntimeAnimatorController animController; // Controller default untuk tipe ini
    }

    public class BattleManager : MonoBehaviour
    {
        [Header("Combat Setup")]
        [SerializeField] private int startingFloor = 1;
        [SerializeField] private bool startBattleOnStart = true;
        [SerializeField] private bool useFixedRandomSeed;
        [SerializeField] private int randomSeed;

        [Header("UI References")]
        [SerializeField] private TMP_Text battleLogText;
        [SerializeField] private TMP_Text playerHpText;
        [SerializeField] private TMP_Text playerSpText;
        [SerializeField] private TMP_Text playerGaugeText;

        [Header("Player Health UI")]
        [SerializeField] private bool autoCreatePlayerHud = true;
        [SerializeField] private Transform playerHudContainer;
        [SerializeField] private PlayerHealthView playerHealthView;
        [SerializeField] private PlayerResourceView playerHpResourceView;
        [SerializeField] private Image playerHpFillImage;
        [SerializeField] private TMP_Text playerHpBarText;

        [Header("Player Resource UI")]
        [SerializeField] private PlayerResourceView playerSpResourceView;
        [SerializeField] private Image playerSpFillImage;
        [SerializeField] private TMP_Text playerSpBarText;
        [SerializeField] private PlayerResourceView playerGaugeResourceView;
        [SerializeField] private Image playerGaugeFillImage;
        [SerializeField] private TMP_Text playerGaugeBarText;

        [Header("Clean HUD Text")]
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private TMP_Text goldText;
        [SerializeField] private TMP_Text activeCompanionText;
        [SerializeField] private TMP_Text currentStanceText;

        [Header("Secondary Character Panel")]
        [SerializeField] private GameObject characterPanel;
        [SerializeField] private TMP_Text characterDetailsText;

        [Header("Enemy UI")]
        [SerializeField] private EnemyCardUI enemyCardPrefab;
        [SerializeField] private Transform enemyContainer;

        [Header("Visual Controllers")]
        [SerializeField] private Animator playerAnimator;

        // Mapping nama spesifik → AnimatorController
        [SerializeField] private EnemyAnimatorEntry[] enemyAnimatorMap;
        // Fallback per tipe damage — dipakai kalau nama enemy tidak ada di map di atas
        [SerializeField] private EnemyTypeFallback[] enemyTypeFallbacks;

        [Header("Turn Timing")]
        [SerializeField] private float playerActionDelay = 0.25f;
        [SerializeField] private float enemyActionDelay = 0.5f;
        [SerializeField] private float battleEndDelay = 0.75f;

        private LostMemoriesCombatSystem combatSystem;
        private Coroutine battleRoutine;
        private readonly StringBuilder battleLogBuilder = new StringBuilder();

        private bool acceptingPlayerInput;
        private bool waitingForPlayerAction;
        private bool hasPendingPlayerAction;
        private bool battleEnded;
        private CombatAction pendingPlayerAction;
        private readonly List<EnemyCardUI> enemyCards = new();
        private readonly List<EnemyView> enemyViews = new();
        private BattleChoicePanel choicePanel;
        private static Sprite resourceBarSprite;

        // TARGETING SYSTEM
        private bool isTargeting;

        public LostMemoriesCombatSystem CombatSystem => combatSystem;
        public bool IsAcceptingPlayerInput => acceptingPlayerInput;

        private void Start()
        {
            combatSystem = useFixedRandomSeed
                ? new LostMemoriesCombatSystem(randomSeed)
                : new LostMemoriesCombatSystem();
            EnsureChoicePanel();
            EnsurePlayerHud();

            if (startBattleOnStart)
            {
                StartFloorBattle(startingFloor);
            }
        }

        // =========================
        // BATTLE START
        // =========================
        public void StartFloorBattle(int floor)
        {
            if (combatSystem == null)
            {
                combatSystem = useFixedRandomSeed
                    ? new LostMemoriesCombatSystem(randomSeed)
                    : new LostMemoriesCombatSystem();
            }

            EnsureChoicePanel();
            EnsurePlayerHud();

            if (battleRoutine != null)
                StopCoroutine(battleRoutine);

            combatSystem.StartFloor(floor);

            SpawnEnemyCards();

            battleEnded = false;
            acceptingPlayerInput = false;
            waitingForPlayerAction = false;
            hasPendingPlayerAction = false;
            isTargeting = false;

            ClearBattleLog();
            AppendLog($"Memasuki Floor {floor}");

            RefreshBattlePresentation();
            battleRoutine = StartCoroutine(BattleLoop());
        }

        // =========================
        // ACTION STARTERS (called by BattleButton)
        // =========================

        public void BeginAttack()
        {
            if (!acceptingPlayerInput) return;

            isTargeting = true;
            pendingPlayerAction = CombatAction.Attack(-1);

            AppendLog("Pilih target musuh.");
        }

        public void BeginSkill(int skillSlot)
        {
            if (!acceptingPlayerInput) return;

            if (!IsValidSkillSlot(skillSlot))
            {
                AppendLog("Skill belum tersedia.");
                return;
            }

            if (IsTargetlessSkill(skillSlot))
            {
                UseSkill(skillSlot, -1);
                return;
            }

            isTargeting = true;
            pendingPlayerAction = CombatAction.Skill(skillSlot, -1);

            AppendLog("Pilih target skill.");
        }

        public void OpenSkillPanel()
        {
            if (!acceptingPlayerInput) return;

            EnsureChoicePanel();
            choicePanel.ShowSkills();
        }

        // =========================
        // TARGET SELECTION (enemy click)
        // =========================
        public void SelectEnemy(int enemyIndex)
        {
            if (!isTargeting || !acceptingPlayerInput)
                return;

            if (enemyIndex < 0 || enemyIndex >= combatSystem.Enemies.Count)
                return;

            if (combatSystem.Enemies[enemyIndex].Hp <= 0)
                return;

            CombatAction action = pendingPlayerAction;

            if (action.Type == CombatActionType.Attack)
            {
                if (!IsValidAttackTarget(enemyIndex))
                {
                    AppendLog("Target serangan tidak valid.");
                    return;
                }

                isTargeting = false;
                AttackEnemy(enemyIndex);
                return;
            }
            else if (action.Type == CombatActionType.Skill)
            {
                if (!IsValidSkillTarget(action.SkillSlot, enemyIndex))
                {
                    AppendLog("Target skill tidak valid.");
                    return;
                }

                isTargeting = false;
                UseSkill(action.SkillSlot, enemyIndex);
            }
        }

        // =========================
        // EXISTING ACTIONS
        // =========================
        public void AttackEnemy(int enemyIndex)
        {
            if (!CanSubmitPlayerAction())
                return;

            if (!IsValidAttackTarget(enemyIndex))
            {
                AppendLog("Target serangan tidak valid.");
                return;
            }

            SubmitPlayerAction(CombatAction.Attack(enemyIndex));
        }

        public void UseSkill(int skillSlot, int targetIndex)
        {
            if (!CanSubmitPlayerAction())
                return;

            if (!IsValidSkillSlot(skillSlot))
            {
                AppendLog("Skill belum tersedia.");
                return;
            }

            if (!IsTargetlessSkill(skillSlot) && !IsValidSkillTarget(skillSlot, targetIndex))
            {
                AppendLog("Target skill tidak valid.");
                return;
            }

            SubmitPlayerAction(CombatAction.Skill(skillSlot, targetIndex));
        }

        public void UseItem(int itemIndex)
        {
            if (!CanSubmitPlayerAction())
                return;

            if (itemIndex < 0 || itemIndex >= combatSystem.Player.Bag.Count)
            {
                AppendLog("Item tidak tersedia di tas.");
                return;
            }

            SubmitPlayerAction(CombatAction.Item(itemIndex));
        }

        public void OpenItemPanel()
        {
            if (!CanSubmitPlayerAction())
                return;

            EnsureChoicePanel();
            choicePanel.ShowItems();
        }

        public void SwitchStance(int stanceIndex)
        {
            if (!CanSubmitPlayerAction())
                return;

            if (stanceIndex < 0 || stanceIndex > 2)
            {
                AppendLog("Stance tidak valid.");
                return;
            }

            if (stanceIndex >= combatSystem.Player.Loadout.Length)
            {
                AppendLog("Stance belum tersedia.");
                return;
            }

            if (combatSystem.Player.Loadout[stanceIndex] < 0)
            {
                AppendLog("Stance kosong.");
                return;
            }

            int companionIndex = combatSystem.Player.Loadout[stanceIndex];
            if (companionIndex >= combatSystem.Companions.Count || combatSystem.Companions[companionIndex].Data == null)
            {
                AppendLog("Companion stance belum dikonfigurasi.");
                return;
            }

            isTargeting = false;
            SubmitPlayerAction(CombatAction.Switch((DamageType)stanceIndex));
        }

        public void UseKimezawa()
        {
            if (!CanSubmitPlayerAction())
                return;

            if (combatSystem.Player.Gauge <= 0)
            {
                AppendLog("Gauge Kimezawa masih kosong.");
                return;
            }

            SubmitPlayerAction(CombatAction.Kimezawa());
        }

        public void UseKimewaza()
        {
            UseKimezawa();
        }

        public void OpenGrowthPointPanel()
        {
            EnsureChoicePanel();
            choicePanel.ShowGrowthPoints();
        }

        public void ToggleCharacterPanel()
        {
            if (characterPanel == null)
            {
                return;
            }

            characterPanel.SetActive(!characterPanel.activeSelf);
            RefreshCharacterPanel();
        }

        public void CloseChoicePanel()
        {
            if (choicePanel != null)
            {
                choicePanel.Hide();
            }
        }

        public void LogUnavailableSkill(string skillName)
        {
            AppendLog($"{skillName} belum tersedia pada fase ini.");
        }

        public void SpendGrowthPoint(int statIndex)
        {
            if (combatSystem == null)
                return;

            if (statIndex < 0 || statIndex > 5)
            {
                AppendLog("Stat Growth Point tidak valid.");
                return;
            }

            int before = combatSystem.Player.GrowthPoints;
            if (before <= 0)
            {
                AppendLog("Growth Points belum tersedia.");
                return;
            }

            combatSystem.SpendGrowthPoint(statIndex);
            if (combatSystem.Player.GrowthPoints < before)
            {
                AppendLog($"Growth Point digunakan: {GrowthPointLabel(statIndex)}");
                RefreshBattlePresentation();
            }
        }

        public void SpendGrowthPointHp() => SpendGrowthPoint(0);
        public void SpendGrowthPointAttack() => SpendGrowthPoint(1);
        public void SpendGrowthPointDefense() => SpendGrowthPoint(2);
        public void SpendGrowthPointSpeed() => SpendGrowthPoint(3);
        public void SpendGrowthPointAccuracy() => SpendGrowthPoint(4);
        public void SpendGrowthPointEvasion() => SpendGrowthPoint(5);

        public bool CanUsePhysicalSkill()
        {
            return CanUseSkill((int)DamageType.Physical);
        }

        public bool CanUseSkill(int skillSlot)
        {
            if (combatSystem == null || !IsValidSkillSlot(skillSlot))
            {
                return false;
            }

            Companion companion = combatSystem.Companions[combatSystem.Player.Loadout[skillSlot]];
            return companion.Data != null && combatSystem.Player.SkillPoints >= companion.Data.SkillPointCost;
        }

        public string GetSkillPanelLabel(int skillSlot)
        {
            if (combatSystem == null || !IsValidSkillSlot(skillSlot))
            {
                return $"{StanceName(skillSlot)}\nBelum tersedia.";
            }

            Companion companion = combatSystem.Companions[combatSystem.Player.Loadout[skillSlot]];
            CompanionData data = companion.Data;
            return $"{StanceName(skillSlot)} - {data.SkillName} ({data.SkillPointCost}SP)\n{data.Name}";
        }

        // =========================
        // CORE LOOP
        // =========================
        private IEnumerator BattleLoop()
        {
            while (!battleEnded)
            {
                foreach (TurnEntry turn in combatSystem.BuildTurnOrder())
                {
                    if (battleEnded) break;

                    if (turn.IsPlayer)
                        yield return PlayerTurnRoutine();
                    else
                        yield return EnemyTurnRoutine(turn.EnemyIndex);

                    RefreshBattlePresentation();
                }

                yield return null;
            }

            battleRoutine = null;
        }

        // =========================
        // PLAYER TURN
        // =========================
        private IEnumerator PlayerTurnRoutine()
        {
            acceptingPlayerInput = true;
            waitingForPlayerAction = true;
            hasPendingPlayerAction = false;
            isTargeting = false;

            AppendLog("Tentukan langkahmu.");
            OnPlayerTurnStarted();

            yield return new WaitUntil(() => hasPendingPlayerAction || battleEnded);

            acceptingPlayerInput = false;
            waitingForPlayerAction = false;

            if (battleEnded) yield break;

            CombatResult result = combatSystem.ProcessPlayerAction(pendingPlayerAction);

            AppendResultLogs(result);
            RefreshHUD();

            yield return OnPlayerActionResolved(result);
            yield return new WaitForSeconds(playerActionDelay);

            if (result.BattleWon || result.BattleLost)
                yield return EndBattleRoutine(result);
        }

        // =========================
        // ENEMY TURN
        // =========================
        private IEnumerator EnemyTurnRoutine(int enemyIndex)
        {
            acceptingPlayerInput = false;

            if (enemyIndex < 0 || enemyIndex >= combatSystem.Enemies.Count ||
                combatSystem.Enemies[enemyIndex].Hp <= 0)
                yield break;

            AppendLog($"> {combatSystem.Enemies[enemyIndex].Name}");
            yield return OnEnemyTurnStarted(enemyIndex);

            CombatResult result = combatSystem.ProcessEnemyTurn(enemyIndex);

            AppendResultLogs(result);
            RefreshHUD();

            yield return OnEnemyActionResolved(enemyIndex, result);
            yield return new WaitForSeconds(enemyActionDelay);

            if (result.BattleWon || result.BattleLost)
                yield return EndBattleRoutine(result);
        }

        // =========================
        // INPUT SUBMISSION (SAFE)
        // =========================
        private void SubmitPlayerAction(CombatAction action)
        {
            if (!acceptingPlayerInput || !waitingForPlayerAction)
                return;

            pendingPlayerAction = action;
            hasPendingPlayerAction = true;
            acceptingPlayerInput = false;
        }

        // =========================
        // LOG SYSTEM
        // =========================
        private void AppendLog(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;

            battleLogBuilder.AppendLine(message);
            if (battleLogText != null)
                battleLogText.text = battleLogBuilder.ToString();
        }

        private void ClearBattleLog()
        {
            battleLogBuilder.Clear();
            if (battleLogText != null)
                battleLogText.text = string.Empty;
        }

        public void RefreshHUD()
        {
            if (combatSystem == null) return;

            PlayerState player = combatSystem.Player;

            if (playerHpText != null)
            {
                playerHpText.text = $"Lv {player.Level}\nGold {player.Gold}";
            }

            RefreshPlayerResourceViews(player);
            RefreshCleanHudText(player);
            RefreshCharacterPanel();

            if (playerSpText != null)
            {
                playerSpText.text = $"SP: {player.SkillPoints} / {player.MaxSkillPoints}\n"
                    + $"Companion: {ActiveCompanionName()}";
            }

            if (playerGaugeText != null)
            {
                playerGaugeText.text = $"Gauge: {player.Gauge} / {player.MaxGauge}\n"
                    + $"Stance: {StanceName((int)player.ActiveStance)}";
            }

            RefreshEnemyHealthViews();
        }

        private void RefreshPlayerResourceViews(PlayerState player)
        {
            RefreshPlayerHealthView(player);
            RefreshResourceView(playerSpResourceView, playerSpFillImage, playerSpBarText, "SP", player.SkillPoints, player.MaxSkillPoints);
            RefreshResourceView(playerGaugeResourceView, playerGaugeFillImage, playerGaugeBarText, "Gauge", player.Gauge, player.MaxGauge);
        }

        private void RefreshPlayerHealthView(PlayerState player)
        {
            if (playerHpResourceView != null)
            {
                playerHpResourceView.SetValue(player.Hp, player.MaxHp);
                return;
            }

            if (playerHealthView != null)
            {
                playerHealthView.SetHealth(player.Hp, player.MaxHp);
                return;
            }

            RefreshResourceView(null, playerHpFillImage, playerHpBarText, "HP", player.Hp, player.MaxHp);
        }

        private static void RefreshResourceView(PlayerResourceView resourceView, Image fillImage, TMP_Text valueText, string label, int current, int max)
        {
            max = Mathf.Max(0, max);
            current = Mathf.Clamp(current, 0, max);
            float fillAmount = max > 0 ? current / (float)max : 0f;

            if (resourceView != null)
            {
                resourceView.SetValue(current, max);
                return;
            }

            if (fillImage != null)
            {
                ConfigureResourceFillImage(fillImage);
                fillImage.fillAmount = fillAmount;
            }

            if (valueText != null)
            {
                valueText.text = $"{label}: {current} / {max}";
            }
        }

        private static void ConfigureResourceFillImage(Image fillImage)
        {
            if (fillImage == null)
            {
                return;
            }

            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
            fillImage.fillClockwise = true;
        }

        private void RefreshCleanHudText(PlayerState player)
        {
            if (levelText != null)
            {
                levelText.text = $"Lv {player.Level}";
            }

            if (goldText != null)
            {
                goldText.text = $"Gold {player.Gold}";
            }

            if (activeCompanionText != null)
            {
                activeCompanionText.text = $"Companion: {ActiveCompanionName()}";
            }

            if (currentStanceText != null)
            {
                currentStanceText.text = $"Stance: {StanceName((int)player.ActiveStance)}";
            }
        }

        private void RefreshCharacterPanel()
        {
            if (characterDetailsText == null || combatSystem == null)
            {
                return;
            }

            PlayerState player = combatSystem.Player;
            characterDetailsText.text =
                $"Level {player.Level}\n"
                + $"XP {player.Experience} / {player.NextExperience}\n"
                + $"GP {player.GrowthPoints}\n\n"
                + $"ATK {player.Attack}\n"
                + $"DEF {player.Defense}\n"
                + $"SPD {player.Speed}\n"
                + $"ACC {player.Accuracy}%\n"
                + $"EVA {player.Evasion}%\n\n"
                + $"Companion: {ActiveCompanionName()}\n"
                + $"Stance: {StanceName((int)player.ActiveStance)}\n"
                + $"Skill: {ActiveSkillSummary()}\n"
                + $"Weapon: {ActiveWeaponSummary()}";
        }

        private void RefreshEnemyHealthViews()
        {
            if (combatSystem == null)
            {
                return;
            }

            for (int i = 0; i < enemyViews.Count; i++)
            {
                EnemyView enemyView = enemyViews[i];
                if (enemyView == null)
                {
                    continue;
                }

                if (i >= combatSystem.Enemies.Count)
                {
                    enemyView.SetHealth(0, 0);
                    continue;
                }

                EnemyState enemy = combatSystem.Enemies[i];
                enemyView.SetName(enemy.Name);
                enemyView.SetHealth(enemy.Hp, enemy.MaxHp);

                if (i < enemyCards.Count && enemyCards[i] != null)
                {
                    enemyCards[i].SetInteractable(enemy.Hp > 0);
                }
            }
        }

        private bool CanSubmitPlayerAction()
        {
            return combatSystem != null && acceptingPlayerInput && waitingForPlayerAction;
        }

        private bool IsValidAttackTarget(int enemyIndex)
        {
            if (enemyIndex < 0 || enemyIndex >= combatSystem.Enemies.Count)
                return false;

            foreach (int validTarget in combatSystem.ValidTargetsForBasicAttack())
            {
                if (validTarget == enemyIndex)
                    return true;
            }

            return false;
        }

        private bool IsValidSkillTarget(int skillSlot, int enemyIndex)
        {
            if (enemyIndex < 0 || enemyIndex >= combatSystem.Enemies.Count)
                return false;

            foreach (int validTarget in combatSystem.ValidTargetsForSkill(skillSlot))
            {
                if (validTarget == enemyIndex)
                    return true;
            }

            return false;
        }

        private bool IsValidSkillSlot(int skillSlot)
        {
            if (skillSlot < 0 || skillSlot >= combatSystem.Player.Loadout.Length)
                return false;

            int companionIndex = combatSystem.Player.Loadout[skillSlot];
            return companionIndex >= 0
                && companionIndex < combatSystem.Companions.Count
                && combatSystem.Companions[companionIndex].Data != null;
        }

        private bool IsTargetlessSkill(int skillSlot)
        {
            if (!IsValidSkillSlot(skillSlot))
                return false;

            Companion companion = combatSystem.Companions[combatSystem.Player.Loadout[skillSlot]];
            return companion.Data != null && (companion.Data.Name == "Mira" || companion.Data.Name == "Eira");
        }

        private string ActiveSkillSummary()
        {
            if (combatSystem == null)
                return "-";

            int activeSkillSlot = (int)combatSystem.Player.ActiveStance;
            if (!IsValidSkillSlot(activeSkillSlot))
                return "-";

            Companion companion = combatSystem.Companions[combatSystem.Player.Loadout[activeSkillSlot]];
            return companion.Data != null
                ? $"{companion.Data.SkillName} ({companion.Data.SkillPointCost}SP)"
                : "-";
        }

        private string ActiveWeaponSummary()
        {
            if (combatSystem == null)
                return "-";

            int activeSkillSlot = (int)combatSystem.Player.ActiveStance;
            if (!IsValidSkillSlot(activeSkillSlot))
                return "-";

            Companion companion = combatSystem.Companions[combatSystem.Player.Loadout[activeSkillSlot]];
            return companion.Data != null ? WeaponSummary(companion.Data) : "-";
        }

        private static string WeaponSummary(CompanionData data)
        {
            if (data == null || string.IsNullOrWhiteSpace(data.WeaponName) || data.WeaponName == "-")
            {
                return "-";
            }

            string multiplier = data.WeaponDamageMultiplier > 1.001f || data.WeaponDamageMultiplier < 0.999f
                ? $" x{data.WeaponDamageMultiplier:0.##}"
                : string.Empty;

            return $"{data.WeaponName} (+{data.WeaponAttackBonus} ATK, +{data.WeaponAccuracyBonus}% ACC{multiplier})";
        }

        private static string StanceName(int stanceIndex)
        {
            switch ((DamageType)stanceIndex)
            {
                case DamageType.Physical:
                    return "Physical";
                case DamageType.Magic:
                    return "Magic";
                case DamageType.Range:
                    return "Range";
                default:
                    return "Unknown";
            }
        }

        private static string GrowthPointLabel(int statIndex)
        {
            switch (statIndex)
            {
                case 0:
                    return "HP +30";
                case 1:
                    return "ATK +4";
                case 2:
                    return "DEF +2";
                case 3:
                    return "SPD +2";
                case 4:
                    return "ACC +2%";
                case 5:
                    return "EVA +3%";
                default:
                    return "stat tidak dikenal";
            }
        }

        // 🆕 FUNGSI SPAWN BARU (Otomatis mendeteksi animasi musuh)
        private void SpawnEnemyCards()
        {
            // Hapus card lama
            foreach (EnemyCardUI card in enemyCards)
            {
                Destroy(card.gameObject);
            }
            enemyCards.Clear();
            enemyViews.Clear();

            // Spawn card baru
            for (int i = 0; i < combatSystem.Enemies.Count; i++)
            {
                EnemyCardUI card = Instantiate(enemyCardPrefab, enemyContainer);

                // Cari AnimatorController yang cocok berdasarkan nama enemy
                RuntimeAnimatorController controller = FindAnimatorForEnemy(combatSystem.Enemies[i].Name);
                card.Setup(this, i, controller);

                enemyCards.Add(card);
                enemyViews.Add(card.View);
            }
        }

        private string ActiveCompanionName()
        {
            if (combatSystem == null)
                return "-";

            int activeSkillSlot = (int)combatSystem.Player.ActiveStance;
            if (!IsValidSkillSlot(activeSkillSlot))
                return "-";

            Companion companion = combatSystem.Companions[combatSystem.Player.Loadout[activeSkillSlot]];
            return companion.Data != null ? companion.Data.Name : "-";
        }

        // Cari AnimatorController untuk enemy:
        // 1. Exact match nama (prioritas tertinggi)
        // 2. Fallback berdasarkan DamageType enemy
        private RuntimeAnimatorController FindAnimatorForEnemy(string enemyName)
        {
            EnemyState enemy = combatSystem.Enemies.Find(e => e.Name == enemyName);

            // Priority 1: exact name match
            if (enemyAnimatorMap != null)
            {
                foreach (EnemyAnimatorEntry entry in enemyAnimatorMap)
                {
                    if (entry.enemyName == enemyName && entry.animController != null)
                        return entry.animController;
                }
            }

            // Priority 2: fallback berdasarkan DamageType
            if (enemy != null && enemyTypeFallbacks != null)
            {
                foreach (EnemyTypeFallback fallback in enemyTypeFallbacks)
                {
                    if (fallback.damageType == enemy.DamageType && fallback.animController != null)
                        return fallback.animController;
                }
            }

            return null;
        }

        private void RefreshBattlePresentation()
        {
            RefreshHUD();
            OnBattleStateChanged();
        }

        private void EnsureChoicePanel()
        {
            if (choicePanel != null)
            {
                return;
            }

            choicePanel = GetComponent<BattleChoicePanel>();
            if (choicePanel == null)
            {
                choicePanel = gameObject.AddComponent<BattleChoicePanel>();
            }

            choicePanel.Initialize(this);
        }

        private void EnsurePlayerHud()
        {
            if (!autoCreatePlayerHud || HasPlayerResourceViews())
            {
                return;
            }

            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                canvas = FindFirstObjectByType<Canvas>();
            }

            if (canvas == null)
            {
                return;
            }

            Transform parent = playerHudContainer != null ? playerHudContainer : canvas.transform;

            GameObject root = new GameObject("PlayerCombatHud", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            root.transform.SetParent(parent, false);
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.anchorMin = new Vector2(0f, 0f);
            rootRect.anchorMax = new Vector2(0f, 0f);
            rootRect.pivot = new Vector2(0f, 0f);
            rootRect.anchoredPosition = new Vector2(32f, 850f);
            rootRect.sizeDelta = new Vector2(420f, 190f);

            Image background = root.GetComponent<Image>();
            background.color = new Color(0.035f, 0.035f, 0.05f, 0.9f);

            VerticalLayoutGroup rootLayout = root.GetComponent<VerticalLayoutGroup>();
            rootLayout.padding = new RectOffset(18, 18, 14, 14);
            rootLayout.spacing = 8f;
            rootLayout.childControlHeight = true;
            rootLayout.childControlWidth = true;
            rootLayout.childForceExpandHeight = false;

            GameObject topRow = CreateHorizontalGroup("Summary", root.transform, 28f, 10f);
            levelText = levelText != null ? levelText : CreateHudText("LevelText", topRow.transform, 18, TextAlignmentOptions.Left);
            goldText = goldText != null ? goldText : CreateHudText("GoldText", topRow.transform, 18, TextAlignmentOptions.Right);

            playerHpResourceView = CreateResourceBar(root.transform, "HP", new Color(0.23f, 0.82f, 0.35f, 1f));
            playerSpResourceView = CreateResourceBar(root.transform, "SP", new Color(0.28f, 0.55f, 1f, 1f));
            playerGaugeResourceView = CreateResourceBar(root.transform, "Gauge", new Color(1f, 0.72f, 0.18f, 1f));

            GameObject bottomRow = CreateHorizontalGroup("BattleContext", root.transform, 28f, 10f);
            activeCompanionText = activeCompanionText != null ? activeCompanionText : CreateHudText("ActiveCompanionText", bottomRow.transform, 16, TextAlignmentOptions.Left);
            currentStanceText = currentStanceText != null ? currentStanceText : CreateHudText("CurrentStanceText", bottomRow.transform, 16, TextAlignmentOptions.Right);

            if (characterPanel == null || characterDetailsText == null)
            {
                CreateCharacterPanel(canvas.transform);
            }

            HideLegacyPlayerResourceText();
        }

        private bool HasPlayerResourceViews()
        {
            return playerHpResourceView != null
                && playerSpResourceView != null
                && playerGaugeResourceView != null;
        }

        private PlayerResourceView CreateResourceBar(Transform parent, string label, Color fillColor)
        {
            GameObject row = new GameObject($"{label}Resource", typeof(RectTransform), typeof(PlayerResourceView), typeof(HorizontalLayoutGroup));
            row.transform.SetParent(parent, false);
            LayoutElement rowLayoutElement = row.AddComponent<LayoutElement>();
            rowLayoutElement.preferredHeight = 30f;

            HorizontalLayoutGroup rowLayout = row.GetComponent<HorizontalLayoutGroup>();
            rowLayout.spacing = 8f;
            rowLayout.childControlHeight = true;
            rowLayout.childControlWidth = false;
            rowLayout.childForceExpandHeight = true;
            rowLayout.childForceExpandWidth = false;

            TMP_Text labelText = CreateHudText("Label", row.transform, 15, TextAlignmentOptions.Left);
            labelText.text = label;
            LayoutElement labelLayout = labelText.gameObject.AddComponent<LayoutElement>();
            labelLayout.preferredWidth = 58f;

            GameObject barBackgroundObject = new GameObject("BarBG", typeof(RectTransform), typeof(Image));
            barBackgroundObject.transform.SetParent(row.transform, false);
            Image barBackground = barBackgroundObject.GetComponent<Image>();
            barBackground.sprite = GetResourceBarSprite();
            barBackground.color = new Color(0.12f, 0.12f, 0.16f, 1f);
            LayoutElement barLayout = barBackgroundObject.AddComponent<LayoutElement>();
            barLayout.preferredHeight = 18f;
            barLayout.flexibleWidth = 1f;

            GameObject fillObject = new GameObject("BarFill", typeof(RectTransform), typeof(Image));
            fillObject.transform.SetParent(barBackgroundObject.transform, false);
            RectTransform fillRect = fillObject.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(2f, 2f);
            fillRect.offsetMax = new Vector2(-2f, -2f);

            Image fillImage = fillObject.GetComponent<Image>();
            fillImage.sprite = GetResourceBarSprite();
            fillImage.color = fillColor;
            ConfigureResourceFillImage(fillImage);

            RectTransform fillImageRect = fillImage.GetComponent<RectTransform>();
            fillImageRect.offsetMin = Vector2.zero;
            fillImageRect.offsetMax = Vector2.zero;

            TMP_Text valueText = CreateHudText("ValueText", row.transform, 15, TextAlignmentOptions.Right);
            LayoutElement valueLayout = valueText.gameObject.AddComponent<LayoutElement>();
            valueLayout.preferredWidth = 112f;

            PlayerResourceView view = row.GetComponent<PlayerResourceView>();
            view.Configure(label, fillImage, valueText);
            return view;
        }

        private static Sprite GetResourceBarSprite()
        {
            if (resourceBarSprite != null)
            {
                return resourceBarSprite;
            }

            resourceBarSprite = Sprite.Create(
                Texture2D.whiteTexture,
                new Rect(0f, 0f, Texture2D.whiteTexture.width, Texture2D.whiteTexture.height),
                new Vector2(0.5f, 0.5f));
            resourceBarSprite.name = "RuntimeResourceBarSprite";
            return resourceBarSprite;
        }

        private void CreateCharacterPanel(Transform parent)
        {
            GameObject panelObject = new GameObject("CharacterPanel", typeof(RectTransform), typeof(Image));
            panelObject.transform.SetParent(parent, false);
            RectTransform panelRect = panelObject.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0f, 0f);
            panelRect.anchorMax = new Vector2(0f, 0f);
            panelRect.pivot = new Vector2(0f, 0f);
            panelRect.anchoredPosition = new Vector2(464f, 32f);
            panelRect.sizeDelta = new Vector2(300f, 260f);

            Image background = panelObject.GetComponent<Image>();
            background.color = new Color(0.035f, 0.035f, 0.05f, 0.95f);

            characterDetailsText = CreateHudText("CharacterDetailsText", panelObject.transform, 16, TextAlignmentOptions.Left);
            RectTransform textRect = characterDetailsText.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(18f, 14f);
            textRect.offsetMax = new Vector2(-18f, -14f);

            characterPanel = panelObject;
            characterPanel.SetActive(false);
        }

        private static GameObject CreateHorizontalGroup(string name, Transform parent, float preferredHeight, float spacing)
        {
            GameObject groupObject = new GameObject(name, typeof(RectTransform), typeof(HorizontalLayoutGroup));
            groupObject.transform.SetParent(parent, false);
            LayoutElement layoutElement = groupObject.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = preferredHeight;

            HorizontalLayoutGroup layout = groupObject.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = spacing;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = true;
            layout.childForceExpandWidth = true;
            return groupObject;
        }

        private static TMP_Text CreateHudText(string name, Transform parent, int fontSize, TextAlignmentOptions alignment)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(parent, false);
            TMP_Text text = textObject.GetComponent<TMP_Text>();
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.raycastTarget = false;
            text.text = string.Empty;
            return text;
        }

        private void HideLegacyPlayerResourceText()
        {
            SetLegacyHudTextVisible(playerHpText, false);
            SetLegacyHudTextVisible(playerSpText, false);
            SetLegacyHudTextVisible(playerGaugeText, false);
        }

        private static void SetLegacyHudTextVisible(TMP_Text text, bool visible)
        {
            if (text != null)
            {
                text.gameObject.SetActive(visible);
            }
        }

        // =========================
        // HOOKS
        // =========================
        protected virtual void OnPlayerTurnStarted() { }
        protected virtual IEnumerator OnEnemyTurnStarted(int enemyIndex) { yield return null; }
        
        protected virtual IEnumerator OnPlayerActionResolved(CombatResult result)
        {
            // Jalan selama ada hit (termasuk RESIST/WEAK) — hanya skip kalau miss total
            bool anyHit = result.DamageResults.Count > 0;
            if (anyHit)
            {
                // 1. Player attack animation — selalu jalan saat ada hit
                if (playerAnimator != null)
                {
                    // Pilih trigger animasi sesuai stance aktif
                    string attackTrigger = combatSystem.Player.ActiveStance switch
                    {
                        DamageType.Magic   => "TrgAttack2",
                        DamageType.Range   => "TrgAttack3",
                        _                  => "TrgAttack"   // Physical (default)
                    };
                    playerAnimator.SetTrigger(attackTrigger);
                }

                yield return new WaitForSeconds(0.2f);

                // 2. Enemy hit & death animation
                int targetIndex = pendingPlayerAction.TargetIndex;
                if (targetIndex >= 0 && targetIndex < enemyCards.Count && targetIndex < combatSystem.Enemies.Count)
                {
                    EnemyState targetEnemy = combatSystem.Enemies[targetIndex];
                    if (targetEnemy.Hp <= 0)
                        enemyCards[targetIndex].PlayDeath();
                    else
                        enemyCards[targetIndex].PlayHit();
                }

                yield return new WaitForSeconds(0.4f);
            }
            else
            {
                yield return null;
            }
        }

        // 🆕 FUNGSI RESOLVED BARU (Memanggil PlayAttack dari card)
        protected virtual IEnumerator OnEnemyActionResolved(int enemyIndex, CombatResult result)
        {
            if (result.DamageResults.Count > 0)
            {
                // Trigger animasi attack di enemy card
                if (enemyIndex >= 0 && enemyIndex < enemyCards.Count)
                {
                    enemyCards[enemyIndex].PlayAttack();
                }

                yield return new WaitForSeconds(0.2f);

                // Trigger animasi hit di player
                if (playerAnimator != null)
                {
                    playerAnimator.SetTrigger("TrgHit");
                }

                yield return new WaitForSeconds(0.4f);
            }
            else
            {
                yield return null;
            }
        }

        protected virtual void OnBattleStateChanged() { }
        protected virtual void OnBattleWon(CombatResult victoryResult) { }
        protected virtual void OnBattleLost(CombatResult defeatResult) { }

        // =========================
        // END BATTLE
        // =========================
        private IEnumerator EndBattleRoutine(CombatResult triggerResult)
        {
            if (battleEnded) yield break;

            battleEnded = true;
            acceptingPlayerInput = false;
            waitingForPlayerAction = false;

            yield return new WaitForSeconds(battleEndDelay);

            if (triggerResult.BattleWon)
            {
                CombatResult victoryResult = combatSystem.ApplyVictory();
                AppendLog("INGATAN TERPULIHKAN");
                AppendResultLogs(victoryResult);
                RefreshHUD();
                OnBattleWon(victoryResult);
                EnsureChoicePanel();
                choicePanel.ShowVictory(victoryResult);
            }
            else if (triggerResult.BattleLost)
            {
                AppendLog("KAMU MENYERAH UNTUK MENGINGAT...");
                OnBattleLost(triggerResult);
            }

            RefreshBattlePresentation();
        }

        private void AppendResultLogs(CombatResult result)
        {
            foreach (string log in result.Logs)
                AppendLog(log);
        }
    }
}