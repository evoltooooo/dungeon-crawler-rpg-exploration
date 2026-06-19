using System;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance;

    [SerializeField] private int startingFragment = 1000;

    private int fragment;

    public int Fragment => fragment;

    public event Action OnFragmentChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        fragment = startingFragment;
    }

    public bool CanAfford(int amount)
    {
        return fragment >= amount;
    }

    public bool SpendFragment(int amount)
    {
        if (!CanAfford(amount))
        {
            return false;
        }

        fragment -= amount;

        OnFragmentChanged?.Invoke();

        return true;
    }

    public void Addfragment(int amount)
    {
        fragment += amount;

        OnFragmentChanged?.Invoke();
    }
}