using UnityEngine;

public class MemoryColorManager : MonoBehaviour
{
    [Header("Memory Masks")]
    [SerializeField] private GameObject maskMejaBar;
    [SerializeField] private GameObject maskMejaMakan;
    [SerializeField] private GameObject maskAreaLain;

    [Header("Current Memory Level")]
    [SerializeField] private int memoryLevel = 0;

    private void Start()
    {
        ApplyMemoryLevel();
    }

    public void SetMemoryLevel(int level)
    {
        memoryLevel = level;
        ApplyMemoryLevel();
    }

    private void ApplyMemoryLevel()
    {
        // Level 0: semua mask mati, ruangan full hitam putih
        maskMejaBar.SetActive(false);
        maskMejaMakan.SetActive(false);
        maskAreaLain.SetActive(false);

        // Level 1: area meja bar berwarna
        if (memoryLevel >= 1)
        {
            maskMejaBar.SetActive(true);
        }

        // Level 2: area meja makan ikut berwarna
        if (memoryLevel >= 2)
        {
            maskMejaMakan.SetActive(true);
        }

        // Level 3: area lain ikut berwarna
        if (memoryLevel >= 3)
        {
            maskAreaLain.SetActive(true);
        }
    }
}