using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LostMemories.Combat
{
    public class EnemyCardUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private Button button;
        [SerializeField] private Animator visualAnimator;  // Drag "Visual" ke sini di prefab
        [SerializeField] private EnemyView enemyView;

        private BattleManager battleManager;
        private int enemyIndex;

        public EnemyView View => enemyView;

        public void Setup(BattleManager manager, int index, RuntimeAnimatorController animController = null)
        {
            battleManager = manager;
            enemyIndex = index;
            EnsureEnemyView();

            // Assign animator controller sesuai enemy type
            if (visualAnimator != null && animController != null)
            {
                visualAnimator.runtimeAnimatorController = animController;
            }

            // Flip Visual agar enemy menghadap ke kiri (ke arah player)
            if (visualAnimator != null)
            {
                RectTransform rt = visualAnimator.GetComponent<RectTransform>();
                if (rt != null)
                    rt.localScale = new Vector3(-1f, 1f, 1f);
            }

            RefreshIdentity();
        }

        public void SetInteractable(bool interactable)
        {
            if (button != null)
            {
                button.interactable = interactable;
            }
        }

        public void OnClicked()
        {
            battleManager.SelectEnemy(enemyIndex);
        }

        // Trigger animasi dari BattleManager
        public void PlayAttack()
        {
            if (visualAnimator != null)
                visualAnimator.SetTrigger("TrgAttack");
        }

        public void PlayHit()
        {
            if (visualAnimator != null)
                visualAnimator.SetTrigger("TrgHit");
        }

        public void PlayDeath()
        {
            if (visualAnimator != null)
                visualAnimator.SetTrigger("HpEmpty");
        }

        private void EnsureEnemyView()
        {
            if (enemyView == null)
            {
                enemyView = GetComponent<EnemyView>();
            }

            if (enemyView == null)
            {
                enemyView = GetComponentInChildren<EnemyView>(true);
            }

            if (enemyView == null)
            {
                enemyView = gameObject.AddComponent<EnemyView>();
            }
        }

        private void RefreshIdentity()
        {
            if (battleManager == null || battleManager.CombatSystem == null)
            {
                return;
            }

            var enemies = battleManager.CombatSystem.Enemies;
            if (enemyIndex < 0 || enemyIndex >= enemies.Count)
            {
                return;
            }

            string enemyName = enemies[enemyIndex].Name;
            if (nameText != null)
            {
                nameText.text = enemyName;
            }

            if (enemyView != null)
            {
                enemyView.SetName(enemyName);
            }
        }
    }
}
