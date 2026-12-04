using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private AudioSource audioSource;


    [SerializeField] AudioClip levelMapOpen; // tamamlandý
    [SerializeField] AudioClip winSound; // tamamlandý
    [SerializeField] AudioClip failSound; //tamamlandý
    [SerializeField] AudioClip joystickSound; 
    [SerializeField] AudioClip fireSound; //tamamlandý
    [SerializeField] AudioClip ballCollectSound; // tamamlandý
    [SerializeField] AudioClip loginFalseSound;  // tamamlandý
    [SerializeField] AudioClip rewardSound; // tamamlandý
    [SerializeField] AudioClip starCollectSound; // eklendi
    [SerializeField] AudioClip walletTradeSound;


    float mainSound;
    float musicSound;

    

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioSource>();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            getBallCollectClip();
        }
    }
    private float getMusicFloat()
    {

        return PlayerPrefs.GetFloat("MusicFloat");


    }


    private float getSoundFloat()
    {
        return PlayerPrefs.GetFloat("SoundsFloat");
    }

    internal void getBallCollectClip()
    {
        audioSource.PlayOneShot(ballCollectSound, getMusicFloat());
    }
    internal void getlevelMapClip()
    {
        audioSource.PlayOneShot(levelMapOpen, getMusicFloat());
    }
    internal void getWinClip()
    {
        audioSource.PlayOneShot(winSound, getMusicFloat());
    }
    internal void getFailClip()
    {
        audioSource.PlayOneShot(failSound, getMusicFloat());
    }
    internal void getJoystickClip()
    {
        audioSource.PlayOneShot(ballCollectSound, getMusicFloat());
    }

    internal void getFireClip()
    {
        audioSource.PlayOneShot(fireSound, getMusicFloat());
    }

    internal void getLoginFalseClip()
    {
        audioSource.PlayOneShot(loginFalseSound, getMusicFloat());
    }

    internal void getRewardClip()
    {
        audioSource.PlayOneShot(rewardSound, getMusicFloat());
    }

    internal void getStarCollectClip()
    {
        audioSource.PlayOneShot(starCollectSound, getMusicFloat());
    }

    internal void getWalletTrade()
    {
        audioSource.PlayOneShot(walletTradeSound, getMusicFloat());
    }




}
