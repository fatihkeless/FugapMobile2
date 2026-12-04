using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEngine.UI;
using TMPro;

using System;
using UnityEngine.SceneManagement;
using System.Security.Cryptography;

public class LogManager : MonoBehaviour
{

    [SerializeField] ApiUrlData apiData;

    [Header("Register Input")]
    [SerializeField] InputField EmailRegister;
    [SerializeField] InputField PasswordRegister;
    [SerializeField] InputField PurseId;
    [SerializeField] InputField UserName;
    [SerializeField] InputField NameSurname;
    [SerializeField] InputField PhoneNumber;
    [SerializeField] InputField Reference;

    [Header("Login Input")]
    [SerializeField] InputField EmailLogin;
    [SerializeField] TMP_InputField PasswordLogin;
    [SerializeField] Material passwordmat;
    public GameObject InputCaret;

    [Header("other")]
    string firstName;
    string lastName;

    [SerializeField] GameObject loginMenu;
    [SerializeField] GameObject registerMenu;

    [SerializeField] Button loginBut;
    [SerializeField] Button registerBut;

    [SerializeField] GameObject remindObj;

    [SerializeField] Button forgotPasswordButton;
    [SerializeField] Animator forgotPasswordAnimator;

    

    string passwordQuest;

    public GameObject alert;

    public Sprite redAlert;
    public Sprite greenAlert;

    public List<string> newNameList = new List<string>();

    public string loginBool;

    private string passwordKey;
    private SoundManager _soundManager;

    private void Awake()
    {
        loginBool = null;
        forgotPasswordButton.interactable = false;
        _soundManager = GameObject.FindGameObjectWithTag("SoundManager").GetComponent<SoundManager>();

        if (!PlayerPrefs.HasKey("CurrentUserUrl"))
        {
            PlayerPrefs.SetString("CurrentUserUrl", null);
        }

        if (PlayerPrefs.GetString("currentRemind")  == "true")
        {
            SceneManager.LoadScene("LevelMap");
        }
        else
        {
            remindObj.SetActive(false);
        }



    }
    private void Start()
    {
        

        StartCoroutine(userBallCreateGet("apitest1234@gmail.com"));

    }




    IEnumerator GetRequest(string uri)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();

            string[] pages = uri.Split('/');
            int page = pages.Length - 1;

            switch (webRequest.result)
            {
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.LogError(pages[page] + ": Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.ProtocolError:
                    Debug.LogError(pages[page] + ": HTTP Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.Success:
                    string json = webRequest.downloadHandler.text;
                    UserNew userData = JsonUtility.FromJson<UserNew>(json);

                    Debug.Log(webRequest.downloadHandler.text);

                    JObject obj = JObject.Parse(json);

                    string id = (String)obj["activationTime24"];
                    Debug.Log(id);

                    // E-postay� newNameList'e ekledik. �stedi�iniz ba�ka i�lemleri burada yapabilirsiniz.
                    // �rne�in, newNameList'teki e-postalar� ba�ka bir metoda g�ndermek veya kullanmak.

                    break;
            }
        }
    }

    IEnumerator GetUserLoginRequest(string uri)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            yield return webRequest.SendWebRequest();

            string[] pages = uri.Split('/');
            int page = pages.Length - 1;

            switch (webRequest.result)
            {
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.LogError(pages[page] + ": Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.ProtocolError:
                    Debug.LogError(pages[page] + ": HTTP Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.Success:
                    string json = webRequest.downloadHandler.text;
                    UserNew userData = JsonUtility.FromJson<UserNew>(json);

                    if (userData != null)
                    {
                        passwordKey = userData.password;
                        string passwordLogin = PasswordLogin.text;

                        StartCoroutine(NewLoginUrlQuest(userData.userName, passwordLogin));
                        StartCoroutine(GetUserScoreCreate(userData.email));
                        StartCoroutine(GetUserBlockChainCreate(userData.email));
                        StartCoroutine(GetUserBoostCreate(userData.email));

                        if (loginBool == "true")
                        {
                            HandleSuccessfulLogin(userData);
                        }
                        else if (loginBool == "false")
                        {
                            HandleFailedLogin();
                        }
                    }
                    else
                    {
                        Debug.LogError("JSON verileri i�lenemedi.");
                    }

                    break;
            }
        }
    }


    IEnumerator NewLoginUrlQuest(string userName, string password)
    {
        userName = Uri.EscapeDataString(userName);

        string url = "http://146.190.115.225:8080/user/loginService?userName=" + userName + "&password=" + password;

        UnityWebRequest www = UnityWebRequest.Get(url);

        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("HTTP Error: " + www.error);
        }
        else
        {
            Debug.Log(www.downloadHandler.text);

            if (www.downloadHandler.text == "true")
            {
                loginBool = www.downloadHandler.text;
                string newUrl = apiData.GetUserWithEmail + EmailLogin.text;
                StartCoroutine(GetUserLoginRequest(newUrl));
            }
            else if (www.downloadHandler.text == "false")
            {
                loginBool = www.downloadHandler.text;
                HandleFailedLogin();
            }
        }
    }

    void HandleSuccessfulLogin(UserNew userData)
    {
        alert.GetComponent<Image>().sprite = greenAlert;
        Debug.Log("Giri� ba�ar�l�");
        PlayerPrefs.SetString("currentRemind", PlayerPrefs.GetString("remind"));
        StartCoroutine(DelayedSceneLoad("LevelMap"));

        if (!PlayerPrefs.HasKey("CurrentUserUrl"))
        {
            PlayerPrefs.SetString("CurrentUserUrl", userData.email);
        }
        if (!PlayerPrefs.HasKey("CurrentUserName"))
        {
            PlayerPrefs.SetString("CurrentUserName", userData.userName);
            Debug.Log(userData.userName);
        }

        Debug.Log(PlayerPrefs.GetString("CurrentUserUrl"));
    }

    void HandleFailedLogin()
    {
        alert.GetComponent<Image>().sprite = redAlert;
        Debug.Log("�ifre veya emailiniz kontrol ediniz");
        forgotPasswordButton.interactable = true;
        forgotPasswordAnimator.SetBool("IsFalse", true);
        _soundManager.getLoginFalseClip();
    }

    void login()
    {
        if (!string.IsNullOrEmpty(EmailLogin.text) && !string.IsNullOrEmpty(PasswordLogin.text))
        {
            string newUrl = apiData.GetUserWithEmail + EmailLogin.text;
            StartCoroutine(GetUserLoginRequest(newUrl));
        }
        else
        {
            Debug.Log("E-posta ve/veya �ifre alan� bo� de�er giriniz.");
            _soundManager.getLoginFalseClip();
        }
    }

    IEnumerator Post(string url, string bodyJsonString)
    {
        var request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(bodyJsonString);
        request.uploadHandler = (UploadHandler)new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = (DownloadHandler)new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        yield return request.SendWebRequest();
        Debug.Log("Status Code: " + request.responseCode);

    }

    IEnumerator Put(string url)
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



   

    void SplitNameSurname(string fullName)
    {
        // �lk bo�lu�un index'ini bulun
        int spaceIndex = fullName.IndexOf(' ');

        // �lk bo�lu�un sa� taraf�n� soyad�na atay�n, sol taraf�n� ad�na atay�n
        if (spaceIndex != -1)
        {
            firstName = fullName.Substring(0, spaceIndex);
            lastName = fullName.Substring(spaceIndex + 1);
        }
        else
        {
            // Bo�luk bulunamazsa, ismi ad olarak ayarlay�n ve soyad� bo� b�rak�n
            firstName = fullName;
            lastName = "";
        }

        // Sonu�lar� konsola yazd�r�n (iste�e ba�l�)
        Debug.Log("Ad: " + firstName);
        Debug.Log("Soyad: " + lastName);
    }

   
    void remindFunc()
    {
        if (PlayerPrefs.GetString("remind") == "true")
        {
            PlayerPrefs.SetString("remind", "false");
            remindObj.SetActive(false);
        }
        else
        {
            PlayerPrefs.SetString("remind", "true");
            remindObj.SetActive(true);
        }
    }
   
    void userCreate()
    {

        if (!string.IsNullOrEmpty(EmailRegister.text) &&
    !string.IsNullOrEmpty(PasswordRegister.text) &&
    !string.IsNullOrEmpty(PurseId.text) &&
    !string.IsNullOrEmpty(UserName.text) &&
    !string.IsNullOrEmpty(NameSurname.text) &&
    !string.IsNullOrEmpty(PhoneNumber.text))
        {
            UserNew _newUser = new UserNew();
            _newUser.accountInfo = "test account";
            _newUser.userName = UserName.text;
            SplitNameSurname(NameSurname.text);
            _newUser.firstName = firstName;
            _newUser.lastName = lastName;
            _newUser.email = EmailRegister.text;
            _newUser.deleted = false;
            _newUser.accountStatus = "Active";
            string sha256Password = PasswordRegister.text;
            _newUser.password = sha256Password;
            _newUser.mobilePhone = PhoneNumber.text;
            _newUser.deviceId = "60";
            _newUser.walletId = PurseId.text;
            _newUser.activeTokenCount = "0";
            _newUser.passiveTokenCount = "60";
            _newUser.location = System.Globalization.RegionInfo.CurrentRegion.TwoLetterISORegionName;
            _newUser.activeAmount = "60";
            _newUser.prefCode = Reference.text;
            System.DateTime currentTime = System.DateTime.Now;
            string currentTimeString = currentTime.ToString("yyyy-MM-dd-MM HH:mm:ss");
            _newUser.systemTime = currentTimeString;
            string jsonStringTrial = JsonUtility.ToJson(_newUser);
           
            StartCoroutine(Post(apiData.UserCreate, jsonStringTrial));



        }
        else
        {
            Debug.LogError("T�m alanlar doldurulmal�d�r. isaretli olanlar tabikide");
        }


       
    }


    // art� url nin �st�ne email ekleyerek userDatadan UserID kullanarak olu�turabilirim. 
    IEnumerator GetUserScoreCreate(string email)
    {
        string url = "http://146.190.115.225:8080/user/byEmail?email=" + email;

        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            switch (webRequest.result)
            {
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.LogError(pages[page] + ": Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.ProtocolError:
                    Debug.LogError(pages[page] + ": HTTP Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.Success:
                    string json = webRequest.downloadHandler.text;
                    UserNew userData = JsonUtility.FromJson<UserNew>(json);

                    JObject obj = JObject.Parse(json);

                    // "id" de�i�kenini al�n
                    int id = (int)obj["id"];
                    Debug.Log(userData.Id);
                    Debug.Log(userData.userName);

                    if (userData != null)
                    {
                       userScoreCreate(id,userData.userName);
                    }
                    else
                    {
                        Debug.LogError("JSON verileri i�lenemedi.");

                    }

                    break;
            }
        }
    }

    public void userScoreCreate(int id, string userName)
    {
        UserScoreNew scoreNew = new UserScoreNew();
        scoreNew.userName = userName;
        scoreNew.userId = id;
        System.DateTime currentTime = System.DateTime.Now;
        string currentTimeString = currentTime.ToString("yyyy-MM-dd-MM HH:mm:ss");
        scoreNew.currentTime = currentTimeString;
        

        

        string jsonNewScore = JsonUtility.ToJson(scoreNew);

        Debug.Log("jsonNewScore: " + jsonNewScore);
        StartCoroutine(Post(apiData.UserScoreCreate, jsonNewScore));

    }


    IEnumerator GetUserBlockChainCreate(string email)
    {
        string url = "http://146.190.115.225:8080/user/byEmail?email=" + email;

        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            switch (webRequest.result)
            {
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.LogError(pages[page] + ": Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.ProtocolError:
                    Debug.LogError(pages[page] + ": HTTP Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.Success:
                    string json = webRequest.downloadHandler.text;
                    UserNew userData = JsonUtility.FromJson<UserNew>(json);

                    Debug.Log(webRequest.downloadHandler.text);

                    JObject obj = JObject.Parse(json);

                    // "id" de�i�kenini al�n
                    int id = (int)obj["id"];

                    if (userData != null)
                    {
                     userBlockChainCreateFunc(id, userData.userName, userData.walletId, userData.tokenCount);
                    }
                    else
                    {
                        Debug.LogError("JSON verileri i�lenemedi.");

                    }

                    break;
            }
        }
    }

    void userBlockChainCreateFunc(int Id, string userName, string contractAddress,string amount)
    {
        userBlockchainInfoCreate newBlockChain = new userBlockchainInfoCreate();
        newBlockChain.userName = userName;
        newBlockChain.userID = Id;
        newBlockChain.contractAddress = contractAddress;
        newBlockChain.amount = amount;

        Debug.Log(userName);

        string jsonStringTrial = JsonUtility.ToJson(newBlockChain);
        StartCoroutine(Post(apiData.UserBlockchainInfoCreate, jsonStringTrial));

    }


    IEnumerator GetUserBoostCreate(string email)
    {
        string url = "http://146.190.115.225:8080/user/byEmail?email=" + email;

        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            switch (webRequest.result)
            {
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.LogError(pages[page] + ": Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.ProtocolError:
                    Debug.LogError(pages[page] + ": HTTP Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.Success:
                    string json = webRequest.downloadHandler.text;
                    Debug.Log(json);
                    UserNew userData = JsonUtility.FromJson<UserNew>(json);
                    JObject obj = JObject.Parse(json);

                    // "id" de�i�kenini al�n
                    int id = (int)obj["id"];

                    Debug.Log(id + "IDD");

                    Debug.Log(userData.Id);
                    Debug.Log(userData.userName);
                    Debug.Log(userData.walletId);
                    Debug.Log(userData.tokenCount);

                    if (userData != null)
                    {
                        userBoostCreateFunc(id, userData.userName,userData.tokenCount);
                    }
                    else
                    {
                        Debug.LogError("JSON verileri i�lenemedi.");

                    }

                    break;
            }
        }
    }

    void userBoostCreateFunc(int Id, string userName, string tokenCount)
    {
        userBoostInfoCreate newBoost = new userBoostInfoCreate();
        newBoost.userId = Id;
        newBoost.userName = userName;
        newBoost.tokenCount = tokenCount;
        




        string newBoostJson = JsonUtility.ToJson(newBoost);
        Debug.Log("BoostJson: " +newBoostJson);
        StartCoroutine(Post(apiData.UserBoostInfoCreate, newBoostJson));

    }

   

    IEnumerator userBallCreateGet(string email)
    {
        string url = "http://146.190.115.225:8080/user/byEmail?email=" + email;

        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            switch (webRequest.result)
            {
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.LogError(pages[page] + ": Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.ProtocolError:
                    Debug.LogError(pages[page] + ": HTTP Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.Success:
                    string json = webRequest.downloadHandler.text;
                    Debug.Log(json);
                    UserNew userData = JsonUtility.FromJson<UserNew>(json);
                    JObject obj = JObject.Parse(json);

                    // "id" de�i�kenini al�n
                    int id = (int)obj["id"];

                    Debug.Log(id + "IDD");

                    string userName = (string)obj["userName"];

                    Debug.Log(userData.Id);
                    Debug.Log(userData.userName);

                    if (userData != null)
                    {
                        userBallCreate(id, userName, 1000, 1000, 1000,  1000, 1000, 1000, 1000);
                    }
                    else
                    {
                        Debug.LogError("JSON verileri i�lenemedi.");

                    }

                    break;
            }
        }
    }

    void userBallCreate(int id,string userName,int redBallCount,int greenBallCount,int yellowBallCount,int allBallCount,int halfBallCount,int slowBallCount,int indefiniteCount)
    {
        userBallInfoCreate userBall = new userBallInfoCreate();
        userBall.userID = id.ToString();
        userBall.userName = userName;
        userBall.redBallCount = redBallCount.ToString();
        userBall.greenBallCount = greenBallCount.ToString();
        userBall.yellowBallCount = yellowBallCount.ToString();
        userBall.halfBallCount = halfBallCount.ToString();
        userBall.slowBallCount = slowBallCount.ToString();
        userBall.swapCount = allBallCount.ToString();
        userBall.indefiniteSwapCount = indefiniteCount.ToString();

        string newUserBall = JsonUtility.ToJson(userBall);
        Debug.Log("ballJson: " + newUserBall);

        StartCoroutine(Post("http://146.190.115.225:8080/userBallInfo/add", newUserBall));
    }

    private IEnumerator UserBoostBallGet()
    {
        //
        string userName = PlayerPrefs.GetString("CurrentUserName");

        userName = Uri.EscapeDataString(userName);

        string uri = "http://146.190.115.225:8080/userBallInfo/byUserName?userName=" + userName;


        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();

            string[] pages = uri.Split('/');
            int page = pages.Length - 1;

            switch (webRequest.result)
            {
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.LogError(pages[page] + ": Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.ProtocolError:
                    Debug.LogError(pages[page] + ": HTTP Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.Success:
                    Debug.Log(pages[page] + ":\nReceived: " + webRequest.downloadHandler.text);

                    string json = webRequest.downloadHandler.text;

                    JObject obj = JObject.Parse(json);

                    // "id" de�i�kenini al�n
                    int _Score = (int)obj["indefiniteSwapCount"];

                    Debug.Log("indefiniteSwapCount" + " " + _Score);





                    // E-postay� newNameList'e ekledik. �stedi�iniz ba�ka i�lemleri burada yapabilirsiniz.
                    // �rne�in, newNameList'teki e-postalar� ba�ka bir metoda g�ndermek veya kullanmak.

                    break;
            }
        }
    }



    public void userScorePut(string UserName, int Score)
    {
        UserName = Uri.EscapeDataString(UserName);

        string url = "http://146.190.115.225:8080/userScore/scoreByUserName?userName=" + UserName + "&score=" + Score.ToString();

        StartCoroutine(Put(url));

    }

   
    public void userBlockChainPut(string UserName, int amount)
    {
        UserName = Uri.EscapeDataString(UserName);

        string url  = "http://146.190.115.225:8080/userBlockchainInfo/amountByUserName?userName=" + UserName + "&amount=" + amount.ToString();

        StartCoroutine(Put(url));
    }


    void closeRegister()
    {
        loginMenu.SetActive(true);
        registerMenu.SetActive(false);

    }


    public static string ComputeSHA256Hash(string input)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes = sha256.ComputeHash(bytes);

            
            StringBuilder builder = new StringBuilder();
            foreach (byte hashByte in hashBytes)
            {
                builder.Append(hashByte.ToString("x2")); 
            }

            return builder.ToString();
        }
    }

    IEnumerator DelayedSceneLoad(string sceneName)
    {
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(sceneName);
    }


}


[System.Serializable]
public class UserNew
{
    public int Id;
    public string accountInfo;
    public string firstName;
    public string lastName;
    public string userName;
    public string email;
    public bool deleted;
    public string accountStatus;
    public string password;
    public string mobilePhone;
    public string deviceId;
    public string walletId;
    public string tokenCount;
    public string activeTokenCount;
    public string passiveTokenCount;
    public string location;
    public string activeAmount;
    public string prefCode;
    public string systemTime;
}


[System.Serializable]

public class UserScoreNew
{
    public int userId;
    public string userName;
    public string currentTime;
    public string score;
}

[System.Serializable]
public class userBoostInfoCreate
{
    public int userId;
    public string userName;
    public string time;
    public string boostStatus;
    public string activationTime;
    public string activationTime1;
    public string activationTime24;
    public string userScore;
    public string tokenCount;
}

[System.Serializable]
public class userBlockchainInfoCreate
{
    public string userName;
    public int userID;
    public string contractAddress;
    public string amount;
    public string silverAmount;
    public string goldAmount;

   
}

[System.Serializable]
public class userBallInfoCreate
{
    public string userID;
    public string userName;
    public string redBallCount;
    public string greenBallCount;
    public string yellowBallCount;
    public string halfBallCount;
    public string slowBallCount;
    public string swapCount;
    public string indefiniteSwapCount;
}