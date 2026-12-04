using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json.Linq;

public class ScoreService : MonoBehaviour
{
    private GameManager _gameManager;
    public int red, green, yellow, half, slow, all, inde;
    public string N;

    public int gameScoreServer;

    public string token;
    public string userName;

    private string baseUrlBall = "https://wheelball.com.tr/api/myapp/userballs/";
    private string baseUrlScore = "https://wheelball.com.tr/api/myapp/userscores/";


    private void Awake()
    {

        _gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        token = PlayerPrefs.GetString("token");
        userName = PlayerPrefs.GetString("username");


    }
    private void Start()
    {
       

    }

    internal void addScore(int sceneIndex)
    {
        string _userName = PlayerPrefs.GetString("username");
       


        int newScore = _gameManager.Score;

        int newIndex = _gameManager.SceneIndex;

        UpdateUserScore(_userName, newScore, newIndex);
    }
   

    

    internal void addToken()
    {
        string _userName = PlayerPrefs.GetString("username");

        Debug.Log(_userName);

        _gameManager.Token += 1;

        userBlockChainPut(_userName, _gameManager.Token);

    }



    private void userBlockChainPut(string UserName, int amount)
    {
        UserName = Uri.EscapeDataString(UserName);

        string url = "http://146.190.115.225:8080/userBlockchainInfo/amountByUserName?userName=" + UserName + "&amount=" + amount.ToString();

        StartCoroutine(Put(url));
    }

    private IEnumerator Put(string url)
    {

        using (UnityWebRequest www = UnityWebRequest.Put(url, ""))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.Log(www.error);
            }
            else
            {
                Debug.Log("Upload complete!");
            }
        }

    }

    public void GetUserScore(string username, string token)
    {
        StartCoroutine(GetUserScoreCoroutine(username, token));
    }

    private IEnumerator GetUserScoreCoroutine(string username, string token)
    {
        string url = baseUrlScore + username + "/";
        using (UnityWebRequest request = UnityWebRequest.Get(url)) {
            request.SetRequestHeader("Authorization", "Token " + token);

            yield return request.SendWebRequest();
            // sorun çıktı
            if (request.result != UnityWebRequest.Result.Success) {
                Debug.LogError("Error fetching user score: " + request.error);
            } else {
                if (request.responseCode == 200) // 200 OK response
                {
                    string jsonResponse = request.downloadHandler.text;
                    UserScoreData userData = JsonUtility.FromJson<UserScoreData>(jsonResponse);
                    
                    PlayerPrefs.SetInt("Score", userData.score);
                    PlayerPrefs.SetInt("sceneIndex", userData.sceneIndex);

                } else {
                    Debug.LogError("Failed to get user score. Status Code: " + request.responseCode);
                }
            }
        }
    }






    public void UpdateUserScore(string username, int newScore, int newSceneIndex)
    {
        UserScoreData newData = new UserScoreData {
            score = newScore,
            sceneIndex = newSceneIndex
        };

        StartCoroutine(UpdateUserScoreCoroutine(username, newData));
    }

    private IEnumerator UpdateUserScoreCoroutine(string username, UserScoreData newData)
    {
        string url = baseUrlScore + username + "/";
        string token = PlayerPrefs.GetString("token");

        // JSON formatına dönüştür
        string jsonData = JsonUtility.ToJson(newData);

        // PUT isteği oluştur
        using (UnityWebRequest request = new UnityWebRequest(url, "PUT")) {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData); // JSON verisini byte dizisine dönüştür

            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", "Token " + token);

            // İsteği gönder ve cevabı bekle
            yield return request.SendWebRequest();

            // Cevabı işle
            // sorun çıktı
            if (request.result != UnityWebRequest.Result.Success) {
                Debug.LogError("Error updating user score: " + request.error);
            } else {

                // Güncellenmiş veriyi logla
                string jsonResponse = request.downloadHandler.text;
                UserScoreData updatedData = JsonUtility.FromJson<UserScoreData>(jsonResponse);
            }
        }
    }

    public void addFastUpdate()
	{
        string username = PlayerPrefs.GetString("username");
        int score = PlayerPrefs.GetInt("Score");
        int sceneIndex = PlayerPrefs.GetInt("sceneIndex");
        UpdateUserScore(username, score, sceneIndex);
    }


    private void OnApplicationQuit()
    {
        string username = PlayerPrefs.GetString("username");
        int score = PlayerPrefs.GetInt("Score");
        int sceneIndex = PlayerPrefs.GetInt("sceneIndex");
        UpdateUserScore(username, score, sceneIndex);

    }


}
