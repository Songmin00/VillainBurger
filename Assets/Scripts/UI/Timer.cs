using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField] Image _filling;
    [SerializeField] Image _timerBase;
    [SerializeField] LoofManager _loofManager;
    [SerializeField] float _dayTime = 180;

    

    private void Awake()
    {
        if (_loofManager != null)
        {
            _loofManager = FindFirstObjectByType<LoofManager>();
        }
    }
    private void OnEnable()
    {
        SetTimer();
    }

    //타이머 테스트용 코드
    //private void Start()
    //{
    //    StartTimer();
    //}

    public void StartTimer()
    {
        StopAllCoroutines();
        StartCoroutine(UpdateTimer());              
    }

    private void SetTimer()
    {
        _filling.fillAmount = 0;        
    }

    IEnumerator UpdateTimer()
    {        
        float time1 = 0f;
        float time2 = 0f;
        while (time1 < _dayTime * 0.5f)
        {
            time1 += Time.deltaTime;
            //0~1 사이로 현재 진행률 맞추기
            _filling.fillAmount = time1/_dayTime;
            _timerBase.color = Color.Lerp(Color.green, Color.yellow, time1 / (_dayTime * 0.5f));
            yield return null;
        }
        while (time1 < _dayTime)
        {
            time1 += Time.deltaTime;            
            time2 += Time.deltaTime;
            _filling.fillAmount = time1 / _dayTime;
            _timerBase.color = Color.Lerp(Color.yellow, Color.red, time2 / (_dayTime * 0.5f));
            yield return null;
        }
        //하루 끝 매서드 호출
        _loofManager.EndDay();
        Debug.Log("하루 끝!");

    }
}
