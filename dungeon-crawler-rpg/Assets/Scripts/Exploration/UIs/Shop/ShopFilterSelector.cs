using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShopFilterSelector : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI filterText;
    [SerializeField] private ShopUIController shopUI;

    private ShopFilter currentFilter = ShopFilter.All;

    private bool canSwitch = true;

    private void Start()
    {
        RefreshVisual();
    }

    private void OnEnable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnSubmit += HandleSubmit;
        }
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnSubmit -= HandleSubmit;
        }
    }

    private void Update()
    {
        if (EventSystem.current.currentSelectedGameObject != gameObject)
            return;

        HandleHorizontalInput();
    }

    private void HandleHorizontalInput()
    {
        Vector2 input = InputManager.Instance.Navigate;

        if (Mathf.Abs(input.y) > Mathf.Abs(input.x))
            return;

        if (Mathf.Abs(input.x) < 0.2f)
        {
            canSwitch = true;
            return;
        }

        if (!canSwitch)
            return;

        if (input.x > 0.5f)
        {
            NextFilter();
            canSwitch = false;
        }
        else if (input.x < -0.5f)
        {
            PreviousFilter();
            canSwitch = false;
        }
    }

    private void HandleSubmit()
    {
        if (EventSystem.current.currentSelectedGameObject != gameObject)
            return;

        GameObject firstSlot =
            shopUI.GetFirstSlotObject();

        if (firstSlot == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstSlot);
    }

    private void NextFilter()
    {
        currentFilter++;

        int max =
            System.Enum.GetValues(typeof(ShopFilter)).Length;

        if ((int)currentFilter >= max)
            currentFilter = 0;

        RefreshVisual();
    }

    private void PreviousFilter()
    {
        currentFilter--;

        int max = System.Enum.GetValues(typeof(ShopFilter)).Length;

        if ((int)currentFilter < 0)
            currentFilter =
                (ShopFilter)(max - 1);

        RefreshVisual();
    }

    private void RefreshVisual()
    {
        filterText.text = currentFilter.ToString();

        shopUI.SetFilter(currentFilter);
    }
}