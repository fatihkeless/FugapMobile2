using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
using System;

public class UserBlockChain : MonoBehaviour
{
    private string baseUrl = "https://wheelball.com.tr/api/myapp/userblockchain/";

    void Start()
    {
        CheckUserBlockChain();
        SendMultipleRequests(3);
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

    public void CreateUserBlockChain(string contractAddress)
    {
        UserBlockchainScoreData newData = new UserBlockchainScoreData { contract_address = contractAddress };
        StartCoroutine(CreateUserBlockChainCoroutine(newData));
    }

    private IEnumerator CreateUserBlockChainCoroutine(UserBlockchainScoreData newData)
    {
        string url = baseUrl;
        string token = PlayerPrefs.GetString("token");
        string jsonData = JsonUtility.ToJson(newData);

        using (UnityWebRequest request = new UnityWebRequest(url, "POST")) {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", $"Token {token}");

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success) {
                Debug.LogError($"Error creating user blockchain data: {request.error}");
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
                Debug.LogError($"Error checking user blockchain data: {request.error}");
            } else {
                    Debug.Log($"User blockchain data check successful: {request.downloadHandler.text}");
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
        }

    }


}









[System.Serializable]
public class UserBlockchainScoreData
{
    public string contract_address;
    public int score;
    public int silver_amount;
}

[System.Serializable]
public class userMultipleData
{
    public int multiple;
}
