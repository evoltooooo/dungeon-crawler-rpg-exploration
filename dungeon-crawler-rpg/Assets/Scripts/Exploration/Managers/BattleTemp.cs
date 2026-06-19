using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LostMemories.Combat
{
    public class BattleTemp : MonoBehaviour
    {
        public static BattleTemp Instance;

        [Header("First Selected Button")]
        [SerializeField] private Button firstChoice;


        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }


        private void Start()
        {
            EnterBattle();

            StartCoroutine(SelectFirstChoice());
        }


        private void EnterBattle()
        {
            Debug.Log("ENTER BATTLE");


            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(
                    GameState.Battle);
            }


            if (InputManager.Instance != null)
            {
                InputManager.Instance.SetMode(
                    InputMode.UI);
            }
        }


        private IEnumerator SelectFirstChoice()
        {
            yield return null;
            yield return new WaitForEndOfFrame();


            if (EventSystem.current == null)
                yield break;


            if (firstChoice == null)
                yield break;


            EventSystem.current.SetSelectedGameObject(null);

            yield return null;

            EventSystem.current.SetSelectedGameObject(
                firstChoice.gameObject);


            Debug.Log(
                "Selected : " + firstChoice.name);
        }


        public void ReturnToExploration()
        {
            Debug.Log("EXIT BATTLE");


            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(
                    GameState.Exploration);
            }


            if (InputManager.Instance != null)
            {
                InputManager.Instance.SetMode(
                    InputMode.Gameplay);
            }


            SceneManager.LoadScene(
                "ExplorationScene");
        }
    }
}