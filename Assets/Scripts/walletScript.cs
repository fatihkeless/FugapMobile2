using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
using UnityEngine.UI;
using Newtonsoft.Json.Linq;

public class WalletScript : MonoBehaviour
{
    [SerializeField] private ApiConfig apiConfig;

    private string baseUrl = "https://wheelball.com.tr/api/myapp/userblockchain/";

    private int score;
    private int multipler;
    private int ratio;

    public int silver;

    private Button walletButton;

    private GameManager gameManager;

    private BarAnim perantAnim;

    [SerializeField] private GameObject tradeCanvas;

    [Header("Siver Trade")]

    [SerializeField] private GameObject tradeSilver;

    public Button silverPlus;
    public Button silverNeg;
    public Button silverTrade;

    public Text upText;
    public Text downText;

    [Header("Gold Trade")]

    [SerializeField] private GameObject tradeGold;
    [Header("Siver End")]

    [SerializeField] private GameObject tradeEnd;

    public string token;
    public string userName;

    public GameObject errorPanel;

    public InputField newBlockChainAdress;


    private void Awake()
	{
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        walletButton = gameObject.transform.GetComponent<Button>();
        walletButton.onClick.AddListener(CheckUserBlockChain);

        silverPlus.onClick.AddListener(multiplerAdd);
        silverNeg.onClick.AddListener(multiplerDiv);
        silverTrade.onClick.AddListener(translateSilver);

        perantAnim = gameObject.transform.GetComponentInParent<BarAnim>();
        

        token = PlayerPrefs.GetString("token");
        userName = PlayerPrefs.GetString("username");

        upText.text = returnString(0);
        // create bu şekilde çalışıyor burada bir panel üretip ona göre işlemler yapılması gerekiyor
        // CreateUserBlockChain("asflşikaslsfşsasfilşsamxöczmakl");

    }

	private void Start()
	{
        score = gameManager.Score;
        ratio = 100;

       

    }


    public string returnString(int x)
	{
        return x.ToString();
	}



    private void multiplerAdd()
	{
        int x = multipler * ratio;
        int maxMultiplier = score / ratio;

        if (score > x && multipler < maxMultiplier) // multipler'in score / ratio'dan büyük olmamasını sağlayacak kontrol
        {
            multipler++;
            upText.text = returnString(multipler);
        }

    }

    private void multiplerDiv()
	{
        if(multipler > 0) {
            multipler--;
            upText.text = returnString(multipler);
        }
        
    }

    private void translateSilver()
	{
        if(multipler > 0) {
            // buraya translate score yapılacak
            SendMultipleRequests(multipler);

        }
	}






	public void UpdateUserBlockChain(string username, string contractAddress)
    {
        UserBlockchainScoreData newData = new UserBlockchainScoreData { contract_address = contractAddress };
        StartCoroutine(UpdateUserBlockChainCoroutine(username, newData));
    }

    private IEnumerator UpdateUserBlockChainCoroutine(string username, UserBlockchainScoreData newData)
    {
        string url = $"{baseUrl}{username}/";
        string token = PlayerPrefs.GetString("token");
        string jsonData = JsonUtility.ToJson(newData);

        using (UnityWebRequest request = new UnityWebRequest(url, "PUT")) {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", $"Token {token}");

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success) {
                Debug.LogError($"Error updating user blockchain data: {request.error}");
            } else {
                Debug.Log($"User blockchain data updated successfully: {request.downloadHandler.text}");
            }
        }
    }

    public void CreateUserBlockChain()
    {

        UserContractData newData = new UserContractData { contract_adress = newBlockChainAdress.text };
        StartCoroutine(CreateUserBlockChainCoroutine(newData));
    }

    private IEnumerator CreateUserBlockChainCoroutine(UserContractData newData)
    {
        string url = baseUrl;
        string token = PlayerPrefs.GetString("token");
        string jsonData = JsonUtility.ToJson(newData);

        Debug.Log($"JSON Data being sent: {jsonData}");

        using (UnityWebRequest request = new UnityWebRequest(url, "POST")) {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", $"Token {token}");

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success) {
                Debug.LogError($"Error creating user blockchain data: {request.error}");
                Debug.LogError($"Response Code: {request.responseCode}");
                Debug.LogError($"Response: {request.downloadHandler.text}");
            } else {
                Debug.Log($"User blockchain data created successfully: {request.downloadHandler.text}");
            }
        }
    }

    public void DeleteUserBlockChain(string username)
    {
        StartCoroutine(DeleteUserBlockChainCoroutine(username));
    }

    private IEnumerator DeleteUserBlockChainCoroutine(string username)
    {
        string url = $"{baseUrl}{username}/";
        string token = PlayerPrefs.GetString("token");

        using (UnityWebRequest request = UnityWebRequest.Delete(url)) {
            request.SetRequestHeader("Authorization", $"Token {token}");

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success) {
                Debug.LogError($"Error deleting user blockchain data: {request.error}");
            } else {
                Debug.Log($"User blockchain data deleted successfully: {request.downloadHandler.text}");
            }
        }
    }

    public void CheckUserBlockChain()
    {
        StartCoroutine(CheckUserBlockChainCoroutine());
    }

    private IEnumerator CheckUserBlockChainCoroutine()
    {
        string url = $"{baseUrl}check-blockchain/";
        string token = PlayerPrefs.GetString("token");

        using (UnityWebRequest request = UnityWebRequest.Get(url)) {
            request.SetRequestHeader("Authorization", $"Token {token}");

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success) {
                errorPanel.SetActive(true);
                // Burada oyun duruluyor ama buraya uyarı paneli gelip oradan eğer adres girmek istiyorsa buradaki panele yönlendirilmesi gerekiyor
                Debug.LogError($"Error checking user blockchain data: {request.error}");
            } else {
                var responseText = request.downloadHandler.text;
                Debug.Log($"User blockchain data check successful: {responseText}");

                // JSON verisini parse et
                var responseData = JsonUtility.FromJson<BlockchainCheckResponse>(responseText);

                if (responseData.exists) {
                    perantAnim.animBoolFunc();
                    GetUserBlockChain(userName, token);
                    yield return new WaitForSeconds(0.5f);
                    tradeCanvas.SetActive(true);
                    tradeSilver.SetActive(true);
                } else {
                    // exists false döndüğünde yapılacak işlemler
                    errorPanel.SetActive(true);
                    Debug.Log("User blockchain does not exist, prompting for address input.");
                    // Kullanıcıyı adres girmeye yönlendirme kodu burada olabilir
                }
            }
        }
    }


    public void SendMultipleRequests(int count)
    {
        StartCoroutine(CalculateUserBlockChainScoreCoroutine(count));
    }

    private IEnumerator SendRequestsCoroutine(int count)
    {
        for (int i = 0; i < count; i++) {
            yield return StartCoroutine(CalculateUserBlockChainScoreCoroutine(count));
        }
    }

    private IEnumerator CalculateUserBlockChainScoreCoroutine(int intMult)
    {
        string token = PlayerPrefs.GetString("token");
        string url = "https://wheelball.com.tr/api/myapp/userblockchain/calculate-score/";

        string jsonData = $"{{\"multiplier\":{intMult}}}";

        // Create a POST request
        UnityWebRequest request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Authorization", "Token " + token);
        request.SetRequestHeader("Content-Type", "application/json");

        // Send the request
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError) {
            Debug.LogError("Error sending request: " + request.error);
        } else {
            Debug.Log("Request successful! Response Code: " + request.responseCode);
            Debug.Log("Response: " + request.downloadHandler.text);

            string jsonResponse = request.downloadHandler.text;
            Debug.Log("Response data: " + jsonResponse);

            JObject obj = JObject.Parse(jsonResponse);

            int scoreNew = (int)obj["score"];
            int silverNew = (int)obj["silver_amount"];
            PlayerPrefs.SetInt("Score", scoreNew);
            multipler = 0;
            upText.text = returnString(0);
            downText.text = returnString(silverNew);

            Debug.Log(obj);


        }

    }

    public void GetUserBlockChain(string username, string token)
    {
        StartCoroutine(GetUserBlockChainCoroutine(username, token));
    }
    // Response data: blockcahin {"user":2,"contract_adress":"asd6767676767","silver_amount":82}
    private IEnumerator GetUserBlockChainCoroutine(string username, string token)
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
                    Debug.Log("Response data: blockcahin " + jsonResponse);

                    JObject obj = JObject.Parse(jsonResponse);

                    string address = (string)obj["contract_adress"];
                    silver = (int)obj["silver_amount"];

                    downText.text = returnString(silver);


                } else {
                    Debug.LogError("Failed to get user score. Status Code: " + request.responseCode);
                }
            }
        }
    }

}


// JSON verisini parse etmek için bir sınıf oluşturun
[System.Serializable]
public class BlockchainCheckResponse
{
    public bool exists;
}