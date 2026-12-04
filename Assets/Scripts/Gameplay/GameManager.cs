using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public enum GameStage { firstLook,PLay,Win,Fail}

public class GameManager : MonoBehaviour
{
    private  GameStage gameStage;

    [SerializeField] protected GameObject rewardBox;
    internal GameStage GameStage { get => gameStage; set => gameStage = value; }

    [SerializeField] private List<GameObject> ball = new List<GameObject>();
    
    string key = "Summer";

    protected int _levelIndex = 1;

    internal int LevelIndex { get => _levelIndex; set => _levelIndex = value; }


    protected bool spawned;
    internal bool Spawned { get => spawned; set => spawned = value; }

    protected bool switchBallBool;

    protected bool switchGiftBallBool;

    internal bool SwitchBallBool { get => switchBallBool; set => switchBallBool = value; }

    protected float eventTime;

    int firstWheelIndex;

    protected int score;
    internal int Score { get => score; set
        {
            if (value > 0)
            {

                int scoreToAdd = 10;
                startInstall();
                score += scoreToAdd; // �zelli�in de�erini g�ncelle
            }
            else if(value <= 0)
            {
                score = -value;
            }
        }
    }

   [SerializeField] protected int sceneIndex;

    internal int SceneIndex {
        get => sceneIndex;
		set {
            sceneIndex += 1;
        }
	}

    
    protected int gold;

    internal int Gold { get => gold; set => gold += value; }

    protected int token;

    internal int Token { get => token; set
        {
            if (value > 0)
            {
                token += 3; // �zelli�in de�erini g�ncelle
            }
        }
    }

    protected int characterIndex;

    internal int CharacterIndex { get => characterIndex; set => characterIndex += value; }


    public List<GameObject> canvasRankList;
    public GameObject canvasRank;
    public List<GameObject> currentRankList;
    private ScoreService _scoreService;
    protected SoundManager _soundManager;
    public UserBallManager userBallManager;
    private Wheel _wheel;
    public Transform canvasTransform;

    public RectTransform _target;

    public GameObject starImage;

    public GameObject starSpawnPos;






    #region ballCount

    [SerializeField] protected int normalBallCountRed;
    internal int NormalBallCountRed { get => normalBallCountRed; set
        {
            if (value > 0 && buttonNormalRed != null)
            {
                normalBallCountRed -= 1;
                textUpdate(buttonNormalRed.transform.GetChild(1).gameObject.GetComponent<Text>(), normalBallCountRed);

                imageTranceparent(buttonNormalRed, normalBallCountRed);
            }
            else if(value == 0)
            {
                normalBallCountRed += 10;
            }
        }
    }

    [SerializeField] protected int normalBallCountGreen;
    internal int NormalBallCountGreen
    {
        get => normalBallCountGreen; set
        {
            if (value > 0 && buttonNormalGreen != null)
            {
                normalBallCountGreen -= 1;
                textUpdate(buttonNormalGreen.transform.GetChild(1).gameObject.GetComponent<Text>(), normalBallCountGreen);
                imageTranceparent(buttonNormalGreen, normalBallCountGreen);

            }
            else if (value == 0)
            {
                normalBallCountGreen += 10;
            }
        }
    }

    [SerializeField] protected int normalBallCountYellow;
    internal int NormalBallCountYellow
    {
        get => normalBallCountYellow; set
        {
            if (value > 0 && buttonNormalYellow != null)
            {
                normalBallCountYellow -= 1;
                textUpdate(buttonNormalYellow.transform.GetChild(1).gameObject.GetComponent<Text>(), normalBallCountYellow);
                imageTranceparent(buttonNormalYellow, normalBallCountYellow);
            }
            else if (value == 0)
            {
                normalBallCountYellow += 10;
            }
        }
    }



    [SerializeField] protected int halfBallCount;
    internal int HalfBallCount { get => halfBallCount; set
        {
            if (value > 0 && buttonHalfBallSwap != null)
            {
                halfBallCount -= 1;
                textUpdate(buttonHalfBallSwap.transform.GetChild(1).gameObject.GetComponent<Text>(), halfBallCount);
                imageTranceparent(buttonHalfBallSwap, halfBallCount);


            }
            else if (value == 0)
            {
                halfBallCount += 2;
            }
        }
    }

    [SerializeField] protected int slowBallCount;
    internal int SlowBallCount
    {
        get => slowBallCount; set
        {
            if (value > 0 && buttonSlowBallSwap != null)
            {
                slowBallCount -= 1;
                textUpdate(buttonSlowBallSwap.transform.GetChild(1).gameObject.GetComponent<Text>(), slowBallCount);
                imageTranceparent(buttonSlowBallSwap, slowBallCount);


            }
            else if (value == 0)
            {
                slowBallCount += 2;
            }
        }
    }

    [SerializeField] protected int allBallSwapCount;
    public int AllBallSwapCount { get=> allBallSwapCount; set
        {
            if (value > 0 && buttonAllBallSwap != null)
            {
                
                allBallSwapCount -= 1;
                textUpdate(buttonAllBallSwap.transform.GetChild(1).gameObject.GetComponent<Text>(), allBallSwapCount);
                imageTranceparent(buttonAllBallSwap, allBallSwapCount);
            }
            else if (value == 0)
            {
                allBallSwapCount += 2;
            }
        }
    }

    [SerializeField] protected int indefineteBallSwapCount;
    public int IndefineteBallSwapCount
    {
        get => indefineteBallSwapCount; set
        {
            if (value > 0 && buttonIndefineteBallSwap != null)
            {
                indefineteBallSwapCount -= 1;
                textUpdate(buttonIndefineteBallSwap.transform.GetChild(1).gameObject.GetComponent<Text>(), indefineteBallSwapCount);
                imageTranceparent(buttonIndefineteBallSwap, indefineteBallSwapCount);

            }
            else if (value == 0)
            {
                indefineteBallSwapCount += 3;
            }
        }
    }



    [SerializeField] GameObject buttonNormalRed;
    [SerializeField] GameObject buttonNormalGreen;
    [SerializeField] GameObject buttonNormalYellow;
    [SerializeField] GameObject buttonAllBallSwap;
    [SerializeField] GameObject buttonSlowBallSwap;
    [SerializeField] GameObject buttonHalfBallSwap;
    [SerializeField] GameObject buttonIndefineteBallSwap;


    internal void textUpdate()
    {
        if(buttonNormalRed != null && buttonNormalGreen != null && buttonNormalYellow != null
            && buttonAllBallSwap != null && buttonSlowBallSwap != null
            && buttonHalfBallSwap != null && buttonHalfBallSwap != null) {
            textUpdate(buttonNormalRed.transform.GetChild(1).gameObject.GetComponent<Text>(), normalBallCountRed);
            textUpdate(buttonNormalGreen.transform.GetChild(1).gameObject.GetComponent<Text>(), normalBallCountGreen);
            textUpdate(buttonNormalYellow.transform.GetChild(1).gameObject.GetComponent<Text>(), normalBallCountYellow);
            textUpdate(buttonAllBallSwap.transform.GetChild(1).gameObject.GetComponent<Text>(), allBallSwapCount);
            textUpdate(buttonSlowBallSwap.transform.GetChild(1).gameObject.GetComponent<Text>(), slowBallCount);
            textUpdate(buttonHalfBallSwap.transform.GetChild(1).gameObject.GetComponent<Text>(), halfBallCount);
            textUpdate(buttonIndefineteBallSwap.transform.GetChild(1).gameObject.GetComponent<Text>(), indefineteBallSwapCount);
        }
       
    }

    #endregion


   public void startInstall()
    {
        GameObject newStar = (GameObject)Instantiate(starImage);

    }


    private void Awake()
    {

        _scoreService = GetComponent<ScoreService>();
        loadBall();
        _soundManager = GameObject.FindGameObjectWithTag("SoundManager").GetComponent<SoundManager>();
        userBallManager = GameObject.FindGameObjectWithTag("AddMob").GetComponent<UserBallManager>();
        if (SceneManager.GetActiveScene().name != "LevelMap")
        {
            _wheel = GameObject.FindGameObjectWithTag("Wheel").gameObject.GetComponent<Wheel>();
        }
        if (SceneManager.GetActiveScene().name != "LevelMap")
        {
            if (PlayerPrefs.GetInt("CurrentSceneIndex") % 20 >= 4)
            {
                StartCoroutine(rewardBoxActive());
            }
        }
        string userName = PlayerPrefs.GetString("username");
        string token = PlayerPrefs.GetString("token");
        _scoreService.addFastUpdate();
        _scoreService.GetUserScore(userName,token);

        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            Debug.Log("Error. Check internet connection!");
        }
        else
        {
         //   Debug.Log("Check internet conneted");
        }

        normalBallCountRed = PlayerPrefs.GetInt("normalBallCountRed");
        normalBallCountGreen = PlayerPrefs.GetInt("normalBallCountGreen");
        normalBallCountYellow = PlayerPrefs.GetInt("normalBallCountYellow");
        halfBallCount = PlayerPrefs.GetInt("halfBallCount");
        slowBallCount = PlayerPrefs.GetInt("slowBallCount");
        allBallSwapCount = PlayerPrefs.GetInt("allBallSwapCount");
        indefineteBallSwapCount = PlayerPrefs.GetInt("indefineteBallSwapCount");




        rankUpdate(currentRankList);
        gameStage = GameStage.PLay;
        _levelIndex = PlayerPrefs.GetInt("CurrentSceneIndex");

        
        
        score = PlayerPrefs.GetInt("Score");
        sceneIndex = PlayerPrefs.GetInt("sceneIndex");



        PlayerPrefs.SetInt(key, _levelIndex);
        spawned = false;
        switchBallBool = false;
        switchGiftBallBool = false;

        _levelIndex = 3;
        if (SceneManager.GetActiveScene().name != "LevelMap")
        {
            textUpdate();
            buttonControl();
        }


    }

    

    // Start is called before the first frame update


    void Start()
    {
        if (PlayerPrefs.GetInt("CurrentSceneIndex") % 20 >= 6)
        {
            int x = Random.Range(15, 30);
            int y = x + 10;
            Invoke("giftIvent",x);
            Invoke("tokenIvent", y);
        }
        firstWheelIndex = listCount();


        rankUpdate(currentRankList);
    }

    // Update is called once per frame
    void Update()
    {


        

        if (canvasRank.activeInHierarchy == true)
        {
            rankUpdate(canvasRankList);
        }
       
        // belirtilen levellarda belirlenen saniyelerde random event kodlar�n� �a��raca��z


        // if(LevelIndex % 30 == 10)

        // test edildi


        
       if(Input.GetKeyDown(KeyCode.W))
       {
            //  tokenIvent();
            giftIvent();
       }

        if (Input.GetKeyDown(KeyCode.E))
        {
            Application.Quit();
          //  giftIvent();
        }

        //


    }
   


  

    public void rankUpdate(List<GameObject> objList)
    {
        if(objList != null)
        {
            int rankScore = PlayerPrefs.GetInt("Score");
            int scoreSilver = 3000;
            int scoreGold = 8000;

            if (rankScore <= scoreSilver)
            {
                for (int i = 0; i < objList.Count; i++)
                {
                    if (i == 0)
                    {
                        objList[i].SetActive(true);
                    }
                    else
                    {
                        objList[i].SetActive(false);
                    }
                }
            }
            else if (rankScore > scoreSilver && rankScore <= scoreGold)
            {
                for (int i = 0; i < objList.Count; i++)
                {
                    if (i < 1)
                    {
                        objList[i].SetActive(false);
                    }
                    else if(i == 1)
                    {
                        objList[i].SetActive(true);
                    }
                    else
                    {
                        objList[i].SetActive(false);
                    }
                }
            }
            else if (rankScore > scoreGold )
            {
                for (int i = 0; i < objList.Count; i++)
                {
                    if (i < 2)
                    {
                        objList[i].SetActive(false);
                    }
                    else if(i == 2)
                    {
                        objList[i].SetActive(true);
                    }
                }
            }
        }
        
    }
    

    internal void gameControl()
    {


       if(ball.Count < 1)
        {
            gameStage = GameStage.Win;
        }


    }

    internal void addBall(GameObject obj)
    {
        ball.Add(obj);
    }

    internal List<GameObject> GetList()
    {
        return ball;
    }

    internal int listCount() 
    {
        return ball.Count;
    }



    internal void removeBall(GameObject obj)
    {
        ball.Remove(obj);
    }

    internal void halfBall()
    {

        if(listCount() > firstWheelIndex / 2)
        {
            int x = listCount() / 2 - 1;

            for (int i = 0; i <= x; i++)
            {
                int n = Random.Range(0, listCount());
                WhellBallStateManager newStatemanager = ball[n].GetComponent<WhellBallStateManager>();
                if (newStatemanager.NewSpoon.CanShot)
                {
                    newStatemanager.NewSpoon.Active = true;
                    ball[n].GetComponent<Renderer>().material.color = newStatemanager.FirstMaterial.color;
                    ball[n].GetComponent<Renderer>().material.color = newStatemanager.materialFirstColor;
                    newStatemanager.EndColor = ball[n].GetComponent<WhellBallStateManager>().FirstMaterial.color;
                    if(newStatemanager.CurrentState == newStatemanager.ShieldState)
                    {
                        ball[n].GetComponent<Renderer>().material = newStatemanager.FirstMaterial;
                        ball[n].GetComponent<Renderer>().material.color = newStatemanager.materialFirstColor;
                        newStatemanager.Shield.SetActive(false);
                        newStatemanager.particleInstall(newStatemanager.FireWorkParicle,4);
                    }
                    else if(newStatemanager.CurrentState == newStatemanager.IndefiniteState)
                    {
                        ball[n].GetComponent<Renderer>().material = newStatemanager.FirstMaterial;
                        ball[n].GetComponent<Renderer>().material.color = newStatemanager.materialFirstColor;
                        newStatemanager.EndColor = ball[n].GetComponent<WhellBallStateManager>().FirstMaterial.color;
                        newStatemanager.particleInstall(newStatemanager.FireWorkParicle,4);
                    }
                    
                    score += 1;
                    newStatemanager.particleInstall(newStatemanager.FireWorkParicle,4);
                    startInstall();
                    ball.Remove(ball[n]);
                }
                else
                {
                    continue;
                }
                


            }
        }
       
        

    }
    

    protected void tokenIvent()
    {
        if (!switchBallBool)
        {
            if (ball.Count > 1)
            {
                int x = Random.Range(0, listCount());

                WhellBallStateManager whellBallStateManager = ball[x].GetComponent<WhellBallStateManager>();

                if(whellBallStateManager.CurrentState == whellBallStateManager.IndefiniteState)
                {
                    
                    

                    whellBallStateManager.OldState = whellBallStateManager.CurrentState;
                    whellBallStateManager.SwitchState(whellBallStateManager.WhellBallTokenState);
                }


                else if(whellBallStateManager.CurrentState == whellBallStateManager.ShieldState)
                {

                    whellBallStateManager.OldState = whellBallStateManager.CurrentState;
                    whellBallStateManager.SwitchState(whellBallStateManager.WhellBallTokenState);
                }
                else if (whellBallStateManager.CurrentState == whellBallStateManager.WhellBallGiftState)
                {
                    Debug.Log("null");
                }
                else if (whellBallStateManager.CurrentState == whellBallStateManager.WhellBallTokenState)
                {
                    Debug.Log("null");
                }

                else
                {
                    Debug.Log("state �ndefinite ve shield de�il");
                    whellBallStateManager.OldMaterial = whellBallStateManager.gameObject.GetComponent<Renderer>().material;
                    whellBallStateManager.OldState = whellBallStateManager.CurrentState;
                    whellBallStateManager.SwitchState(whellBallStateManager.WhellBallTokenState);
                }
                
                
            }

        }
    }



    // 7. top bunu verebiliriz giftstate aktif oldu�unda ise  1.3. ve 5. toplar� buradanda hediye veriyoruz
    protected void giftIvent()
    {
        if (!switchBallBool)
        {
            if (ball.Count > 1)
            {
                int x = Random.Range(0, listCount());

                WhellBallStateManager whellBallStateManager = ball[x].GetComponent<WhellBallStateManager>();

                if (whellBallStateManager.CurrentState == whellBallStateManager.IndefiniteState)
                {
                   
                    
                    whellBallStateManager.OldState = whellBallStateManager.CurrentState;
                    whellBallStateManager.SwitchState(whellBallStateManager.WhellBallGiftState);

                }
                else if (whellBallStateManager.CurrentState == whellBallStateManager.ShieldState)
                {

                    whellBallStateManager.OldState = whellBallStateManager.CurrentState;
                    whellBallStateManager.SwitchState(whellBallStateManager.WhellBallGiftState);
                }
                else if(whellBallStateManager.CurrentState == whellBallStateManager.WhellBallGiftState)
                {
                    Debug.Log("null");
                }
                else if (whellBallStateManager.CurrentState == whellBallStateManager.WhellBallTokenState)
                {
                    Debug.Log("null");
                }
                else
                {
                    Debug.Log("state �ndefinite ve shield de�il");
                    whellBallStateManager.OldMaterial = whellBallStateManager.gameObject.GetComponent<Renderer>().material;
                    whellBallStateManager.OldState = whellBallStateManager.CurrentState;
                    whellBallStateManager.SwitchState(whellBallStateManager.WhellBallGiftState);
                }


            }

        }
    }


    // �zel toplar ve gift kutusunu burada kullanabiliri, carkin disinda vurulacak ogeler
    protected void spawnPrivateBall(List<GameObject> spawnBallList, List<Transform> spawnTransform)
    {
        if (!spawned)
        {
            int x = Random.Range(0, spawnBallList.Count);
            int n = Random.Range(0, spawnTransform.Count);

            GameObject spawnBall = Instantiate(spawnBallList[x], spawnTransform[n].position, Quaternion.identity);


            spawned = true;
            // spawn edilen gameobje yok olduktan sonra gamemanagere eri�ip spawned� false edicek
        }


    }
    
    protected IEnumerator rewardBoxActive()
    {
        // base 9 , 14 aras�
        int x = Random.Range(9, 14);

        if(_wheel.Season == Season.kis)
        {
            float xAxis = Random.Range(-1.9f,1.9f);
            float yAxis = Random.Range(1.67f,2.4f);
            rewardBox.transform.localScale = Vector3.one * 12;
            rewardBox.transform.position = new Vector3(xAxis, yAxis, rewardBox.transform.position.z);

        }
        else if (_wheel.Season == Season.sonbahar)
        {
            float xAxis = Random.Range(-1f, 1f);
            float yAxis = Random.Range(0f, 1f);
            rewardBox.transform.localScale = Vector3.one * 10;
            rewardBox.transform.position = new Vector3(xAxis, yAxis, rewardBox.transform.position.z);

        }
        else if (_wheel.Season == Season.yaz)
        {
            float xAxis = Random.Range(-1.64f, -0.116f);
            float yAxis = Random.Range(2.17f, 2.88f);  
            rewardBox.transform.localScale = Vector3.one * 8;
            rewardBox.transform.position = new Vector3(xAxis, yAxis, rewardBox.transform.position.z);

        }

        yield return new WaitForSeconds(x);
        rewardBox.SetActive(true);
    }
    private void OnApplicationQuit()
    {
        
        PlayerPrefs.SetInt("sceneIndex", sceneIndex);
        PlayerPrefs.SetInt("Token", token);
        _scoreService.addFastUpdate();
        saveBall();

    }

    internal void textUpdate(Text _text, int count)
    {
        _text.text = count.ToString();
    }


    internal void imageTranceparent(GameObject obj, int count)
    {

        Image imageCircle = obj.GetComponent<Image>();
        Image imageMain = obj.transform.GetChild(0).gameObject.GetComponent<Image>();
        if (count > 0)
        {
            imageCircle.color = new Color(255, 255, 255, 1f);
            imageMain.color = new Color(255, 255, 255, 1f);
        }
        else
        {
            imageCircle.color = new Color(255, 255, 255, 0.5f);
            imageMain.color = new Color(255, 255, 255, 0.75f);
        }

    }


    internal void buttonControl()
    {
        if (buttonNormalRed != null && buttonNormalGreen != null && buttonNormalYellow != null
            && buttonAllBallSwap != null && buttonSlowBallSwap != null
            && buttonHalfBallSwap != null && buttonHalfBallSwap != null) {

            imageTranceparent(buttonNormalRed, normalBallCountRed);
            imageTranceparent(buttonNormalGreen, normalBallCountGreen);
            imageTranceparent(buttonNormalYellow, normalBallCountYellow);
            imageTranceparent(buttonHalfBallSwap, halfBallCount);
            imageTranceparent(buttonSlowBallSwap, slowBallCount);
            imageTranceparent(buttonIndefineteBallSwap, indefineteBallSwapCount);
            imageTranceparent(buttonAllBallSwap, allBallSwapCount);
        }
            
    }

    private void loadBall()
    {
    }

    // guzel çalışıyor

    public void saveBall()
    {


        PlayerPrefs.SetInt("normalBallCountRed", normalBallCountRed);
        PlayerPrefs.SetInt("normalBallCountGreen", normalBallCountGreen);
        PlayerPrefs.SetInt("normalBallCountYellow", normalBallCountYellow);
        PlayerPrefs.SetInt("halfBallCount", halfBallCount);
        PlayerPrefs.SetInt("slowBallCount", slowBallCount);
        PlayerPrefs.SetInt("allBallSwapCount", AllBallSwapCount);
        PlayerPrefs.SetInt("indefineteBallSwapCount", indefineteBallSwapCount);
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


        userBallManager.UpdateSaveBall(newData);

    }

    

    

}
