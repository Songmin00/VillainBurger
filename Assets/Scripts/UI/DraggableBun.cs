using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableBun : DraggableImage
{
    [SerializeField] GameObject _topBunPrefab;

    public override void OnEndDrag(PointerEventData eventData)
    {
        // 부모, 위치 원복, 타겟이 맞다면 추가로 프리팹 생성
        _canvasGroup.alpha = 1f;//반투명 이미지 원복
        _canvasGroup.blocksRaycasts = true;//레이캐스트 블락 원복
        transform.SetParent(_originalParent);
        transform.localPosition = _originalTransform;

        if (IsDroppdeOnTarget(eventData, _target))
        {
            if (_target.transform.GetChild(0).childCount == 0)
            {
                _placeManager.OnDroppedBurgerPlace(IngredientPrefab);
            }
            else
            {
                
                StartCoroutine(Wait(1.5f));
                
                //_placeManager.Customer.CheckRecipe();
            }            
        }
        
        IEnumerator Wait(float i)
        {
            _placeManager.OnDroppedBurgerPlace(_topBunPrefab);
            yield return new WaitForSeconds(i);
            for (int j = 0; j < _placeManager.MyBurger.transform.childCount; j++)
            {
                Destroy(_placeManager.MyBurger.transform.GetChild(j).gameObject);
            }
            _placeManager.BurgerPoint = _placeManager.MyBurger.transform.position;
        }
    }    
}
