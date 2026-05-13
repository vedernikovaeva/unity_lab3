using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;

[Serializable]
public class UserRecord {
    public string name;
    public int coins;
    public float time;
}

[Serializable]
public class GameData {
    public List<UserRecord> highscores = new List<UserRecord>();
}

public class GameManager : MonoBehaviour {
    public static GameManager Instance; 

    public int lives = 3;
    public int coins = 0;
    public int collisions = 0;
    public float timer = 60f; 
    public bool isGameOver = false;

    public event Action OnLose; 
    private string savePath;

    void Awake() {
        if (Instance == null) { Instance = this; savePath = Path.Combine(Application.persistentDataPath, "save.json"); LoadGame(); }
        else { Destroy(gameObject); }
    }

    void Update() {
        if (isGameOver) return;
        timer -= Time.deltaTime;
        if (timer <= 0) GameOver();
    }

    public void AddCoin() { coins++; Debug.Log("Монета! Всього: " + coins); }

    public void LoseLife() {
        lives--; collisions++;
        Debug.Log("Зіткнення! Життів: " + lives);
        if (lives <= 0) GameOver();
    }

    void GameOver() {
        isGameOver = true;
        Debug.Log("<color=red>ГРА ЗАКІНЧЕНА!</color>");
        OnLose?.Invoke(); 
        SaveGame();
    }

    public void SaveGame() {
        GameData data = new GameData();
        data.highscores.Add(new UserRecord { name = "Eva", coins = coins, time = Time.timeSinceLevelLoad });
        File.WriteAllText(savePath, JsonUtility.ToJson(data));
    }

    void LoadGame() {
        if (File.Exists(savePath)) Debug.Log("Дані JSON завантажено!");
    }
}