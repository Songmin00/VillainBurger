using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BurgerMenu", menuName = "Scriptable Objects/BurgerMenu")]
public class BurgerMenu : ScriptableObject
{
    public List<BurgerRecipe> AllBurgers = new List<BurgerRecipe>();
}
