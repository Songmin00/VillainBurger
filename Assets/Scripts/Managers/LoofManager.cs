using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoofManager : MonoBehaviour
{
    [SerializeField] Timer _timer;
    [SerializeField] Customer _customer;
    [SerializeField] UIManager _UIManager;
    [SerializeField] CameraChanger _cameraChanger;

    private void Start()
    {
        StartNewDay();
    }



    public void StartNewDay()
    {
        StartCoroutine(Wait());
        _cameraChanger.MoveToStore();
        _UIManager.SetText(_UIManager.MoneyText, $"{Player.Instance.SaveData.Money} $");
        _UIManager.OffUI(_UIManager.NightUI);
        _UIManager.SetText(_UIManager.DayText, $"{Player.Instance.SaveData.Day}");
        _timer.gameObject.SetActive(true);
        _UIManager.SetText(_UIManager.DayText, $"{Player.Instance.SaveData.Day}");
        _timer.StartTimer();
        _customer.Appear();
        _customer.Order();
    }

    public void EndDay()
    {
        _cameraChanger.MoveToStore();
        _timer.enabled = false;
        _UIManager.InitAllNightUI();
        _UIManager.ViewUI(_UIManager.NightUI); 
        Player.Instance.SaveData.Day++;
    }

    IEnumerator Wait()
    {
        yield return null;
    }

    
}
