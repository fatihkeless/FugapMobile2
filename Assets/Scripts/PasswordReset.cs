using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;


public class PasswordReset : MonoBehaviour
{

    private string baseUrl = "https://wheelball.com.tr/api/myapp/password-reset/request-reset/";
    private string baseUrlReset = "https://wheelball.com.tr/api/myapp/password-reset/reset-password/";
    public InputField eposta;
    public Button epostaButton;

    public InputField code;
    public InputField newPassword;

    public Button sendNewPassword;

    public GameObject passwordSendObject;

	private void Start()
	{
        epostaButton.onClick.AddListener(HandleSubmit);
        sendNewPassword.onClick.AddListener(HandleSumbitPassword);
	}

	public void HandleSubmit()
    {

        // Perform basic validation
        if (string.IsNullOrEmpty(eposta.text) ) {

            Debug.Log("tüm alanları doldurun");
            return;
        }

        StartCoroutine(RequestPasswordReset());
    }

    private IEnumerator RequestPasswordReset()
    {
        WWWForm form = new WWWForm();
        form.AddField("email", eposta.text);

        using (UnityWebRequest www = UnityWebRequest.Post(baseUrl, form)) {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success) {
                string responseText = www.downloadHandler.text;
                // You can parse the responseText to get the "detail" field if needed
                Debug.Log(responseText);
            } else {
                Debug.LogError("An error occurred while requesting the password reset.");
            }
        }
    }


    public void HandleSumbitPassword()
	{

        StartCoroutine(RequestReset());

    }

    private IEnumerator RequestReset()
	{
        WWWForm form = new WWWForm();
        form.AddField("code", code.text);
        form.AddField("new_password", newPassword.text);

        using (UnityWebRequest www = UnityWebRequest.Post(baseUrlReset, form)) {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success) {
                string responseText = www.downloadHandler.text;
                // You can parse the responseText to get the "detail" field if needed
                Debug.Log(responseText);
                passwordSendObject.SetActive(false);
            } else {
                Debug.LogError("An error occurred while requesting the password reset.");
            }
        }
    }





}
