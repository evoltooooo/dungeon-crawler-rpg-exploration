using System;
using UnityEngine;

namespace LostMemories.Combat
{
    public class PlayerRuntime : MonoBehaviour
    {
        public static PlayerRuntime Instance { get; private set; }


        private static int savedTp = -1;
        private static int savedHp = -1;


        // =====================
        // POSITION SAVE SYSTEM
        // =====================
        private static Vector3 savedPosition;
        private static bool hasSavedPosition = false;


        // =====================
        // CAMERA BOUND SAVE (NEW FIX)
        // =====================
        private static PolygonCollider2D savedBound;



        [Header("Player Data")]
        public PlayerDataSO playerData;



        [Header("Runtime Stats")]
        public int CurrentHp { get; private set; }
        public int CurrentTp { get; private set; }



        public int MaxHp => playerData.MaxHp;
        public int MaxTp => playerData.MaxTp;



        public Action OnStatsChanged;



        private void Awake()
        {
            if (Instance != null && Instance != this)
            {

                Destroy(gameObject);
                Debug.Log("Runtime Destroyed");
                return;
            }

            Instance = this;

            DontDestroyOnLoad(gameObject);

            LoadStats();
        }



        private void LoadStats()
        {
            if (playerData == null)
            {
                Debug.LogError("PlayerDataSO belum di assign");
                return;
            }


            if (savedTp == -1)
            {
                CurrentHp = playerData.MaxHp;
                CurrentTp = playerData.MaxTp;

                savedHp = CurrentHp;
                savedTp = CurrentTp;
            }
            else
            {
                CurrentHp = savedHp;
                CurrentTp = savedTp;
            }
        }



        // =====================
        // TP SYSTEM
        // =====================
        public void UseTp(int amount)
        {
            Debug.Log("BEFORE TP : " + CurrentTp);

            CurrentTp = Mathf.Max(0, CurrentTp - amount);

            savedTp = CurrentTp;

            Debug.Log("AFTER TP : " + CurrentTp);

            OnStatsChanged?.Invoke();
        }



        // =====================
        // POSITION SYSTEM
        // =====================
        public void SavePosition(Vector3 position)
        {
            savedPosition = position;
            hasSavedPosition = true;

            Debug.Log("SAVE PLAYER POSITION : " + savedPosition);
        }



        public bool HasPosition()
        {
            return hasSavedPosition;
        }

        public bool HasBound()
        {
            return savedBound != null;
        }



        public Vector3 GetSavedPosition()
        {
            return savedPosition;
        }



        // =====================
        // CAMERA BOUND SYSTEM (FIX)
        // =====================
        public void SaveBound(PolygonCollider2D bound)
        {
            savedBound = bound;

            Debug.Log("SAVE BOUND : " + bound.name);
        }



        public PolygonCollider2D GetSavedBound()
        {
            return savedBound;
        }



        // =====================
        // HP SYSTEM
        // =====================
        public void TakeDamage(int amount)
        {
            CurrentHp = Mathf.Max(0, CurrentHp - amount);
            savedHp = CurrentHp;

            OnStatsChanged?.Invoke();
        }



        public void HealHp(int amount)
        {
            CurrentHp = Mathf.Min(MaxHp, CurrentHp + amount);
            savedHp = CurrentHp;

            OnStatsChanged?.Invoke();
        }



        public void RestoreTp(int amount)
        {
            CurrentTp = Mathf.Min(MaxTp, CurrentTp + amount);
            savedTp = CurrentTp;

            OnStatsChanged?.Invoke();
        }

        public void LoadStatsFromSave(int hp, int tp)
        {
            CurrentHp = Mathf.Clamp(hp, 0, MaxHp);
            CurrentTp = Mathf.Clamp(tp, 0, MaxTp);

            savedHp = CurrentHp;
            savedTp = CurrentTp;

            OnStatsChanged?.Invoke();

            Debug.Log($"LOAD STATS FROM SAVE: HP {CurrentHp}/{MaxHp}, TP {CurrentTp}/{MaxTp}");
        }

        public void Rest()
        {
            CurrentHp = MaxHp;
            CurrentTp = MaxTp;

            savedHp = CurrentHp;
            savedTp = CurrentTp;

            OnStatsChanged?.Invoke();

            Debug.Log("REST COMPLETE: HP dan TP sudah penuh.");
        }
    }
}