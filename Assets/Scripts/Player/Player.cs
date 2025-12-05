using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : SingleTon<Player>
{
    public PlayerSaveData SaveData { get; private set; } = new PlayerSaveData(100, 1);
    
    public Dictionary<IngredientSubType, int> PlayerStorage { get; set; }

    private string _savePath;

    protected override void Awake()
    {
        base.Awake();
        PlayerStorage = new Dictionary<IngredientSubType, int>();

        _savePath = Path.Combine(Application.persistentDataPath, "PlayerSaveData.json");

        Load();
        AssembleStorage();
    }

    public void Save()
    {
        StartCoroutine(Wait());
        DisAssembleStorage();
        string json = JsonUtility.ToJson(SaveData, true);
        File.WriteAllText(_savePath, json);
        //세이브 되었음!
    }

    public void Load()
    {
        StartCoroutine(Wait());

        if (File.Exists(_savePath))
        {
            //기존 데이터 불러오기
            string json = File.ReadAllText(_savePath);
            SaveData = JsonUtility.FromJson<PlayerSaveData>(json);

        }
        else
        {
            //새로운 세이브 데이터 생성
            SaveData = new PlayerSaveData(100, 1);
        }
    }

    public void ChangeScene(int i)
    {
        SceneManager.LoadScene(i);
    }

    //기존 데이터는 있지만 새로 시작하려면 여기 호출
    public void ResetData()
    {
        SaveData = new PlayerSaveData(100, 1);
    }

    public void GetMoney(int money)
    {        
        SaveData.Money += money;        
    }

    public void PayMoney(int money)
    {
        if (SaveData.Money - money >= 0)
        {
            SaveData.Money -= money;
        }
        else
        {
            Debug.Log("돈 모자람!");
        }
    }

    public void GetIngredient(IngredientSubType ingType, int amount)
    {
        PlayerStorage[ingType] += amount;
    }

    public void UseIngredient(IngredientSubType ingType)
    {
        if (PlayerStorage[ingType] > 0)
        {
            PlayerStorage[ingType]--;
        }
        else
        {
            Debug.Log("재료 없음!");
        }
        
    }

    public void ExitGame()
    {
        Application.Quit();
    }


    private void AssembleStorage()
    {
        PlayerStorage.Clear();
        for (int i = 0; i < Enum.GetValues(typeof(IngredientSubType)).Length; i++)
        {
            PlayerStorage.Add(SaveData.Storage.KeyType[i], SaveData.Storage.ValueAmount[i]);
        }
    }

    private void DisAssembleStorage()
    {
        StartCoroutine(Wait());
        for (int i = 0; i < Enum.GetValues(typeof(IngredientSubType)).Length; i++)
        {
            SaveData.Storage.ValueAmount[i] = PlayerStorage[(IngredientSubType)i];
        }
    }

    IEnumerator Wait()
    {
        yield return null;
    }


}
