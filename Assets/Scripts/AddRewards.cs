using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GoogleMobileAds;
using GoogleMobileAds.Api;
using System;
using UnityEngine.Networking;
using Newtonsoft.Json.Linq;

public class AddRewards : MonoBehaviour
{
    private RewardedAd rewardedAd;
    private GameManager _gameManager;


    public GameObject rewardCanvas4;

    public List<GameObject> rewardCanvas4List = new List<GameObject>();

    public GameObject rewardCanvas5;

    public List<GameObject> rewardCanvas5List = new List<GameObject>();



    public Sprite redBall;
    public Sprite greenBall;
    public Sprite yelloBall;
    public Sprite slowBall;
    public Sprite halfBall;
    public Sprite allBall;
    public Sprite indefiniteBall;
    private SoundManager _soundManager;

    public Button boost24Btn;
    public Button boost1Btn;
    public bool levelMapBool;

    private string baseUrl = "https://wheelball.com.tr/api/myapp/userballs/";
    string token;
    string username;

    public UserBallManager userballManager;

    private void Awake()
    {
        _soundManager = GameObject.FindGameObjectWithTag("SoundManager").GetComponent<SoundManager>();
        token = PlayerPrefs.GetString("token");
        username = PlayerPrefs.GetString("username");

        userballManager = gameObject.GetComponent<UserBallManager>();

    }


    // Start is called before the first frame update
    void Start()
    {
        
       _gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
       // Debug.Log(PlayerPrefs.GetInt("Token"));
        // Initialize the Google Mobile Ads SDK.
        MobileAds.Initialize((InitializationStatus initStatus) =>
        {
            // This callback is called once the MobileAds SDK is initialized.
        });

        LoadRewardedAd();
        if (levelMapBool)
        {
            boost1Btn.onClick.AddListener(GetAdvertisementHourlyStatus);
            boost24Btn.onClick.AddListener(GetAdvertisementDailyStatus);

        }

    }

    // These ad units are configured to always serve test ads.
#if UNITY_ANDROID
    private string _adUnitId = "ca-app-pub-2659588337928957/4600266230";

#elif UNITY_IPHONE
  private string _adUnitId = "ca-app-pub-2659588337928957/4555435133";
#else
  private string _adUnitId = "unused";
#endif


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            randomPrivateBallAdds();
            ShowRewardedAdNormalBall();
        }

       
    }
    public void LoadRewardedAd()
    { 
        // Clean up the old ad before loading a new one.
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }



        // create our request used to load the ad.
        var adRequest = new AdRequest();
        adRequest.Keywords.Add("unity-admob-sample");

        // send the request to load the ad.
        RewardedAd.Load(_adUnitId, adRequest,
            (RewardedAd ad, LoadAdError error) =>
            {
              // if error is not null, the load request failed.
              if (error != null || ad == null)
                {
                    Debug.LogError("Rewarded ad failed to load an ad " +
                                   "with error : " + error);
                    return;
                }

                Debug.Log("Rewarded ad loaded with response : "
                          + ad.GetResponseInfo());

                rewardedAd = ad;
            });  
    }

    public void ShowRewardedAdNormalBall()
    { 


        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {
                // TODO: Reward the user.

                StartCoroutine(rewardCanvasDelay(5));

                int normalBallRed = PlayerPrefs.GetInt("normalBallCountRed");
                normalBallRed += 20;
                rewardCanvas5List[0].transform.GetChild(0).gameObject.GetComponent<Image>().sprite = redBall;

                int normalBallGreen = PlayerPrefs.GetInt("normalBallCountGreen");
                normalBallGreen += 20;
                rewardCanvas5List[1].transform.GetChild(0).gameObject.GetComponent<Image>().sprite = greenBall;

                int normalBallYellow = PlayerPrefs.GetInt("normalBallCountYellow");
                normalBallYellow += 20;
                rewardCanvas5List[2].transform.GetChild(0).gameObject.GetComponent<Image>().sprite = yelloBall;

                int indefineteBall = PlayerPrefs.GetInt("indefineteBallSwapCount");
                indefineteBall += 3;
                rewardCanvas5List[3].transform.GetChild(0).gameObject.GetComponent<Image>().sprite = indefiniteBall;

                int slowBallCount = PlayerPrefs.GetInt("slowBallCount");
                slowBallCount += 1;
                rewardCanvas5List[4].transform.GetChild(0).gameObject.GetComponent<Image>().sprite = slowBall;



                PlayerPrefs.SetInt("normalBallCountRed", normalBallRed);
                rewardCanvas5List[0].transform.GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<Text>().text = "+" + "20";

                PlayerPrefs.SetInt("normalBallCountGreen", normalBallGreen);
                rewardCanvas5List[1].transform.GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<Text>().text = "+" + "20";

                PlayerPrefs.SetInt("normalBallCountYellow", normalBallYellow);
                rewardCanvas5List[2].transform.GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<Text>().text = "+" + "20";

                PlayerPrefs.SetInt("indefineteBallSwapCount", indefineteBall);
                rewardCanvas5List[3].transform.GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<Text>().text = "+" + "3";

                PlayerPrefs.SetInt("slowBallCount", slowBallCount);
                rewardCanvas5List[4].transform.GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<Text>().text = "+" + "2";




                _gameManager.textUpdate();
                _gameManager.buttonControl();


                saveBall();





            });
        }
        
    }

    public void ShowRewardedAdPrivateBall()
    { 


        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {
                // TODO: Reward the user.
                randomPrivateBallAdds();
                
            });
        } 
    }

    IEnumerator rewardCanvasDelay(int x)
    {
        if(x == 5)
        {
            rewardCanvas5.SetActive(true);
            _soundManager.getRewardClip();
            yield return new WaitForSeconds(2);
            rewardCanvas5.SetActive(false);
        }
        else if(x  == 4)
        {
            rewardCanvas4.SetActive(true);
            _soundManager.getRewardClip();
            yield return new WaitForSeconds(2);
            rewardCanvas4.SetActive(false);
        }
       
    }

    internal void randomPrivateBallAdds()
    {

        StartCoroutine(rewardCanvasDelay(4));

        
        rewardCanvas4List[0].transform.GetChild(0).gameObject.GetComponent<Image>().sprite = halfBall;

        _gameManager.HalfBallCount = 0;
        rewardCanvas4List[0].transform.GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<Text>().text = "+" + "2";
        PlayerPrefs.SetInt("halfBallCount", _gameManager.AllBallSwapCount);

        Debug.Log("HalfBallCount +2 ball");


        rewardCanvas4List[1].transform.GetChild(0).gameObject.GetComponent<Image>().sprite = slowBall;

        _gameManager.SlowBallCount = 0;
        rewardCanvas4List[1].transform.GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<Text>().text = "+" + "2";
        PlayerPrefs.SetInt("slowBallCount", _gameManager.AllBallSwapCount);

        Debug.Log("SlowBallCount +2 ball");


        rewardCanvas4List[2].transform.GetChild(0).gameObject.GetComponent<Image>().sprite = allBall;

        _gameManager.AllBallSwapCount = 0;
        rewardCanvas4List[2].transform.GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<Text>().text = "+" + "2";
        PlayerPrefs.SetInt("allBallSwapCount", _gameManager.AllBallSwapCount);

        Debug.Log("AllBallSwapCount +2 ball");

        rewardCanvas4List[3].transform.GetChild(0).gameObject.GetComponent<Image>().sprite = indefiniteBall;

        _gameManager.IndefineteBallSwapCount = 0;
        rewardCanvas4List[3].transform.GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<Text>().text = "+" + "3";
        PlayerPrefs.SetInt("indefineteBallSwapCount", _gameManager.IndefineteBallSwapCount);

        Debug.Log("AllBallSwapCount +2 ball");


        _gameManager.textUpdate();
        _gameManager.buttonControl();

        saveBall();


    }






    private void userBlockChainPut(string UserName, int amount)
    {
        UserName = Uri.EscapeDataString(UserName);

        string url = "http://146.190.115.225:8080/userBlockchainInfo/amountByUserName?userName=" + UserName + "&amount=" + amount.ToString();

        StartCoroutine(Put(url));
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

                Debug.Log(jsonResponse);
                Debug.Log(response.under_1_hour);

                // under_1_hours değeri true ise işlemler yap
                if (response.under_1_hour) {
                    // Belirli işlemleri burada yapın
                    Debug.Log("bir saat geçmiş");
                } else {
                    // Belirli işlemleri burada yapmayın
                    Debug.Log("bir saat geçmemiş");
                }
            }
        }
    }

    public void UpdateAndSaveBall(UserBallData ballData)
    {
        string _username = PlayerPrefs.GetString("username");
        

        StartCoroutine(UpdateUserBallsCoroutine(_username, ballData));
    }

    internal IEnumerator UpdateUserBallsCoroutine(string username, UserBallData newData)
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
                Debug.Log(jsonResponse);

                string json = request.downloadHandler.text;

                JObject obj = JObject.Parse(json);

                int _redBall = int.Parse(((string)obj["red_ball"]));
                int _greenBall = int.Parse((string)obj["green_ball"]);
                int _yellowBall = int.Parse((string)obj["yellow_ball"]);
                int _halfBall = int.Parse((string)obj["half_ball"]);
                int _slowBall = int.Parse((string)obj["slow_ball"]);
                int _allBall = int.Parse((string)obj["swap_ball"]);
                int _indefiniteBall = int.Parse((string)obj["indefinite_ball"]);


                PlayerPrefs.SetInt("normalBallCountRed", _redBall);
                PlayerPrefs.SetInt("normalBallCountGreen", _greenBall);
                PlayerPrefs.SetInt("normalBallCountYellow", _yellowBall);
                PlayerPrefs.SetInt("halfBallCount", _halfBall);
                PlayerPrefs.SetInt("slowBallCount", _slowBall);
                PlayerPrefs.SetInt("allBallSwapCount", _allBall);
                PlayerPrefs.SetInt("indefineteBallSwapCount", _indefiniteBall);

                Debug.Log("Buraya geliyor mu?");


                // Diğer top bilgilerini de burada alabilirsiniz: userBallData.green_ball, userBallData.yellow_ball, vb.
            } else {
                Debug.LogError("Failed to get user balls. Status Code: " + request.responseCode);
            }
        }
    }




    public void saveBall()
    {

        int normalBallCountRed =PlayerPrefs.GetInt("normalBallCountRed");
        int normalBallCountGreen = PlayerPrefs.GetInt("normalBallCountGreen");
        int normalBallCountYellow =  PlayerPrefs.GetInt("normalBallCountYellow");
        int halfBallCount = PlayerPrefs.GetInt("halfBallCount");
        int slowBallCount = PlayerPrefs.GetInt("slowBallCount");
        int AllBallSwapCount = PlayerPrefs.GetInt("allBallSwapCount");
        int indefineteBallSwapCount = PlayerPrefs.GetInt("indefineteBallSwapCount");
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


        userballManager.UpdateSaveBall(newData);

    }


	private void OnApplicationQuit()
	{
        

    }



}

[System.Serializable]
public class AdvertisementStatusResponse
{
    public bool under_24_hours;
    public bool under_1_hour;
}