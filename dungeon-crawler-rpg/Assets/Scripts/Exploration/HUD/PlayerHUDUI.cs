using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LostMemories.Combat
{
    public class PlayerHUDUI : MonoBehaviour
    {
        [Header("Bars")]
        [SerializeField] private Image hpFill;
        [SerializeField] private Image tpFill;

        [Header("Texts")]
        [SerializeField] private TMP_Text hpText;
        [SerializeField] private TMP_Text tpText;

        private PlayerRuntime player;

        private void Awake()
        {
            player = PlayerRuntime.Instance;
        }

        private void OnEnable()
        {
            if(player == null)
                player = PlayerRuntime.Instance;

            if(player != null)
                player.OnStatsChanged += Refresh;

            Refresh();
        }

        private void OnDisable()
        {
            if(player != null)
                player.OnStatsChanged -= Refresh;
        }

        public void Refresh()
        {
            if(player == null)
                return;

            hpFill.fillAmount =
                (float)player.CurrentHp / player.MaxHp;

            tpFill.fillAmount =
                (float)player.CurrentTp / player.MaxTp;

            hpText.text =
                $"{player.CurrentHp}/{player.MaxHp}";

            tpText.text =
                $"{player.CurrentTp}/{player.MaxTp}";
        }
    }
}