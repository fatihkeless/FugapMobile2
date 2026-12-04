using UnityEngine;
using UnityEngine.Networking;
using System;
using System.Collections;
using System.Text;

public class UserScoreManager : MonoBehaviour
{
    private string baseUrl = "https://wheelball.com.tr/api/myapp/userscores/";
    public bool daily;
    public int score;
    public int sceneIndex;
	private string jsonResponse;

	void Start()
    {
        
        GetAdvertisementDailyStatus();
        GetAdvertisementHourlyStatus();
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
        string url = baseUrl + username + "/";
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
            if (request.result != UnityWebRequest.Result.Success) {
                Debug.LogError("Error updating user score: " + request.error);
            } else {
                Debug.Log("User score updated successfully");

                // Güncellenmiş veriyi logla
                string jsonResponse = request.downloadHandler.text;
                UserScoreData updatedData = JsonUtility.FromJson<UserScoreData>(jsonResponse);
                Debug.Log("Updated Score: " + updatedData.score + ", Scene Index: " + updatedData.sceneIndex);
            }
        }
    }

    public void GetUserScore(string username, string token)
    {
        StartCoroutine(GetUserScoreCoroutine(username, token));
    }

    private IEnumerator GetUserScoreCoroutine(string username, string token)
    {
        string url = baseUrl + username + "/";
        using (UnityWebRequest request = UnityWebRequest.Get(url)) {
            request.SetRequestHeader("Authorization", "Token " + token);

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success) {
                Debug.LogError("Error fetching user score: " + request.error);
            } else {
                if (request.responseCode == 200) // 200 OK response
                {
                    string jsonResponse = request.downloadHandler.text;
                    UserScoreData userData = JsonUtility.FromJson<UserScoreData>(jsonResponse);
                    Debug.Log("Current Score: " + userData.score);
                    PlayerPrefs.SetInt("score", userData.score);
                    PlayerPrefs.SetInt("sceneIndex", userData.sceneIndex);
                } else {
                    Debug.LogError("Failed to get user score. Status Code: " + request.responseCode);
                }
            }
        }
    }


    
    // Günlük reklam kontrolü durumu almak için GET isteği
    public void GetAdvertisementDailyStatus()
    {
        StartCoroutine(GetAdvertisementDailyStatusCoroutine());
    }

    private IEnumerator GetAdvertisementDailyStatusCoroutine()
    {
        string url = "https://wheelball.com.tr/api/myapp/userscores/check-advertisement-daily/";
        string token = PlayerPrefs.GetString("token");

        // GET isteği oluştur
        using (UnityWebRequest request = UnityWebRequest.Get(url)) {
            request.SetRequestHeader("Authorization", "Token " + token);
            request.SetRequestHeader("Content-Type", "application/json");

            // İsteği gönder ve cevabı bekle
            yield return request.SendWebRequest();

            // Cevabı işle
            if (request.result != UnityWebRequest.Result.Success) {
                Debug.LogError("Error getting advertisement daily status: " + request.error);
            } else {
                string jsonResponse = request.downloadHandler.text;

                // JSON yanıtını ayrıştır
                AdvertisementStatusResponse response = JsonUtility.FromJson<AdvertisementStatusResponse>(jsonResponse);

                Debug.Log(response.under_24_hours);

                // under_24_hours değeri true ise işlemler yap
                if (response.under_24_hours) {
                    // Belirli işlemleri burada yapın
                    Debug.Log("Under 24 hours is true, performing specific actions...");
                } else {
                    // Belirli işlemleri burada yapmayın
                    Debug.Log("Under 24 hours is false, no actions will be performed.");
                }
            }
        }
    }

    // Saatlik reklam kontrolü durumu almak için GET isteği
    public void GetAdvertisementHourlyStatus()
    {
        StartCoroutine(GetAdvertisementHourlyStatusCoroutine());
    }

    private IEnumerator GetAdvertisementHourlyStatusCoroutine()
    {
        string url = "https://wheelball.com.tr/api/myapp/userscores/check-advertisement-hourly/";
        string token = PlayerPrefs.GetString("token");

        // GET isteği oluştur
        using (UnityWebRequest request = UnityWebRequest.Get(url)) {
            request.SetRequestHeader("Authorization", "Token " + token);
            request.SetRequestHeader("Content-Type", "application/json");

            // İsteği gönder ve cevabı bekle
            yield return request.SendWebRequest();

            // Cevabı işle
            if (request.result != UnityWebRequest.Result.Success) {
                Debug.LogError("Error getting advertisement hourly status: " + request.error);
            } else {
                string jsonResponse = request.downloadHandler.text;

                // JSON yanıtını ayrıştır
                AdvertisementStatusResponse response = JsonUtility.FromJson<AdvertisementStatusResponse>(jsonResponse);

                Debug.Log(response.under_1_hour);

                // under_1_hours değeri true ise işlemler yap
                if (response.under_1_hour) {
                    // Belirli işlemleri burada yapın
                    Debug.Log("Under 1 hour is true, performing specific actions...");
                } else {
                    // Belirli işlemleri burada yapmayın
                    Debug.Log("Under 1 hour is false, no actions will be performed.");
                }
            }
        }
    }



	
}

[System.Serializable]
public class UserScoreData
{
    public int score;
    public int sceneIndex;
}
