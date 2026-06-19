using System;

public static class DialogueEvents
{
    public static event Action RequestOpenShop;

    public static void OpenShop()
    {
        RequestOpenShop?.Invoke();
    }
}