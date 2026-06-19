using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

namespace LostMemories.Combat
{
    public class BattleSceneUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField]
        private TMP_Text tpText;


        [Header("First Button")]
        [SerializeField]
        private Button firstButton;



        private void Start()
        {
            // Battle dianggap UI Pause
            if(GameManager.Instance != null)
            {
                GameManager.Instance.SetState(
                    GameState.PauseMenu);
            }


            if(InputManager.Instance != null)
            {
                InputManager.Instance.SetMode(
                    InputMode.UI);
            }


            StartCoroutine(
                SelectFirstButton());
        }



        private IEnumerator SelectFirstButton()
        {
            yield return null;


            if(EventSystem.current == null)
                yield break;


            if(firstButton == null)
            {
                Debug.LogWarning(
                    "First button belum diisi");

                yield break;
            }


            EventSystem.current
                .SetSelectedGameObject(
                    firstButton.gameObject);
        }



        private void Update()
        {
            if(PlayerRuntime.Instance == null)
                return;


            tpText.text =
                $"TP : {PlayerRuntime.Instance.CurrentTp}";
        }



        public void Fight()
        {
            Debug.Log("FIGHT CLICKED");

            Debug.Log("TP SEBELUM FIGHT : " + PlayerRuntime.Instance.CurrentTp);

            PlayerRuntime.Instance.UseTp(1);

            Debug.Log("TP SETELAH FIGHT : " + PlayerRuntime.Instance.CurrentTp);

            BackToLevel();
        }



        public void Retreat()
        {
            Debug.Log(
                "RETREAT CLICKED");


            PlayerRuntime.Instance
                .UseTp(4);


            BackToLevel();
        }



        private void BackToLevel()
        {
            if(GameManager.Instance != null)
            {
                GameManager.Instance.SetState(
                    GameState.Exploration);
            }


            if(InputManager.Instance != null)
            {
                InputManager.Instance.SetMode(
                    InputMode.Gameplay);
            }



            if(PlayerRuntime.Instance.CurrentTp <= 0)
            {
                SceneManager.LoadScene("SafeZone");
            }
            else
            {
                SceneManager.LoadScene("Level 1");
            }
        }
    }
}