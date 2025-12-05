using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Storage
{
    public List<IngredientSubType> KeyType;
    public List<int> ValueAmount;
    
    public Storage()
    {
        KeyType = new List<IngredientSubType>();
        ValueAmount = new List<int>();
        for (int i = 0; i < Enum.GetValues(typeof(IngredientSubType)).Length; i++)
        {
            KeyType.Add((IngredientSubType)i);
            ValueAmount.Add(10);
        }
    }
}
