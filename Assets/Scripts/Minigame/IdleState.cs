using UnityEngine;
using UnityEngine.InputSystem;

public class IdleState : IMinigameState
{
    MinigameManager _manager;
    

    public IdleState(MinigameManager manager)
    {
        _manager = manager;
    
        
    }

    public void Enter()
    {        
        _manager.PattySlider.SetActive(false);
        _manager.VegetableSlider.SetActive(false);
        _manager.CommandPannel.parent.gameObject.SetActive(false);
    }

    public void Exit()
    {
        
    }

    public void GetUpArrow(InputAction.CallbackContext ctx)
    {
        Camera camera = Camera.main;
        camera.transform.position = new Vector3(0, 0, -1);
        //_manager.CameraChanger.MoveToStore();
    }
    public void GetDownArrow(InputAction.CallbackContext ctx)
    {
        //_manager.CameraChanger.MoveToStore();
        Camera camera = Camera.main;
        camera.transform.position = new Vector3(0, -7, -1);
    }

    public void GetLeftArrow(InputAction.CallbackContext ctx)
    {
        
    }

    public void GetRightArrow(InputAction.CallbackContext ctx)
    {
        
    }
    
    

    //레시피 띄우기: 스페이스 바 키다운
    public void GetSpace(InputAction.CallbackContext ctx)
    {
        BurgerRecipe recipe = _manager.Customer.BurgerToOrder;
        string word = recipe.Name;
        for (int i = 0; i < recipe.Patty.Count; i++)
        {
            word += ("\n" + recipe.Patty[0].Name);
        }
        for (int i = 0; i < recipe.Vegetable.Count; i++)
        {
            word += ("\n" + recipe.Vegetable[0].Name);
        }
        for (int i = 0; i < recipe.Topping.Count; i++)
        {
            word += ("\n" + recipe.Topping[0].Name);
        }
        for (int i = 0; i < recipe.Sauce.Count; i++)
        {
            word += ("\n" + recipe.Sauce[0].Name);
        }
        _manager.UIManager.SetText(_manager.UIManager.RecipeText, word);

        if (ctx.performed)
        {            
            _manager.UIManager.ViewUI(_manager.UIManager.RecipeUI);
        }
        if (ctx.canceled)
        {
            _manager.UIManager.OffUI(_manager.UIManager.RecipeUI);
        }
    }

    public void Update()
    {
        
    }
}
