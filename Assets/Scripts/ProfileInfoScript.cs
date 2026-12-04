using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ProfileInfoScript : MonoBehaviour
{
    // CurrentUserUrl

    public Text accountInfo;
    public Text firstName;
    public Text lastName;
    public Text email;
    public Text mobilePhone;
    public Text tokenCount;
    public Text activeTokenCount;
    public Text passiveTokenCount;
    public Text location;

    public string addressInfo;

    public Text blockchainoldtext;
    public InputField blockchainupdatetext;

    private string baseUrl = "https://wheelball.com.tr/api/myapp/userblockchain/";

    public string tokenNew;

	private void Awake()
	{
        tokenNew = PlayerPrefs.GetString("token"); // Token'ınızı PlayerPrefs'ten alıyoruz
    }


	private void Update()
    {
        
    }



    public void getRequestProfile()
    {
        GetUserData();
        GetUserBlockChain();
    }


    public void GetUserData()
    {
        StartCoroutine(GetUserDataCoroutine());
    }

    private IEnumerator GetUserDataCoroutine()
    {
        string url = "https://wheelball.com.tr/api/myapp/users/me/";
        string token = PlayerPrefs.GetString("token"); // Token'ınızı PlayerPrefs'ten alıyoruz

        // GET isteği oluştur
        using (UnityWebRequest request = UnityWebRequest.Get(url)) {
            request.SetRequestHeader("Authorization", "Token " + token);
            request.SetRequestHeader("Content-Type", "application/json");

            // İsteği gönder ve cevabı bekle
            yield return request.SendWebRequest();

            // Cevabı işle
            if (request.result != UnityWebRequest.Result.Success) {
                Debug.LogError("Error fetching user data: " + request.error);
            } else {
                string jsonResponse = request.downloadHandler.text;
                Debug.Log("Response data: " + jsonResponse);

                JObject obj = JObject.Parse(jsonResponse);

                Debug.Log(obj);

                accountInfo.text = (string)obj["userName"];
                firstName.text = (string)obj["firstName"];
                lastName.text = (string)obj["lastName"];
                email.text = (string)obj["email"];
                mobilePhone.text = (string)obj["mobilePhone"];

                location.text = (string)obj["location"];
            }
        }
    }

    public void StartAdressUpdate()
    {
        if (blockchainupdatetext != null) {
            StartCoroutine(UpdateAdressCoroutine());
        }
    }

    private IEnumerator UpdateAdressCoroutine()
    {
        string username = PlayerPrefs.GetString("username"); // username'i al
        string contractAddress = blockchainupdatetext.text;
        string token = PlayerPrefs.GetString("token"); // Eğer gerekliyse token al

        // URL'ye username ekle
        string apiUrl = baseUrl + username + "/";
        Debug.Log("API URL: " + apiUrl);

        // JSON verisini oluştur
        UserContractData newData = new UserContractData {
            contract_adress = contractAddress
        };
        string jsonData = JsonUtility.ToJson(newData);
        Debug.Log("JSON Data: " + jsonData);

        // PUT isteğini oluştur
        using (UnityWebRequest request = new UnityWebRequest(apiUrl, "PUT")) {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData); // JSON verisini byte dizisine dönüştür

            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", "Token " + token);

            // İsteği gönder ve cevabı bekle
            yield return request.SendWebRequest();

            // Cevabı işle
            if (request.result != UnityWebRequest.Result.Success) {
                Debug.LogError("Error updating contract address: " + request.error);
            } else {
                // Güncellenmiş veriyi logla
                Debug.Log("Request successful! Response Code: " + request.responseCode);
                Debug.Log("Response: " + request.downloadHandler.text);
            }
        }
    }



    public void GetUserBlockChain()
    {
        string _userName = PlayerPrefs.GetString("username");
        string _token = PlayerPrefs.GetString("token");
        StartCoroutine(GetUserBlockChainCoroutine(_userName, _token));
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

                    addressInfo = address;

                    blockchainoldtext.text = addressInfo;

                    Debug.Log(addressInfo);


                } else {
                    Debug.LogError("Failed to get user score. Status Code: " + request.responseCode);
                }
            }
        }
    }


}

[System.Serializable]
public class UserContractData
{
    public string contract_adress;
}