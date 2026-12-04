using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class RegisterHandler : MonoBehaviour
{
    [Header("UI Elements")]
    public InputField emailInput;
    public InputField passwordInput;
    public InputField userNameInput;
    public InputField contractAdressInput;
    public InputField firstLastNameInput;
    public InputField mobilePhoneInput;
    public InputField prefCodeInput;

    [Header("Feedback")]
    public Text errorText;

    [Header("Panels")]
    public GameObject loginPanel;
    public GameObject registerPanel;

    private string firstName; 
    private string lastName;
    private const string baseUrl = "https://wheelball.com.tr/api/myapp/users/";

    public void HandleSubmit()
    {
        errorText.text = "";

        if (IsInputInvalid())
        {
            errorText.text = "Lütfen gerekli alanları doldurun.";
            return;
        }

        StartCoroutine(RegisterUser());
    }

    private bool IsInputInvalid()
    {
        return string.IsNullOrEmpty(emailInput.text) ||
               string.IsNullOrEmpty(userNameInput.text) ||
               string.IsNullOrEmpty(passwordInput.text);
    }

    private IEnumerator RegisterUser()
    {
        SplitNameSurname(firstLastNameInput.text);

        UserRegistrationData registrationData = new UserRegistrationData
        {
            email = emailInput.text,
            userName = userNameInput.text,
            firstName = firstName,
            lastName = lastName,
            password = passwordInput.text,
            mobilePhone = mobilePhoneInput.text,
            location = System.Globalization.RegionInfo.CurrentRegion.TwoLetterISORegionName,
            prefCode = prefCodeInput.text,
            contract_adress = contractAdressInput.text
        };

        string jsonString = JsonUtility.ToJson(registrationData);
        Debug.Log("JSON Data: " + jsonString);

        using (UnityWebRequest request = new UnityWebRequest(baseUrl, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonString);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                HandleRequestError(request);
            }
            else if (request.responseCode == 400)
            {
                HandleBadRequest(request);
            }
            else
            {
                HandleSuccessfulRegistration();
            }
        }
    }

    private void HandleRequestError(UnityWebRequest request)
    {
        Debug.LogError($"Register Error: {request.error} (HTTP {request.responseCode})");
        errorText.text = "Kayıt sırasında bir hata oluştu.";
    }

    private void HandleBadRequest(UnityWebRequest request)
    {
        Debug.LogError("Register Error: Bad Request (400)");
        Debug.LogError("Error Response: " + request.downloadHandler.text);
        Debug.Log(request.downloadHandler);
        errorText.text = "Kayıt sırasında bir hata oluştu: " + request.downloadHandler.text;
    }

    private void HandleSuccessfulRegistration()
    {
        Debug.Log("Registration Successful!");
        registerPanel.SetActive(false);
        loginPanel.SetActive(true);
    }

    private void SplitNameSurname(string fullName)
    {
        int spaceIndex = fullName.IndexOf(' ');

        if (spaceIndex != -1)
        {
            firstName = fullName.Substring(0, spaceIndex);
            lastName = fullName.Substring(spaceIndex + 1);
        }
        else
        {
            firstName = fullName;
            lastName = "";
        }

        Debug.Log($"Ad: {firstName}");
        Debug.Log($"Soyad: {lastName}");
    }
}

[System.Serializable]
public class UserRegistrationData
{
    public string email;
    public string userName;
    public string firstName;
    public string lastName;
    public string password;
    public string mobilePhone;
    public string location;
    public string prefCode;
    public string contract_adress;
}
