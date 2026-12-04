using UnityEngine;
using System;
using System.Security.Cryptography;
using System.Text;

[CreateAssetMenu(fileName = "ApiConfig", menuName = "Config/ApiConfig")]
public class ApiConfig : ScriptableObject
{
    [SerializeField] private string encryptedBaseUrl;
    private static readonly string KEY = "YourSecretKey"; // Güvenli bir yerde saklanmalı
    
    private string DecryptedBaseUrl
    {
        get
        {
            try
            {
                return Decrypt(encryptedBaseUrl, KEY);
            }
            catch
            {
                Debug.LogError("URL çözülemedi!");
                return string.Empty;
            }
        }
    }

    // User endpoints
    public string GetUserEndpoint => $"{DecryptedBaseUrl}/api/myapp/users/me";
    public string GetUsersBaseEndpoint => $"{DecryptedBaseUrl}/api/myapp/users";
    public string GetUserProfileEndpoint(string userId) => $"{DecryptedBaseUrl}/api/myapp/users/{userId}";
    
    // Token endpoint
    public string GetTokenEndpoint => $"{DecryptedBaseUrl}/api/myapp/token";
    
    // Blockchain endpoints
    public string GetBlockchainBaseEndpoint => $"{DecryptedBaseUrl}/api/myapp/userblockchain";
    
    // Ball endpoints
    public string GetBallsBaseEndpoint => $"{DecryptedBaseUrl}/api/myapp/myapp/userballs";
    public string GetUserBallsEndpoint(string username) => $"{DecryptedBaseUrl}/api/myapp/userballs/{username}";
    
    // Score endpoints
    public string GetScoresBaseEndpoint => $"{DecryptedBaseUrl}/api/myapp/userscores";
    public string GetUserScoresEndpoint(string username) => $"{DecryptedBaseUrl}/api/myapp/userscores/{username}";

    #if UNITY_EDITOR
    public void SetBaseUrl(string url)
    {
        // URL'nin sonundaki slash'i kaldır
        url = url.TrimEnd('/');
        encryptedBaseUrl = Encrypt(url, KEY);
        
        // Debug için URL'leri göster
        Debug.Log($"Base URL set to: {url}");
        Debug.Log($"Encrypted: {encryptedBaseUrl}");
        Debug.Log($"Decrypted test: {Decrypt(encryptedBaseUrl, KEY)}");
    }

    public string GetEncryptedUrl() => encryptedBaseUrl;
    public string GetDecryptedUrl() => DecryptedBaseUrl;
    #endif

    private static string Encrypt(string text, string key)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(key.PadRight(32));
            aes.IV = new byte[16];

            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

            using (var msEncrypt = new System.IO.MemoryStream())
            {
                using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                using (var swEncrypt = new System.IO.StreamWriter(csEncrypt))
                {
                    swEncrypt.Write(text);
                }

                return Convert.ToBase64String(msEncrypt.ToArray());
            }
        }
    }

    private static string Decrypt(string cipherText, string key)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(key.PadRight(32));
            aes.IV = new byte[16];

            ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            
            using (var msDecrypt = new System.IO.MemoryStream(Convert.FromBase64String(cipherText)))
            using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
            using (var srDecrypt = new System.IO.StreamReader(csDecrypt))
            {
                return srDecrypt.ReadToEnd();
            }
        }
    }
} 