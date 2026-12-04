using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json.Linq;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;

public class LoginHandler : MonoBehaviour
{
    [Header("UI Elements")]
    public InputField emailInput;
    public InputField passwordInput;
    public Text messageText;
    public Text errorText;

    [Header("Alert Settings")]
    public GameObject alert;
    public Sprite redAlert;
    public Sprite greenAlert;

    [Header("Forgot Password")]
    [SerializeField] Button forgotPasswordButton;
    [SerializeField] Animator forgotPasswordAnimator;

    [Header("Miscellaneous")]
    [SerializeField] private SoundManager _soundManager;
    [SerializeField] GameObject remindObj;

    [SerializeField] private ApiConfig apiConfig;

    private string token;
    private string userName;

    private void Awake()
    {
        _soundManager = GameObject.FindGameObjectWithTag("SoundManager").GetComponent<SoundManager>();
    }

    private void Start()
    {
        if (PlayerPrefs.GetString("currentRemind") == "true")
        {
            SceneManager.LoadScene("LevelMap");
        }
        forgotPasswordButton.interactable = false;
    }

    public void remindFunc()
    {
        bool remindState = PlayerPrefs.GetString("remind") == "true";
        PlayerPrefs.SetString("remind", remindState ? "false" : "true");
        remindObj.SetActive(!remindState);
        Debug.Log(PlayerPrefs.GetString("remind"));
    }

    public void HandleSubmit()
    {
        if (emailInput == null || passwordInput == null)
        {
            Debug.LogError("Input fields are not assigned.");
            return;
        }

        if (string.IsNullOrEmpty(emailInput.text) || string.IsNullOrEmpty(passwordInput.text))
        {
            errorText.text = "Email and Password cannot be empty.";
            return;
        }

        errorText.text = "";
        messageText.text = "";
        StartCoroutine(LoginCoroutine(emailInput.text, passwordInput.text));
    }

    private IEnumerator LoginCoroutine(string email, string password)
    {
        string jsonData = $"{{\"email\":\"{email}\",\"password\":\"{password}\"}}";

        Debug.Log($"Request Data: {jsonData}");

        UnityWebRequest request = new UnityWebRequest("https://wheelball.com.tr/api/myapp/token/", "POST")
        {
            uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(jsonData)),
            downloadHandler = new DownloadHandlerBuffer()
        };
        
        request.SetRequestHeader("Content-Type", "application/json");

        // Request detaylarını kontrol et
        Debug.Log($"Request Headers: Content-Type = {request.GetRequestHeader("Content-Type")}");
        Debug.Log($"Upload Data: {System.Text.Encoding.UTF8.GetString(request.uploadHandler.data)}");

        yield return request.SendWebRequest();

        // Response'u kontrol et
        Debug.Log($"Response Code: {request.responseCode}");
        Debug.Log($"Response: {request.downloadHandler?.text}");
        
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Login Error: {request.error}");
            Debug.LogError($"Error Details: {request.downloadHandler?.text}");
            HandleFailedLogin(request.responseCode);
        }
        else
        {
            var tokenResponse = JsonUtility.FromJson<TokenResponse>(request.downloadHandler.text);
            token = tokenResponse.token;
            PlayerPrefs.SetString("token", token);
            Debug.Log("Login successful, getting user data...");
            StartCoroutine(GetUserDataCoroutine(token));
        }
    }

    private IEnumerator GetUserDataCoroutine(string token)
    {
        UnityWebRequest request = UnityWebRequest.Get("https://wheelball.com.tr/api/myapp/users/me/");
        request.SetRequestHeader("Authorization", "Token " + token);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("User Data Error: " + request.error);
            errorText.text = "Kullanıcı bilgilerini alırken bir hata oluştu.";
            HandleFailedLogin();
        }
        else
        {
            var userResponse = JsonUtility.FromJson<UserResponse>(request.downloadHandler.text);
            userName = userResponse.userName;
            PlayerPrefs.SetString("username", userResponse.userName);

            StartCoroutine(GetUserBalls(userName, token));
            StartCoroutine(GetUserScoreCoroutine(userName, token));
            HandleSuccessfulLogin();
        }
    }

    private IEnumerator GetUserBalls(string username, string token)
    {
        UnityWebRequest request = UnityWebRequest.Get($"https://wheelball.com.tr/api/myapp/userballs/{username}/");
        request.SetRequestHeader("Authorization", "Token " + token);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            JObject obj = JObject.Parse(request.downloadHandler.text);

            PlayerPrefs.SetInt("user", (int)obj["user"]);
            PlayerPrefs.SetInt("id", (int)obj["id"]);
            PlayerPrefs.SetInt("normalBallCountRed", (int)obj["red_ball"]);
            PlayerPrefs.SetInt("normalBallCountGreen", (int)obj["green_ball"]);
            PlayerPrefs.SetInt("normalBallCountYellow", (int)obj["yellow_ball"]);
            PlayerPrefs.SetInt("halfBallCount", (int)obj["half_ball"]);
            PlayerPrefs.SetInt("slowBallCount", (int)obj["slow_ball"]);
            PlayerPrefs.SetInt("allBallSwapCount", (int)obj["swap_ball"]);
            PlayerPrefs.SetInt("indefineteBallSwapCount", (int)obj["indefinite_ball"]);
        }
        else
        {
            Debug.LogError("Failed to get user balls. Status Code: " + request.responseCode);
        }
    }

    private IEnumerator GetUserScoreCoroutine(string username, string token)
    {
        UnityWebRequest request = UnityWebRequest.Get($"https://wheelball.com.tr/api/myapp/userscores/{username}/");
        request.SetRequestHeader("Authorization", "Token " + token);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            var userData = JsonUtility.FromJson<UserScoreData>(request.downloadHandler.text);
            PlayerPrefs.SetInt("Score", userData.score);
            PlayerPrefs.SetInt("sceneIndex", userData.sceneIndex);
        }
        else
        {
            Debug.LogError("Failed to get user score. Status Code: " + request.responseCode);
        }
    }

    void HandleFailedLogin(long responseCode = 0)
    {
        alert.GetComponent<Image>().sprite = redAlert;
        errorText.text = responseCode == 401 ? "Geçersiz kimlik bilgileri." : "Giriş sırasında bir hata oluştu.";
        forgotPasswordButton.interactable = true;
        forgotPasswordAnimator.SetBool("IsFalse", true);
        _soundManager.getLoginFalseClip();
    }

    void HandleSuccessfulLogin()
    {
        alert.GetComponent<Image>().sprite = greenAlert;
        PlayerPrefs.SetString("currentRemind", PlayerPrefs.GetString("remind"));
        StartCoroutine(DelayedSceneLoad("LevelMap"));
    }

    IEnumerator DelayedSceneLoad(string sceneName)
    {
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(sceneName);
    }

    [System.Serializable]
    private class TokenResponse
    {
        public string token;
    }

    [System.Serializable]
    private class UserResponse
    {
        public string userName;
    }

    [System.Serializable]
    private class UserScoreData
    {
        public int score;
        public int sceneIndex;
    }
}
