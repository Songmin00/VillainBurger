using System;
using UnityEngine;

[Serializable]
public class PlayerSaveData
{
    public int Money {  get; set; }
    //public int Essence = 100;
    public int Day {  get; set; }

    public Storage Storage { get; set; }

    public PlayerSaveData(int money, int day)
    {
        Money = money;
        Day = day;
        Storage = new Storage();
    }

    
}
