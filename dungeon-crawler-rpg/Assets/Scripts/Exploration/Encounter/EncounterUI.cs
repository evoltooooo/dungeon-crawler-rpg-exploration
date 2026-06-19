using TMPro;
using UnityEngine;

namespace LostMemories.Combat
{
    public class EncounterUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text encounterText;

        private void Update()
        {
            if (EncounterManager.Instance == null)
                return;

            encounterText.text =
            $"Encounter {EncounterManager.Instance.CurrentEncounter:F0}%";
        }
    }
}