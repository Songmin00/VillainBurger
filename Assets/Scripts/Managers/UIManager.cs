using System.Collections;
using UnityEngine;
using UnityEngine.UI;


//정보를 받아서 표시해야 하는 UI는 여기서 관리
public class UIManager : MonoBehaviour
{
    public GameObject TooltipUI;
    public Text TooltipText;


    public GameObject OrderUI;
    public Text OrderText;


    public GameObject RecipeUI;
    public Text RecipeText;

    public Text DayText;
    public Text MoneyText;

    public GameObject NightUI;
    public GameObject NightContents;



    public void InitAllNightUI()
    {
        for (int i = 0; i < NightContents.transform.childCount; i++)
        {
            NightContents.transform.GetChild(i).GetComponent<NightUI>()?.InitText();
        }
    }

    public void SetText(Text text, string word)
    {
        text.text = word;
    }

    public void SetUIPos(GameObject UI, Vector2 pos)
    {
        UI.transform.position = pos;
    }

    public void ViewUI(GameObject UI)
    {
        UI.SetActive(true);
    }

    public void ViewUIForSecond(GameObject UI, float second)
    {
        UI.SetActive(true);
        Wait(second);
        UI.SetActive(false);
    }

    public void OffUI(GameObject UI)
    {
        UI.SetActive(false);
    }

    IEnumerator Wait(float second)
    {        
        yield return new WaitForSeconds(second);
    }
}
