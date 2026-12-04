using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelMapScript : MonoBehaviour
{
    GameManager _gameManager;

    [SerializeField] protected GameObject Flag;

    [SerializeField] protected Transform canvasTransform;

    [SerializeField] protected List<GameObject> buttonList = new List<GameObject>();
    [SerializeField] protected List<GameObject> newButtonList = new List<GameObject>();

    [SerializeField] protected List<GameObject> mapList = new List<GameObject>();

    public LevelMapDataScript levelMapDataSummer, levelMapDataFall, LevelMapDataWinter;

    [SerializeField]  private LevelMapDataScript currentLevelMapData;
    [SerializeField]  private LevelMapDataScript newlevelMapData;

    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider soundsSlider;
    [SerializeField] private AudioSource audioSource;

    public GameObject loadingObj;

    public Vector2[] newPos;
    private SoundManager _soundManager;

    public Transform animBarTransform;

    
    
    private IEnumerator ButtonLoadWithDelay()
    {
        int n = PlayerPrefs.GetInt("sceneIndex") % 20;

        int x = PlayerPrefs.GetInt("sceneIndex") / 20;

        x = x % 3;

        for (int i = 0; i < buttonList.Count; i++)
        {
            GameObject newButton;

            if (i <= n)
            {
                newButton = Instantiate(buttonList[i]);
                newButton.transform.name = "Level" + (i + 1).ToString();
                string newString = newButton.transform.name;

                newButton.GetComponent<Button>().onClick.AddListener(() => wishedLevelUp(newString));
                newButton.GetComponent<Button>().onClick.AddListener(() => _soundManager.getlevelMapClip());
            }
            else
            {
                newButton = Instantiate(Flag);
            }

            // Set the parent to the specific empty game object with preset positions
            Transform targetParent = canvasTransform.GetChild(x).transform.GetChild(i); // Get the empty game object at index i
            newButton.transform.SetParent(targetParent, false); // Set parent without changing position
            RectTransform rectTransform = newButton.GetComponent<RectTransform>();
            rectTransform.anchoredPosition = Vector2.zero; // Reset the anchored position to zero

            newButtonList.Add(newButton);

            yield return new WaitForSeconds(0.25f);
        }

    
    }



    void buttonLoadDelay()
    {
        StartCoroutine(ButtonLoadWithDelay());
    }

    private void Awake()
    {
        _soundManager = GameObject.FindGameObjectWithTag("SoundManager").GetComponent<SoundManager>();

        
        Invoke("buttonLoadDelay", 0.5f);

        //ballAdd("normalBallCountRed",5000);
        //ballAdd("normalBallCountGreen",5000);
        //ballAdd("normalBallCountYellow" , 5000);
        //ballAdd("halfBallCount",10);
        //ballAdd("slowBallCount", 10);
        //ballAdd("allBallSwapCount" , 10);
        //ballAdd("indefineteBallSwapCount" , 5000);

    }
    // Start is called before the first frame update


    
    private void Start()
    {

        Application.targetFrameRate = Screen.currentResolution.refreshRate;
        _gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();

        int x = PlayerPrefs.GetInt("sceneIndex") / 20;

        x = x % 3;

        for (int i = 0; i < mapList.Count; i++)
        {
            if (i < mapList.Count)
            {
                if (x == i)
                {
                    mapList[i].SetActive(true);
                }
                else
                {
                    mapList[i].SetActive(false);
                }
            }
            else
            {
                // mapList dizisi boyutunu a�t���n�zda buraya d��ebilirsiniz.
                // Bu durumu ele alabilirsiniz.
            }
        }


        if (!PlayerPrefs.HasKey("MusicFloat"))
        {
             PlayerPrefs.SetFloat("MusicFloat" , 1);

        }

        if (!PlayerPrefs.HasKey("SoundsFloat"))
        {
            PlayerPrefs.SetFloat("SoundsFloat" ,1);

        }
        if (!PlayerPrefs.HasKey("Mute"))
        {
            PlayerPrefs.SetInt("Mute",  0);
            // 0 veya 1;
        }
        if (!PlayerPrefs.HasKey("wishedLevelIndex"))
        {
            PlayerPrefs.GetInt("wishedLevelIndex");
        }

        if (!PlayerPrefs.HasKey("sceneIndex"))
        {
            PlayerPrefs.GetInt("sceneIndex");
        }

        if (!PlayerPrefs.HasKey("CurrentWeaponIndex"))
        {
            PlayerPrefs.SetInt("CurrentWeaponIndex", 0);
        }
        if (!PlayerPrefs.HasKey("CurrentCharacterIndex"))
        {
            PlayerPrefs.SetInt("CurrentCharacterIndex", 0);
        }

        audioSource.volume = PlayerPrefs.GetFloat("SoundsFloat");
        musicSlider.value = PlayerPrefs.GetFloat("MusicFloat");
        soundsSlider.value = PlayerPrefs.GetFloat("SoundsFloat");
        if(PlayerPrefs.GetInt("Mute") == 1)
        {
            audioSource.mute = true;
        }
        else
        {
            audioSource.mute = false;
        }




    }

    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.P))
        {

        }
        if (Input.GetKeyDown(KeyCode.F1))
        {
            PlayerPrefs.SetInt("sceneIndex", 2);
        }
        if (Input.GetKeyDown(KeyCode.F2))
        {
            PlayerPrefs.SetInt("sceneIndex", 22);
        }
        if (Input.GetKeyDown(KeyCode.F3))
        {
            PlayerPrefs.SetInt("sceneIndex", 101);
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
        PlayerPrefs.SetFloat("SoundsFloat", slider.value);
    }

    public void SetMute()
    {
        if(PlayerPrefs.GetInt("Mute") == 0)
        {
            PlayerPrefs.SetInt("Mute" , 1);
        }
        else if(PlayerPrefs.GetInt("Mute") == 1)
        {
            PlayerPrefs.SetInt("Mute", 0);
        }
        if (PlayerPrefs.GetInt("Mute") == 1)
        {
            audioSource.mute = true;
        }
        else
        {
            audioSource.mute = false;
        }
        Debug.Log(PlayerPrefs.GetInt("Mute"));
    }



    private void levelUp()
    {

        StartCoroutine(levelUpDelay());




    }

    private void wishedLevelUp(string buttonString)
    {
        StartCoroutine(wishedLevel(buttonString));
    }

    private IEnumerator wishedLevel(string newString)
    {
        if(newString.Length == 6)
        {

           int newInt = int.Parse(newString.Substring(5, 1));
            PlayerPrefs.SetInt("wishedLevelIndex", newInt);
        }
        else if(newString.Length == 7)
        {
            int newInt = int.Parse(newString.Substring(5, 2));
            PlayerPrefs.SetInt("wishedLevelIndex", newInt);
        }
        else if (newString.Length == 8)
        {
            int newInt = int.Parse(newString.Substring(5, 3));
            PlayerPrefs.SetInt("wishedLevelIndex", newInt);
        }
        else if (newString.Length == 9)
        {
            int newInt = int.Parse(newString.Substring(5, 4));
            PlayerPrefs.SetInt("wishedLevelIndex", newInt);
        }
        // �imdilik satabil de�il oldu�unda aktif ederim
       // loadingObj.SetActive(true);


        yield return new WaitForSeconds(0.5f);


        int newIndex = ((PlayerPrefs.GetInt("sceneIndex") / 20) * 20 ) + PlayerPrefs.GetInt("wishedLevelIndex");

        PlayerPrefs.SetInt("CurrentSceneIndex", newIndex - 1);

        int n = PlayerPrefs.GetInt("sceneIndex");

        n = n / 20;

        n = n % 3;

        if (n == 0)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync("Summer");
            operation.allowSceneActivation = false;
            while (!operation.isDone)
            {
                float progress = Mathf.Clamp01(operation.progress / 0.9f); // Y�kleme i�leminin ilerleme y�zdesi

                loadingObj.GetComponent<LoadingMenu>().fillSlider.value = progress; // Loading �ubu�unu g�ncelle
                loadingObj.GetComponent<LoadingMenu>().perText.text = ":" + Mathf.Round(progress * 100) ;
                Debug.Log(operation.progress);

                if (progress >= 1f)
                {
                    operation.allowSceneActivation = true; // Sahneyi etkinle�tir
                }

                yield return null;
            }
        }
        else if (n == 1)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync("Fall");
            operation.allowSceneActivation = false;
            while (!operation.isDone)
            {
                float progress = Mathf.Clamp01(operation.progress / 0.9f); // Y�kleme i�leminin ilerleme y�zdesi

                loadingObj.GetComponent<LoadingMenu>().fillSlider.value = progress; // Loading �ubu�unu g�ncelle
                loadingObj.GetComponent<LoadingMenu>().perText.text = progress.ToString(); // Loading �ubu�unu g�ncelle
                Debug.Log(progress);

                if (progress >= 1f)
                {
                    operation.allowSceneActivation = true; // Sahneyi etkinle�tir
                }

                yield return null;
            }
        }
        else if (n== 2)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync("Winter");
            operation.allowSceneActivation = false;
            while (!operation.isDone)
            {
                float progress = Mathf.Clamp01(operation.progress / 0.9f); // Y�kleme i�leminin ilerleme y�zdesi

                loadingObj.GetComponent<LoadingMenu>().fillSlider.value = progress; // Loading �ubu�unu g�ncelle
                loadingObj.GetComponent<LoadingMenu>().perText.text = progress.ToString(); // Loading �ubu�unu g�ncelle
                Debug.Log(progress);


                if (progress >= 1f)
                {
                    operation.allowSceneActivation = true; // Sahneyi etkinle�tir
                }

                yield return null;
            }
        }

    }


    public IEnumerator levelUpDelay()
    {
        yield return new WaitForSeconds(0.75f);

        int sceneIndex = PlayerPrefs.GetInt("sceneIndex");
        int sceneCategory = sceneIndex % 3;

        switch (sceneCategory)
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
                Debug.LogError("Invalid scene index");
                break;
        }
    }



    void ballAdd(string name, int count)
    {
        // PlayerPrefs'te anahtar kontrol� yap�n.
        if (!PlayerPrefs.HasKey(name))
        {
            // Anahtar yoksa veya de�eri 0 ise, 10 ekleyin.
            PlayerPrefs.SetInt(name, count);
            PlayerPrefs.Save(); // De�i�iklikleri kaydetmek �nemlidir.
        }
        else
        {
            // Anahtar zaten varsa ve de�eri 0 de�ilse, mevcut de�eri alabilirsiniz.
            int currentValue = PlayerPrefs.GetInt(name);

        }
    }

	



}
