using UnityEngine;

public class NumberPuzzleManager : MonoBehaviour
{
    public static NumberPuzzleManager Instance;


    [Header("Puzzle Pieces")]
    [SerializeField] private NumberPuzzle tile1;
    [SerializeField] private NumberPuzzle tile2;
    [SerializeField] private NumberPuzzle tile3;


    [Header("Correct Answer")]
    [SerializeField] private int answer1 = 5;
    [SerializeField] private int answer2 = 2;
    [SerializeField] private int answer3 = 8;


    [Header("All Puzzle")]
    [SerializeField] private NumberPuzzle[] puzzles;


    [Header("Gate")]
    [SerializeField] private GateController gate;


    public bool IsSolved { get; private set; }


    private void Awake()
    {
        Instance = this;
    }


    public void CheckPuzzle()
    {
        if (IsSolved)
            return;


        Debug.Log(
            $"Current: {tile1.CurrentNumber}-{tile2.CurrentNumber}-{tile3.CurrentNumber}"
        );


        Debug.Log(
            $"Answer : {answer1}-{answer2}-{answer3}"
        );


        bool isCorrect =
            tile1.CurrentNumber == answer1 &&
            tile2.CurrentNumber == answer2 &&
            tile3.CurrentNumber == answer3;


        Debug.Log("Correct = " + isCorrect);


        if (isCorrect)
        {
            IsSolved = true;


            Debug.Log("PUZZLE SOLVED!");


            // Matikan semua icon puzzle
            foreach (NumberPuzzle puzzle in puzzles)
            {
                if (puzzle != null)
                {
                    puzzle.HideIcon();
                }
            }


            // Buka gate
            if (gate != null)
            {
                Debug.Log("Gate ditemukan");

                gate.OpenGate();
            }
            else
            {
                Debug.LogError("Gate NULL!");
            }
        }
    }
}