using System.Collections;
using UnityEngine;


//미니게임 매니저의 상태 전환도 여기서 해야 함(각 미니게임에는 없게 할 것).
public class PlaceManager : MonoBehaviour
{
    [Header("매니저")]
    [SerializeField] MinigameManager _minigameManager;
    [SerializeField] IngredientPoolManager _poolManager;
    [SerializeField] Customer _customer;

    public Customer Customer => _customer;

    [Header("재료 배치 장소")]
    [SerializeField] Transform _pattyPlace;
    [SerializeField] Transform _burgerPlace;
    [SerializeField] Transform _vegetablePlace;

    [Header("MyBurger")]
    [SerializeField] MyBurger _myBurger;
    public MyBurger MyBurger => _myBurger;


    private Vector2 _burgerPoint;
    public Vector2 BurgerPoint
    {
        get { return _burgerPoint; } 
        set { _burgerPoint = value; }
    }
    private int _currentSort;



    private void Awake()
    {
        _burgerPoint = _burgerPlace.position;
        _currentSort = 0;
    }


    #region DraggableImage에서 호출
    //소스, 토핑, 손질채소, 빵 만들기 용 호출.
    public void OnDroppedBurgerPlace(GameObject prefab)
    {
        if (Player.Instance.PlayerStorage[prefab.GetComponent<Ingredient>().Stat.SubType] <=0)
        {
            Debug.Log("재료 없음!");
            return;
        }
        if (_myBurger.gameObject.transform.childCount == 0 && prefab.GetComponent<Ingredient>().Stat.Type != IngredientType.Bun)
        {
            Debug.Log("빵부터 놓아주세요");
            return;
        }
        IPoolable ing = MakeIngredient(prefab);
        GameObject newIng = (ing as MonoBehaviour).gameObject;
        newIng.transform.SetParent(_myBurger.transform);
        newIng.transform.position = _burgerPoint;
        newIng.GetComponent<Renderer>().sortingOrder = ++_currentSort;
        _burgerPoint = newIng.gameObject.transform.GetChild(0).transform.position;
        switch (prefab.GetComponent<Ingredient>().Stat.Type)
        {
            case IngredientType.Patty:
                Debug.Log("패티는 그릴로.");
                break;
            case IngredientType.Sauce:
                Player.Instance.UseIngredient(prefab.GetComponent<Ingredient>().Stat.SubType);
                _myBurger.AddIngredient(newIng.GetComponent<Ingredient>().Stat);
                break;
            case IngredientType.Topping:
                Player.Instance.UseIngredient(prefab.GetComponent<Ingredient>().Stat.SubType);
                _minigameManager.SetState(new ToppingMinigame(_minigameManager));
                break;
            case IngredientType.Vegetable:
                Player.Instance.UseIngredient(prefab.GetComponent<Ingredient>().Stat.SubType);
                _myBurger.AddIngredient(newIng.GetComponent<Ingredient>().Stat);
                break;
            case IngredientType.Bun:
                {
                                   
                    //버거 제출 매서드
                }
                break;
        }
    }

    //그릴에 패티 배치
    public void OnDroppedPattyPlace(GameObject patty)
    {
        if (Player.Instance.PlayerStorage[patty.GetComponent<Ingredient>().Stat.SubType] <= 0)
        {
            Debug.Log("재료 없음!");
            return;
        }
        if (_myBurger.gameObject.transform.childCount == 0)
        {
            Debug.Log("빵부터 놓아주세요");
            return;
        }
        Player.Instance.UseIngredient(patty.GetComponent<Ingredient>().Stat.SubType);
        IPoolable ing = MakeIngredient(patty);
        (ing as MonoBehaviour).transform.SetParent(_pattyPlace);
        (ing as MonoBehaviour).transform.position = _pattyPlace.position;
        _minigameManager.SetState(new PattyMinigame(_minigameManager));
    }

    //도마에 생채소 배치
    public void OnDroppedVegetablePlace(GameObject rawVegetable)
    {
        if (Player.Instance.PlayerStorage[rawVegetable.GetComponent<Ingredient>().Stat.SubType] <= 0)
        {
            Debug.Log("재료 없음!");
            return;
        }
        Player.Instance.UseIngredient(rawVegetable.GetComponent<Ingredient>().Stat.SubType);
        IPoolable ing = MakeIngredient(rawVegetable);
        (ing as MonoBehaviour).transform.position = _vegetablePlace.position;
        (ing as MonoBehaviour).transform.SetParent(_vegetablePlace);
        _minigameManager.SetState(new VegetableMinigame(_minigameManager));
    }
    #endregion

    #region 미니게임에서 호출
    //패티 미니게임 성공 시
    public void WinPattyGame()
    {
        _minigameManager.SetState(new IdleState(_minigameManager));
        Transform patty = _pattyPlace.GetChild(0);
        patty.SetParent(_myBurger.transform);
        StartCoroutine(SlidePatty(patty));
        patty.GetComponent<Renderer>().sortingOrder = ++_currentSort;
        _myBurger.AddIngredient(patty.GetComponent<Ingredient>().Stat);        
        
    }

    //채소 미니게임 성공시
    public void WinVegetableGame()
    {
        Transform vegetable = _vegetablePlace.GetChild(0);
        Player.Instance.GetIngredient(vegetable.GetComponent<Ingredient>().Stat.SubType, 3); //생채소 하나 당 손질채소 3개 생성
        RemoveIngredientWithTransform(vegetable);        
        _minigameManager.SetState(new IdleState(_minigameManager));
    }

    //토핑 미니게임 성공시
    public void WinToppingGame()
    {
        _myBurger.AddIngredient(_myBurger.transform.GetChild(_myBurger.transform.childCount - 1).GetComponent<Ingredient>().Stat);
        _minigameManager.SetState(new IdleState(_minigameManager));
    }

    //패티 미니게임 실패시
    public void FailPattyGame()
    {
        Transform patty = _pattyPlace.GetChild(0);
        RemoveIngredientWithTransform(patty);
        _minigameManager.SetState(new IdleState(_minigameManager));
    }

    //토핑 미니게임 실패시
    public void FailToppingGame()
    {
        Transform topping = _myBurger.transform.GetChild(_myBurger.transform.childCount - 1);
        RemoveIngredientWithTransform(topping);
        _burgerPoint = _myBurger.transform.GetChild(_myBurger.transform.childCount - 1).GetChild(0).position;
        _minigameManager.SetState(new IdleState(_minigameManager));
    }
    #endregion






    //지역함수
    private IPoolable MakeIngredient(GameObject prefab)
    {
        return _poolManager.Get(prefab);
    }

    private void RemoveIngredientWithTransform(Transform ing)
    {
        _poolManager.Return(ing.gameObject);
    }
   
    private IEnumerator SlidePatty(Transform patty)
    {
        Vector3 startPos = patty.position;
        Vector3 endPos = _burgerPoint;
        float current = 0;

        while (current < 1)
        {
            current += Time.deltaTime * 5f;
            patty.position = Vector3.Lerp(startPos, endPos, current);
            yield return null;
        }
        _burgerPoint = patty.GetChild(0).position;
    }
    
}
