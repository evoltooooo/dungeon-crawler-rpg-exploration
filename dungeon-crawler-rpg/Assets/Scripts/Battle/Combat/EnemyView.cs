using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LostMemories.Combat
{
    public class EnemyView : MonoBehaviour
    {
        [Header("Health")]
        [SerializeField] private Image healthFillImage;
        [SerializeField] private TMP_Text healthText;

        [Header("Identity")]
        [SerializeField] private TMP_Text nameText;

        private int lastCurrentHp = -1;
        private int lastMaxHp = -1;

        public void SetName(string enemyName)
        {
            if (nameText != null)
            {
                nameText.text = enemyName;
            }
        }

        public void SetHealth(int currentHp, int maxHp)
        {
            maxHp = Mathf.Max(0, maxHp);
            currentHp = Mathf.Clamp(currentHp, 0, maxHp);

            if (currentHp == lastCurrentHp && maxHp == lastMaxHp)
            {
                return;
            }

            lastCurrentHp = currentHp;
            lastMaxHp = maxHp;

            float ratio = maxHp > 0 ? (float)currentHp / maxHp : 0f;
            if (healthFillImage != null)
            {
                healthFillImage.fillAmount = ratio;
            }

            if (healthText != null)
            {
                healthText.text = $"HP: {currentHp} / {maxHp}";
            }

            OnHealthChanged(currentHp, maxHp, ratio);
        }

        protected virtual void OnHealthChanged(int currentHp, int maxHp, float ratio)
        {
        }

        private void Reset()
        {
            AutoBindReferences();
        }

        private void Awake()
        {
            AutoBindReferences();
        }

        private void AutoBindReferences()
        {
            if (healthFillImage == null)
            {
                Transform fill = transform.Find("HPBarBG/HPBarFill");
                if (fill != null)
                {
                    healthFillImage = fill.GetComponent<Image>();
                }
            }

            if (nameText == null)
            {
                Transform label = transform.Find("EnemyNameText");
                if (label != null)
                {
                    nameText = label.GetComponent<TMP_Text>();
                }
            }
        }
    }
}
