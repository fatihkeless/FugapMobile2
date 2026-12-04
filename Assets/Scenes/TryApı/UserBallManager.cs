using System.Collections;
using UnityEngine;
using System;
using UnityEngine.Networking;
using System.Text;
using UnityEngine.SceneManagement;
using Newtonsoft.Json.Linq;
public class UserBallManager : MonoBehaviour
{
    private string baseUrl = "https://wheelball.com.tr/api/myapp/userballs/";
    private string sceneName;
	private int normalBallCountRed;
	private int normalBallCountGreen;
	private int normalBallCountYellow;
	private int slowBallCount;
	private int halfBallCount;
	private int indefineteBallSwapCount;

    private int AllBallSwapCount;

	private void Awake()
	{
        sceneName = SceneManager.GetActiveScene().name;

        normalBallCountRed = PlayerPrefs.GetInt("normalBallCountRed");
        normalBallCountGreen = PlayerPrefs.GetInt("normalBallCountGreen");
        normalBallCountYellow = PlayerPrefs.GetInt("normalBallCountYellow");
        slowBallCount = PlayerPrefs.GetInt("halfBallCount");
        halfBallCount = PlayerPrefs.GetInt("slowBallCount");
        AllBallSwapCount = PlayerPrefs.GetInt("allBallSwapCount");
        indefineteBallSwapCount = PlayerPrefs.GetInt("indefineteBallSwapCount");



    }



	void Start()
    {
        string token = PlayerPrefs.GetString("token");
        string username = PlayerPrefs.GetString("username");

        if(sceneName == "LevelMap") {
            saveBall();
        }
        

        


    }

    // buraya leveldan playerprefleri aldıktan sonra bizim ihtiyacımız olan getirmeyi çağırabilirim

    IEnumerator GetUserBalls(string username, string token)
    {
        string url = baseUrl + username + "/";
        UnityWebRequest request = UnityWebRequest.Get(url);
        request.SetRequestHeader("Authorization", "Token " + token);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError) {
            Debug.LogError(request.error);
        } else {
            if (request.responseCode == 200) // 200 OK response
            {
                string jsonResponse = request.downloadHandler.text;

                string json = request.downloadHandler.text;

                JObject obj = JObject.Parse(json);

                int _redBall = int.Parse(((string)obj["red_ball"]));
                int _greenBall = int.Parse((string)obj["green_ball"]);
                int _yellowBall = int.Parse((string)obj["yellow_ball"]);
                int _halfBall = int.Parse((string)obj["half_ball"]);
                int _slowBall = int.Parse((string)obj["slow_ball"]);
                int _allBall = int.Parse((string)obj["swap_ball"]);
                int _indefiniteBall = int.Parse((string)obj["indefinite_ball"]);
                int user = (int)obj["user"];
                int id = (int)obj["id"];


                PlayerPrefs.SetInt("user", user);
                PlayerPrefs.SetInt("id", id);
                PlayerPrefs.SetInt("normalBallCountRed", _redBall);
                PlayerPrefs.SetInt("normalBallCountGreen", _greenBall);
                PlayerPrefs.SetInt("normalBallCountYellow", _yellowBall);
                PlayerPrefs.SetInt("halfBallCount", _halfBall);
                PlayerPrefs.SetInt("slowBallCount", _slowBall);
                PlayerPrefs.SetInt("allBallSwapCount", _allBall);
                PlayerPrefs.SetInt("indefineteBallSwapCount", _indefiniteBall);



                // Diğer top bilgilerini de burada alabilirsiniz: userBallData.green_ball, userBallData.yellow_ball, vb.
            } else {
                Debug.LogError("Failed to get user balls. Status Code: " + request.responseCode);
            }
        }
    }


    public void saveBall()
    {


        PlayerPrefs.SetInt("normalBallCountRed", normalBallCountRed);
        PlayerPrefs.SetInt("normalBallCountGreen", normalBallCountGreen);
        PlayerPrefs.SetInt("normalBallCountYellow", normalBallCountYellow);
        PlayerPrefs.SetInt("halfBallCount", halfBallCount);
        PlayerPrefs.SetInt("slowBallCount", slowBallCount);
        PlayerPrefs.SetInt("allBallSwapCount", AllBallSwapCount);
        PlayerPrefs.SetInt("indefineteBallSwapCount", indefineteBallSwapCount);
        int _id = PlayerPrefs.GetInt("id");
        int _user = PlayerPrefs.GetInt("user");

        UserBallData newData = new UserBallData() {
            red_ball = normalBallCountRed,
            green_ball = normalBallCountGreen,
            yellow_ball = normalBallCountYellow,
            half_ball = halfBallCount,
            slow_ball = slowBallCount,
            swap_ball = AllBallSwapCount,
            indefinite_ball = indefineteBallSwapCount,
            id = _id,
            user = _user,
        };


        UpdateSaveLevelBall(newData);

    }

    public void UpdateSaveLevelBall(UserBallData newData)
    {
        string username = PlayerPrefs.GetString("username");
        StartCoroutine(UpdateUserBallsLevelCoroutine(username, newData));
    }

    private IEnumerator UpdateUserBallsLevelCoroutine(string username, UserBallData newData)
    {
        string url = baseUrl + username + "/";
        string token = PlayerPrefs.GetString("token");

        // JSON formatına dönüştür
        string jsonStringTrial = JsonUtility.ToJson(newData);

        // PUT isteği oluştur
        UnityWebRequest request = new UnityWebRequest(url, "PUT");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonStringTrial); // JSON verisini byte dizisine dönüştür
        
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Token " + token);

        // İsteği gönder ve cevabı bekle
        yield return request.SendWebRequest();

        // Cevabı işle
        if (request.result != UnityWebRequest.Result.Success) {
            Debug.LogError("Error updating user balls: " + request.error);
        } else {

            // Güncellenmiş veriyi logla
            string jsonResponse = request.downloadHandler.text;
            StartCoroutine(GetUserBalls(username, token));
        }

        request.Dispose();
    }




    public void UpdateSaveBall( UserBallData newData)
    {
        string username = PlayerPrefs.GetString("username");
        StartCoroutine(UpdateUserBallsCoroutine(username, newData));
    }

    private IEnumerator UpdateUserBallsCoroutine(string username, UserBallData newData)
    {
        string url = baseUrl + username + "/";
        string token = PlayerPrefs.GetString("token");

        // JSON formatına dönüştür
        string jsonStringTrial = JsonUtility.ToJson(newData);
        Debug.Log(jsonStringTrial);

        // PUT isteği oluştur
        UnityWebRequest request = new UnityWebRequest(url, "PUT");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonStringTrial); // JSON verisini byte dizisine dönüştür
        Debug.Log("iceride byte" + bodyRaw);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Token " + token);

        // İsteği gönder ve cevabı bekle
        yield return request.SendWebRequest();

        // Cevabı işle
        if (request.result != UnityWebRequest.Result.Success) {
            Debug.LogError("Error updating user balls: " + request.error);
        } else {
            Debug.Log("User balls updated successfully");

            // Güncellenmiş veriyi logla
            string jsonResponse = request.downloadHandler.text;
            Debug.Log("Updated User Balls: " + jsonResponse);
        }

        request.Dispose();
    }



}

[System.Serializable]
public class UserBallData
{
    public int id;
    public int red_ball;
    public int green_ball;
    public int yellow_ball;
    public int half_ball;
    public int slow_ball;
    public int swap_ball;
    public int indefinite_ball;
    public int user;
}
