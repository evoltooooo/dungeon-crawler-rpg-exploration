using UnityEngine;

namespace LostMemories.Combat
{
    public class EncounterManager : MonoBehaviour
    {
        public static EncounterManager Instance;


        [Header("Player")]
        [SerializeField]
        private Transform player;



        [Header("Encounter")]
        [Range(0f,100f)]
        [SerializeField]
        private float currentEncounter = 0f;



        [SerializeField]
        private int minGainPerStep = 1;


        [SerializeField]
        private int maxGainPerStep = 3;



        public float CurrentEncounter =>
            currentEncounter;



        private void Awake()
        {
            Instance = this;
        }




        public bool AddStep()
        {
            int gain =
                Random.Range(
                    minGainPerStep,
                    maxGainPerStep + 1
                );


            currentEncounter += gain;



            currentEncounter =
                Mathf.Clamp(
                    currentEncounter,
                    0,
                    100
                );



            if(currentEncounter >= 100)
            {
                SaveBeforeBattle();


                currentEncounter = 0;


                return true;
            }



            return false;
        }





        private void SaveBeforeBattle()
        {
            if(player == null)
                return;



            PlayerRuntime.Instance.SavePosition(
                player.position
            );



            Debug.Log(
                "SAVE BEFORE BATTLE"
            );
        }




        public void ResetEncounter()
        {
            currentEncounter = 0;
        }
    }
}