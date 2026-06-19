using System;

[Serializable]
public class SaveData
{
    // Scene terakhir tempat player save
    public string sceneName;

    // Posisi player berdasarkan grid cell
    public int playerCellX;
    public int playerCellY;

    // Arah hadap player
    public float facingX;
    public float facingY;

    // Status player
    public int currentHp;
    public int currentTp;

    // Info tampilan slot save
    public string saveTime;
}