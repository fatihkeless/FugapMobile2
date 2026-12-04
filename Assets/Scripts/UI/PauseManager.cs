using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{



    [SerializeField] protected TMP_InputField Email;
    [SerializeField] protected TMP_InputField Password;
    [SerializeField] protected TMP_InputField emailRegister;
    [SerializeField] protected TMP_InputField passwordRegister;
    protected bool show;
    protected bool levelUp;

    

    [SerializeField] protected GameObject playCanvas;
    [SerializeField] protected GameObject winCanvas;
    [SerializeField] protected GameObject failCanvas;
    [SerializeField] protected GameObject QuitCanvas;


    [SerializeField] protected Camera mainCam;
    [SerializeField] protected GameManager _gameManager;

    [SerializeField] protected Slider timeSlider;
    [SerializeField] protected float time;
    [SerializeField] protected float maxTime;
    internal float MaxTime { get => maxTime; }
    [SerializeField] protected Text timer;
    [SerializeField] protected Text ScoreGold;

    [SerializeField] protected AudioSource audioSource;
    private AudioSource audioSeasonSource;
    private AudioSource audioJoystickSource;
    private SoundManager _soundManager;

    internal AudioSource AudioSource { get => audioSource; }
    [SerializeField] protected Slider musicSlider;
    [SerializeField] protected Slider sounds;
    [SerializeField] protected float soundsFloat;

    [SerializeField] protected GameObject winLevelUpButton;
    [SerializeField] protected GameObject winHomeButton;
    [SerializeField] protected GameObject playExitButton;

    [SerializeField] protected GameObject loseHomeButton;
    [SerializeField] protected GameObject loseReplayButton;

    protected bool levelUpButtonBool;
    
    [SerializeField] protected Text timeText;

    private bool soundPlayed;

    private ScoreService _scoreService;

    private void Start()
    {
        _scoreService = GameObject.FindGameObjectWithTag("GameManager").GetComponent<ScoreService>();
        soundPlayed = false;
        levelUp = true;
        Application.targetFrameRate = Screen.currentResolution.refreshRate;
        levelUpButtonBool = false;
        show = false;
        mainCam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        audioSource = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioSource>();
        audioSeasonSource = GameObject.FindGameObjectWithTag("SeasonAudio").GetComponent<AudioSource>();
        audioJoystickSource = GameObject.FindGameObjectWithTag("JoystickAudio").GetComponent<AudioSource>();
        _soundManager = GameObject.FindGameObjectWithTag("SoundManager").GetComponent<SoundManager>();
        _gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        
        maxTime = time;
        sounds.value = PlayerPrefs.GetFloat("SoundsFloat");
        musicSlider.value = PlayerPrefs.GetFloat("MusicFloat");
        audioSource.volume = PlayerPrefs.GetFloat("SoundsFloat");
        audioSeasonSource.volume = PlayerPrefs.GetFloat("SoundsFloat") * 0.3f;
        audioJoystickSource.volume = PlayerPrefs.GetFloat("SoundsFloat") * 0.5f;

        Debug.Log(PlayerPrefs.GetInt("sceneIndex") + "Suanki Scene Index");

        if (PlayerPrefs.GetInt("Mute") == 1)
        {
            audioSource.mute = true;
        }
        else
        {
            audioSource.mute = false;
        }


        winLevelUpButton = winCanvas.gameObject.transform.GetChild(3).gameObject;
        winHomeButton = winCanvas.gameObject.transform.GetChild(4).gameObject;

        loseHomeButton = failCanvas.gameObject.transform.GetChild(1).gameObject;
        loseReplayButton = failCanvas.gameObject.transform.GetChild(2).gameObject;



        playExitButton = QuitCanvas.gameObject.transform.GetChild(2).gameObject;

        winLevelUpButton.GetComponent<Button>().onClick.AddListener(LevelUp);
        winHomeButton.GetComponent<Button>().onClick.AddListener(home);

        loseReplayButton.GetComponent<Button>().onClick.AddListener(restart);
        loseHomeButton.GetComponent<Button>().onClick.AddListener(levelHome);

        playExitButton.GetComponent<Button>().onClick.AddListener(levelHome);

        // �uanki zaman� al
        System.DateTime currentTime = System.DateTime.Now;

        // Zaman� string format�na �evir
        string currentTimeString = currentTime.ToString("yyyy-MM-dd HH:mm:ss");

        // Elde edilen zaman� yazd�r
      //  Debug.Log("�uanki Zaman: " + currentTimeString);



        if (PlayerPrefs.HasKey("LAST_LOGIN"))
        {
            DateTime lastlogin = DateTime.Parse(PlayerPrefs.GetString("LAST_LOGIN"));


            TimeSpan ts = DateTime.Now - lastlogin;


            if(timeText != null)
            {
                timeText.text = string.Format("{0} Days {1} Hours {2} Minutes {3} Second Ago", ts.Days, ts.Hours, ts.Minutes, ts.Seconds);
            }

            


            StartCoroutine(timeTextQuit());

        }
        else
        {
            if (timeText != null)
            {
                timeText.text = "WELCOME";
            }
            
        }
        ScoreGold.text = _gameManager.Score.ToString();

    }

    private void Update()
    {

        

        if (_gameManager.GameStage == GameStage.firstLook)
        {
            StartCoroutine(startPlay());
            playCanvas.SetActive(false);
            failCanvas.SetActive(false);

        }
        else if(_gameManager.GameStage == GameStage.PLay)
        {
            time -= Time.deltaTime;
            timeSlider.value -= Time.deltaTime / maxTime;
            UpdateLevelTimer(time);
            ScoreGold.text = _gameManager.Score.ToString();
            if (time<= 0)
            {
                _gameManager.GameStage = GameStage.Fail;
            }
        }

        else if(_gameManager.GameStage == GameStage.Fail)
        {
            failCanvas.SetActive(true);
            playCanvas.SetActive(false);
            if (!soundPlayed)
            {
                _soundManager.getFailClip();
                soundPlayed = true;
            }
        }
        else if(_gameManager.GameStage == GameStage.Win)
        {
            if (!soundPlayed)
            {
                _soundManager.getWinClip();
                soundPlayed = true;
            }


            winCanvas.SetActive(true);
            playCanvas.SetActive(false);
        }




        
        
    }

    

   

    

   


    protected void levelHome()
    {
        

        int x = 1;
        
        int _index = PlayerPrefs.GetInt("sceneIndex");
        PlayerPrefs.SetInt("Score", _gameManager.Score);
        PlayerPrefs.SetInt("Token", _gameManager.Token);

        PlayerPrefs.SetInt("normalBallCountRed", _gameManager.NormalBallCountRed);
        PlayerPrefs.SetInt("normalBallCountGreen", _gameManager.NormalBallCountGreen);
        PlayerPrefs.SetInt("normalBallCountYellow", _gameManager.NormalBallCountYellow);
        PlayerPrefs.SetInt("halfBallCount", _gameManager.HalfBallCount);
        PlayerPrefs.SetInt("slowBallCount", _gameManager.SlowBallCount);
        PlayerPrefs.SetInt("allBallSwapCount", _gameManager.AllBallSwapCount);
        PlayerPrefs.SetInt("indefineteBallSwapCount", _gameManager.IndefineteBallSwapCount);

        _gameManager.saveBall();
        _scoreService.addFastUpdate();
        SceneManager.LoadScene(x);
    }


    protected void home()
    {

        if (levelUp)
        {
            string levelMap = "LevelMap";
            int currentSceneIndex = PlayerPrefs.GetInt("CurrentSceneIndex");
            int sceneIndex = PlayerPrefs.GetInt("sceneIndex");

            if (currentSceneIndex <= sceneIndex)
            {
                currentSceneIndex++;
                sceneIndex++;
            }



            PlayerPrefs.SetInt("Score", _gameManager.Score);

            
         
            PlayerPrefs.SetInt("normalBallCountRed", _gameManager.NormalBallCountRed);
            PlayerPrefs.SetInt("normalBallCountGreen", _gameManager.NormalBallCountGreen);
            PlayerPrefs.SetInt("normalBallCountYellow", _gameManager.NormalBallCountYellow);
            PlayerPrefs.SetInt("halfBallCount", _gameManager.HalfBallCount);
            PlayerPrefs.SetInt("slowBallCount", _gameManager.SlowBallCount);
            PlayerPrefs.SetInt("allBallSwapCount", _gameManager.AllBallSwapCount);
            PlayerPrefs.SetInt("indefineteBallSwapCount", _gameManager.IndefineteBallSwapCount);


            PlayerPrefs.SetInt("CurrentSceneIndex", currentSceneIndex);
            PlayerPrefs.SetInt("sceneIndex", sceneIndex);

            Debug.Log(PlayerPrefs.GetInt("CurrentSceneIndex"));
            Debug.Log(PlayerPrefs.GetInt("sceneIndex"));
            levelUp = false;
            _gameManager.saveBall();
            _scoreService.addFastUpdate();
            SceneManager.LoadScene(levelMap);
        }

        

    }


    protected void LevelUp()
    {
        if (levelUp)
        {
            int currentSceneIndex = PlayerPrefs.GetInt("CurrentSceneIndex");
            int sceneIndex = PlayerPrefs.GetInt("sceneIndex");
            int score = _gameManager.Score;


            PlayerPrefs.SetInt("normalBallCountRed", _gameManager.NormalBallCountRed);
            PlayerPrefs.SetInt("normalBallCountGreen", _gameManager.NormalBallCountGreen);
            PlayerPrefs.SetInt("normalBallCountYellow", _gameManager.NormalBallCountYellow);
            PlayerPrefs.SetInt("halfBallCount", _gameManager.HalfBallCount);
            PlayerPrefs.SetInt("slowBallCount", _gameManager.SlowBallCount);
            PlayerPrefs.SetInt("allBallSwapCount", _gameManager.AllBallSwapCount);
            PlayerPrefs.SetInt("indefineteBallSwapCount", _gameManager.IndefineteBallSwapCount);

            _gameManager.saveBall();
            _scoreService.addFastUpdate();

            currentSceneIndex++;

            
            PlayerPrefs.SetInt("Score", score);

            if (sceneIndex <= currentSceneIndex)
            {

                PlayerPrefs.SetInt("sceneIndex", currentSceneIndex);
                PlayerPrefs.SetInt("CurrentSceneIndex", currentSceneIndex);
            }

            int seasonIndex = currentSceneIndex / 20;

            switch (seasonIndex)
            {
                case 0:
                    SceneManager.LoadSceneAsync("Summer");
                    break;
                case 1:
                    SceneManager.LoadSceneAsync("Fall");
                    break;
                case 2:
                    SceneManager.LoadSceneAsync("Winter");
                    break;

                default:

                    break;
            }
        }
        
    }



    internal void restart()
    {

        int x = SceneManager.GetActiveScene().buildIndex;

        PlayerPrefs.SetInt("Score", _gameManager.Score);


        PlayerPrefs.SetInt("normalBallCountRed", _gameManager.NormalBallCountRed);
        PlayerPrefs.SetInt("normalBallCountGreen", _gameManager.NormalBallCountGreen);
        PlayerPrefs.SetInt("normalBallCountYellow", _gameManager.NormalBallCountYellow);
        PlayerPrefs.SetInt("halfBallCount", _gameManager.HalfBallCount);
        PlayerPrefs.SetInt("slowBallCount", _gameManager.SlowBallCount);
        PlayerPrefs.SetInt("allBallSwapCount", _gameManager.AllBallSwapCount);
        PlayerPrefs.SetInt("indefineteBallSwapCount", _gameManager.IndefineteBallSwapCount);
        

      
        _gameManager.saveBall();
        _scoreService.addFastUpdate();

        SceneManager.LoadScene(x);
    }

    internal void TimeUp(float amount)
    {
        time += amount;
        if (time > maxTime)
        {
            time = maxTime;
        }
        
    }


    internal void showAndHidePassword()
    {
        if (!show)
        {
            Password.contentType = TMP_InputField.ContentType.Standard;
            Password.ForceLabelUpdate();
            show = true;
        }
        else
        {
            Password.contentType = TMP_InputField.ContentType.Password;
            Password.ForceLabelUpdate();
            show = false;
        }
        
    }



    public void SetMusicVolume(Slider slider)
    {
        PlayerPrefs.SetFloat("MusicFloat", slider.value);
        Debug.Log(PlayerPrefs.GetFloat("MusicFloat"));
    }


    public void SetVolume(Slider slider)
    {

        audioSource.volume = slider.value;
        audioSeasonSource.volume = slider.value * 0.3f;
        audioJoystickSource.volume = slider.value * 0.3f;
        PlayerPrefs.SetFloat("SoundsFloat", slider.value);
    }

    


    private IEnumerator startPlay()
    {
        _gameManager.GameStage = GameStage.firstLook;
        

        yield return new WaitForSeconds(1);



        yield return new WaitForSeconds(1);

        _gameManager.GameStage = GameStage.PLay;

    }


    private void UpdateLevelTimer(float totalSeconds)
    {
        int minutes = Mathf.FloorToInt(totalSeconds / 60f);
        int seconds = Mathf.RoundToInt(totalSeconds % 60f);

        string formatedSeconds = seconds.ToString();

        if (seconds == 60)
        {
            seconds = 0;
            minutes += 1;
        }

        timer.text = minutes.ToString("00") + ":" + seconds.ToString("00");
    }

    

    private void OnDrawGizmos()
    {
        
    }




    private IEnumerator timeTextQuit()
    {
        yield return new WaitForSeconds(2);
        if(timeText != null)
        {
            timeText.gameObject.SetActive(false);
        }
        
    }





}

