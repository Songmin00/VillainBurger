using System;
using UnityEngine;
using UnityEngine.UI;

public class NightUI : MonoBehaviour
{
    [SerializeField] UIManager _UIManager;
    [SerializeField] IngredientStat _stat;
    [SerializeField] Sprite _sprite;

    int _amount;
    int _plusCount;

    public void InitText()
    {
        _amount = Player.Instance.PlayerStorage[_stat.SubType];
        _plusCount = 0;
        transform.GetChild(0).GetComponent<Image>().sprite = _sprite;
        UpdateUI();        
    }

    private void UpdateUI()
    {
        _UIManager.SetText(_UIManager.MoneyText, $"{Player.Instance.SaveData.Money} $");
        _UIManager.SetText(transform.GetChild(4).GetComponent<Text>(), $"{_amount} °³");
        _UIManager.SetText(transform.GetChild(6).GetComponent<Text>(), $"{_plusCount} $");
    }

    public void OnPlusInt()
    {          
        _plusCount++;
        UpdateUI();        
    }

    public void OnMinusInt()
    {
        if (_plusCount <= 0)
        {
            return;
            //±×°Ç ¾ÈµÅ!
        }
        _plusCount--;
       UpdateUI();
    }

    public void OnPay()
    {
        Player.Instance.GetIngredient(_stat.SubType, _plusCount);
        Player.Instance.PayMoney(_plusCount * _stat.Price);
        _amount += _plusCount;
        _plusCount = 0;
        UpdateUI();        
    }
}


