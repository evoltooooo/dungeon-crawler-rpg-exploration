using UnityEngine;

public class PortalHintUI : MonoBehaviour
{
    public static PortalHintUI Instance;

    [SerializeField] private GameObject hintObject;

    private void Awake()
    {
        Instance = this;

        hintObject.SetActive(false);
    }

    public void Show()
    {
        hintObject.SetActive(true);
    }

    public void Hide()
    {
        hintObject.SetActive(false);
    }
}