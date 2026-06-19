using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LostMemories.Combat
{
    public sealed class BattleChoicePanel : MonoBehaviour
    {
        private BattleManager battleManager;
        private RectTransform panel;
        private TMP_Text titleText;
        private Transform content;

        public void Initialize(BattleManager manager)
        {
            battleManager = manager;
            BuildPanel();
            Hide();
        }

        public void ShowItems()
        {
            if (!TryShow("Gunakan Item"))
            {
                return;
            }

            PlayerState player = battleManager.CombatSystem.Player;
            if (player.Bag.Count == 0)
            {
                AddLabel("Tas kosong.");
                AddCloseButton();
                return;
            }

            for (int i = 0; i < player.Bag.Count; i++)
            {
                int itemIndex = i;
                ItemStack item = player.Bag[i];
                bool usable = item.Quantity > 0;
                string status = usable ? string.Empty : "\nBelum bisa dipakai.";
                AddButton(
                    $"{item.Name} (x{item.Quantity})\n{item.Description}{status}",
                    () =>
                    {
                        Hide();
                        battleManager.UseItem(itemIndex);
                    },
                    usable);
            }

            AddCloseButton();
        }

        public void ShowSkills()
        {
            if (!TryShow("Pilih Skill"))
            {
                return;
            }

            for (int i = 0; i < 3; i++)
            {
                int skillSlot = i;
                AddButton(battleManager.GetSkillPanelLabel(skillSlot), () =>
                {
                    Hide();
                    battleManager.BeginSkill(skillSlot);
                }, battleManager.CanUseSkill(skillSlot));
            }

            AddCloseButton();
        }

        public void ShowGrowthPoints()
        {
            if (!TryShow("Growth Points"))
            {
                return;
            }

            PlayerState player = battleManager.CombatSystem.Player;
            AddLabel($"Growth Points tersisa: {player.GrowthPoints}");

            AddGrowthButton("HP +30", $"Saat ini: {player.MaxHp} HP", 0);
            AddGrowthButton("ATK +4", $"Saat ini: {player.Attack}", 1);
            AddGrowthButton("DEF +2", $"Saat ini: {player.Defense}", 2);
            AddGrowthButton("SPD +2", $"Saat ini: {player.Speed}", 3);
            AddGrowthButton("ACC +2%", $"Saat ini: {player.Accuracy}%", 4);
            AddGrowthButton("EVA +3%", $"Saat ini: {player.Evasion}%", 5);
            AddCloseButton();
        }

        public void ShowVictory(CombatResult victoryResult)
        {
            if (!TryShow("Victory"))
            {
                return;
            }

            PlayerState player = battleManager.CombatSystem.Player;

            foreach (string log in victoryResult.Logs)
            {
                AddLabel(log);
            }

            AddLabel($"Lv {player.Level} | XP {player.Experience}/{player.NextExperience} | Gold {player.Gold}");

            if (player.GrowthPoints > 0)
            {
                AddButton($"Growth Points tersedia: {player.GrowthPoints}\nGunakan untuk memperkuat karakter.", ShowGrowthPoints, true);
            }

            AddCloseButton();
        }

        public void Hide()
        {
            if (panel != null)
            {
                panel.gameObject.SetActive(false);
            }
        }

        private bool TryShow(string title)
        {
            if (battleManager == null || battleManager.CombatSystem == null)
            {
                return false;
            }

            BuildPanel();
            panel.gameObject.SetActive(true);
            titleText.text = title;
            ClearContent();
            return true;
        }

        private void AddGrowthButton(string statName, string currentValue, int statIndex)
        {
            bool canSpend = battleManager.CombatSystem.Player.GrowthPoints > 0;
            AddButton($"{statName}\n{currentValue}", () =>
            {
                battleManager.SpendGrowthPoint(statIndex);
                ShowGrowthPoints();
            }, canSpend);
        }

        private void BuildPanel()
        {
            if (panel != null)
            {
                return;
            }

            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                canvas = FindFirstObjectByType<Canvas>();
            }

            Transform parent = canvas != null ? canvas.transform : transform;
            GameObject root = new GameObject("BattleChoicePanel", typeof(RectTransform), typeof(Image));
            root.transform.SetParent(parent, false);
            panel = root.GetComponent<RectTransform>();
            panel.anchorMin = new Vector2(0.5f, 0.5f);
            panel.anchorMax = new Vector2(0.5f, 0.5f);
            panel.pivot = new Vector2(0.5f, 0.5f);
            panel.anchoredPosition = Vector2.zero;
            panel.sizeDelta = new Vector2(520f, 520f);

            Image background = root.GetComponent<Image>();
            background.color = new Color(0.02f, 0.02f, 0.04f, 0.96f);

            VerticalLayoutGroup layout = root.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(24, 24, 24, 24);
            layout.spacing = 12f;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;

            titleText = CreateText("Title", root.transform, 28, TextAlignmentOptions.Center);
            titleText.fontStyle = FontStyles.Bold;

            GameObject contentObject = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup));
            contentObject.transform.SetParent(root.transform, false);
            content = contentObject.transform;
            VerticalLayoutGroup contentLayout = contentObject.GetComponent<VerticalLayoutGroup>();
            contentLayout.spacing = 8f;
            contentLayout.childControlHeight = true;
            contentLayout.childControlWidth = true;
            contentLayout.childForceExpandHeight = false;

        }

        private void AddCloseButton()
        {
            AddButton("Tutup", Hide, true);
        }

        private void AddButton(string label, Action onClick, bool enabled, bool keepClickableForLog = false)
        {
            GameObject buttonObject = new GameObject("ChoiceButton", typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(content ?? panel, false);
            buttonObject.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 74f);
            LayoutElement layoutElement = buttonObject.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = 74f;

            Image image = buttonObject.GetComponent<Image>();
            image.color = enabled ? new Color(0.12f, 0.12f, 0.18f, 1f) : new Color(0.08f, 0.08f, 0.1f, 0.85f);

            Button button = buttonObject.GetComponent<Button>();
            button.interactable = enabled || keepClickableForLog;
            button.onClick.AddListener(() => onClick?.Invoke());

            TMP_Text text = CreateText("Label", buttonObject.transform, 18, TextAlignmentOptions.Left);
            text.text = label;
            text.color = enabled ? Color.white : new Color(0.58f, 0.58f, 0.62f, 1f);
            text.margin = new Vector4(16f, 0f, 16f, 0f);
        }

        private void AddLabel(string label)
        {
            TMP_Text text = CreateText("Info", content, 18, TextAlignmentOptions.Center);
            text.text = label;
            text.color = new Color(0.78f, 0.78f, 0.84f, 1f);
        }

        private TMP_Text CreateText(string objectName, Transform parent, int fontSize, TextAlignmentOptions alignment)
        {
            GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(parent, false);
            RectTransform rectTransform = textObject.GetComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
            TMP_Text text = textObject.GetComponent<TMP_Text>();
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.enableWordWrapping = true;
            text.text = string.Empty;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private void ClearContent()
        {
            for (int i = content.childCount - 1; i >= 0; i--)
            {
                Destroy(content.GetChild(i).gameObject);
            }
        }
    }
}
