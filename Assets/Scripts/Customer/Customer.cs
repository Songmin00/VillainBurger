using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Customer : MonoBehaviour
{
    [Header("스토어 매니저")]
    [SerializeField] StoreManager _storeManager;

    [Header("UI 매니저")]
    [SerializeField] UIManager _uiManager;

    private List<BurgerRecipe> _orderList;
    public BurgerRecipe BurgerToOrder { get; set; }
    public float Margin = 2;
    public CameraChanger cam;
    
    private GameObject[] _customerList;
    private GameObject _currentCustomer;

    private void Awake()
    {
        _orderList = new List<BurgerRecipe>();        
        _customerList = new GameObject[3];
        int count = transform.childCount;
        _customerList = new GameObject[count];
        for (int i = 0; i < count; i++)
        {
            _customerList[0] = transform.GetChild(0).gameObject;
        }        
    }

    private void Start()
    {
        _orderList = _storeManager.OrderList;
    }

    public void Appear()
    {
        
        int random = Random.Range(0, 2);
        _currentCustomer = _customerList[random];
        _currentCustomer?.SetActive(true);
    }

    public void Order()
    {
        StartCoroutine(Wait());
        MakeOrder();
        string word = $"{BurgerToOrder.Name} 주세요.";
        _uiManager.SetText(_uiManager.OrderText, word);
        _uiManager.ViewUI(_uiManager.OrderUI);
    }    
    
    public void CheckRecipe()
    {
        
        cam.MoveToStore();
        StartCoroutine(Wait(1f));
        BurgerRecipe identifiedBurger;
        identifiedBurger = _storeManager.IdentifyBurger();
        if (identifiedBurger == null)
        {
            _uiManager.SetText(_uiManager.OrderText, $"이런 걸 먹으라고?!");
            _uiManager.ViewUIForSecond(_uiManager.OrderUI, 1.5f);
            //잡몹 생성 호출
        }
        else
        {
            if (identifiedBurger.name == BurgerToOrder.Name)
            {
                int price = SetBurgerPrice(identifiedBurger);
                //돈주는 매서드 호출
                Player.Instance.GetMoney(price);
                _uiManager.SetText(_uiManager.MoneyText, $"{Player.Instance.SaveData.Money} $");
                _uiManager.SetText(_uiManager.OrderText, $"고맙습니다!\n+ {price}$");
                _uiManager.ViewUIForSecond(_uiManager.OrderUI, 1.5f);
                //해당 빌런으로 변신 호출

            }
            else
            {
                _uiManager.SetText(_uiManager.OrderText, $"이게 아닌데...");
                _uiManager.ViewUIForSecond(_uiManager.OrderUI, 1.5f);
                //해당 빌런으로 변신 호출

            }
        }
        StartCoroutine(Wait(1.5f));
        TakeDown();
        StartCoroutine(Wait(1.5f));
        Appear();
    }

    





    //랜덤 주문 생성 지역함수
    private void MakeOrder()
    {        
        int random = Random.Range(0, _storeManager.OrderCount);     
        BurgerToOrder = _orderList[random];
    }

    private void TakeDown()
    {
        _currentCustomer.GetComponent<Animator>().SetTrigger("IsDone");
    }

    private int SetBurgerPrice(BurgerRecipe recipe)
    {
        int price = 0;
        for (int i = 0; i < recipe.Patty?.Count; i++)
        {
            price += recipe.Patty[i].Price;
        }
        for (int i = 0; i < recipe.Sauce?.Count; i++)
        {
            price += recipe.Sauce[i].Price;
        }
        for (int i = 0; i < recipe.Topping?.Count; i++)
        {
            price += recipe.Topping[i].Price;
        }
        for (int i = 0; i < recipe.Vegetable?.Count; i++)
        {
            price += recipe.Vegetable[i].Price;
        }
        price *= 2;

        return price;
    }

    IEnumerator Wait(float time)
    {
        yield return new WaitForSeconds(time);
    }
    IEnumerator Wait()
    {
        yield return null;
    }

}
