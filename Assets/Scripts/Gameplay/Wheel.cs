using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;



public enum WheelState { normal, hideAndSeek,fullHide, slow,fast ,upDown,moveSpoon, typeType}
public enum Season { yaz,kis,sonbahar}

public class Wheel : MonoBehaviour
{
    public LevelDataScript levelData;

    [SerializeField] protected bool shieldBool;
    internal bool Shield { get => shieldBool; }

    [SerializeField] protected Season season;

     

    internal Season Season { get => season; set => season = value; }

    protected WheelState wheelState;
    internal WheelState WheelState { get => wheelState; set => wheelState = value; }

    [Range(-100, 100)] [SerializeField] protected float Speed;
    internal float speed { get => Speed; set
        {
            if (value == 0)
            {
                Speed -= 3;
                if (Speed <= -72)
                {
                    Speed = -72f;
                }
            }
            
        }
    }

    [SerializeField] private float currentSpeed;
    [SerializeField] private float slowSpeed;
    [SerializeField] private float fastSpeed;

    [Range(1, 12)] [SerializeField] protected int FanCount;
    internal int fanCount { get => FanCount; set => FanCount = value; }

    // level ?zerinde ka? tane topun iki kez vurulmas?n? sa?lamak i?in say? tutuk

    protected int SupriseCount;
    protected int shieldCount;
    protected int shieldTwiceCount;
    protected int shieldindefiniteCount;
    protected int shieldindefiniteTwiceCount;
    
    
    protected int indefiniteCount;
    protected int indefiniteTwiceCount;
    protected int indefiniteshieldCount;
    protected int indefiniteshieldTwiceCount;

    
    protected int hideAndSeekCounter;

    protected int moveSpoonCount;
    
    

    [SerializeField] protected GameObject shield;
    
    GameObject fan;

    [SerializeField] protected List<Material> wheelBallMaterial = new List<Material>();

    public List<Material> WheelBallMaterial { get => wheelBallMaterial; }

    // ilk ba?taki toplar?n ?arka gidi? animasonu i?in bir lisete olu?turdum;
    List<GameObject> ball = new List<GameObject>();
    // baz? toplar?n iki kez vurulmas?n? iste?i i?in di?er liste ile ?ak??mas?n diye bir liste 
    List<GameObject> SupriseBall = new List<GameObject>();


    bool upDownWheelBool;

    bool isActivate;

    [SerializeField] List<GameObject> whellList = new List<GameObject>();
    List<GameObject> whellHide = new List<GameObject>();
    public List<GameObject> whellHide2 = new List<GameObject>();
    List<GameObject> whellFirsList = new List<GameObject>();
    List<GameObject> whellSecondList = new List<GameObject>();
    
    //belirsiz topun materiali
    [SerializeField] internal Material indefiniteMat;
   
    GameManager _gameManager;

    float typeTime = 5f;



    [Header("Start Animation")]
    public int count;
    // a?a??daki timerlar ise ba?taki animasyonlar i?in
    protected float time;
    public float timer;

    private float stateTime = 0;
    private float stateTimer = 2f;

    private void Awake()
    {
        _gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();

        Speed = -60f;
        slowSpeed = -40f;
        fastSpeed = -80f;
        currentSpeed = speed;

        getLevelData();

        if (season == Season.yaz)
        {
            fan = transform.GetChild(0).transform.GetChild(0).gameObject;

        }
        else if(season == Season.sonbahar)
        {
            fan = transform.GetChild(1).transform.GetChild(0).gameObject;
        }
        else
        {
            fan = transform.transform.GetChild(0).gameObject;
        }
       

        FanController();
        
    }

    private void Start()
    {
        isActivate = false;
        count = 0;
        time = 0;
        Suprise();

        
        switch (wheelState)
        {
            case WheelState.normal:

                break;
            case WheelState.fast:

                break;
            case WheelState.hideAndSeek:
                hideAndSeekController();
                break;
            case WheelState.fullHide:
                fullHide();
                break;
            case WheelState.upDown:
                upDownWheelBool = true;
                break;
            case WheelState.moveSpoon:
                StartCoroutine(spoonMove());
                break;
        }
        
        if (shieldBool)
        {
            shield.SetActive(true);
        }

    }



    private void Update()
    {

        if (wheelState == WheelState.slow)
        {
            transform.Rotate(0, 0, currentSpeed * Time.deltaTime);
            currentSpeed = slowSpeed;
            stateTime += Time.deltaTime;
            if (stateTime >= stateTimer)
            {

                wheelState = WheelState.normal;

            }
        }
        else if (wheelState == WheelState.fast)
        {
            transform.Rotate(0, 0, currentSpeed * Time.deltaTime);
            currentSpeed = fastSpeed;
            stateTime += Time.deltaTime;
            if (stateTime >= stateTimer)
            {

                wheelState = WheelState.normal;

            }
        }
        else if (wheelState == WheelState.normal)
        {
            transform.Rotate(0, 0, currentSpeed * Time.deltaTime);
            stateTime = 0;
            currentSpeed = Speed;
        }
        else if (wheelState == WheelState.typeType)
        { // 8 1 okey
            typeTime -= Time.deltaTime;
            float angle = 360 / fanCount;
            if (typeTime <= 0)
            {
                if (transform.eulerAngles.z % angle >= 1)
                {

                    transform.Rotate(0, 0, Speed * Time.deltaTime);

                }
                else
                {
                    typeTime = 5f;
                    transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, transform.eulerAngles.z - 1);
                    Debug.Log(transform.eulerAngles.z % angle);
                }

            }


        }
        else if (wheelState == WheelState.hideAndSeek)
        {
            transform.Rotate(0, 0, currentSpeed * Time.deltaTime);
        }
        else
        {
            transform.Rotate(0, 0, currentSpeed * Time.deltaTime);
        }


    }

    

    private void LateUpdate()
    {
        time += Time.deltaTime;
        if (count < fanCount)
        {
            if (time >= timer)
            {
                // her bir a?amada ball listesindeki bir topun alfas?n? 0 dan 0.5 e ?ekmek i?in kulland???m kod
                if (ball[count].GetComponent<WhellBallStateManager>().CurrentState == ball[count].GetComponent<WhellBallStateManager>().IndefiniteState)
                {
                    count++;
                    time = 0;
                }
                else
                {
                    count++;
                    time = 0;
                }

            }
        }


        if (upDownWheelBool)
        {
            // level 14 deki gibi arkal? ?nl? dizilim olursa ?ndeki elemanlar?n listesini kontrol etmemiz gerekiyor
            if (!isActivate)
            {
                for (int i = 0; i < whellFirsList.Count; i++)
                {

                    // level 14 ise 
                    isActivate = whellFirsList.All(x => x.GetComponent<Spoon>().Active);

                    Debug.Log(isActivate);


                    // burdan sonra bu arkadaki elemanlar?n rotasyonlar?n? de?i?tirip vurmaya a??k yap?caz

                }
            }

            if (isActivate)
            {
                for (int j = 0; j < whellSecondList.Count; j++)
                {
                    // rotasyonlar? ile ilgili s?k?nt? ??k?yor


                    whellSecondList[j].GetComponent<Spoon>().CanShot = true;




                    StartCoroutine(whellSecondList[j].GetComponent<Spoon>().spoonUp(upDownWheelBool));



                }


            }


        }

    }

    private void FanController()
    {

        // ka? tane fan olucaksa onlar?n aras?ndaki rotation fark?n? hesaplamak i?in bir b?lme i?lemi uygul?yoruz obje ona g?re ayarland?
        float angle = 360 / fanCount;
        
        
        for(int i = 0; i < fanCount; i++)
        {

            GameObject newFan = (GameObject)Instantiate(fan, fan.transform.position, Quaternion.identity);
            newFan.transform.parent = fan.transform.parent;
            newFan.transform.localScale = fan.transform.localScale;
            
            newFan.transform.name = "Wheel" + i.ToString();

            newFan.AddComponent<Spoon>();
            // yeni fanlar?n rotation lar? x eksenininden farkl?l?k oluyor fan?n?n y?n?n? de?i?tirmek istersek 270 yapabiliirsiniz
            whellList.Add(newFan);
            whellHide.Add(newFan);
            
            int whellZrotate = 0;

            // level 14 gibi bir level istenirse sahneden bu boolean? etkinle?tirip kullanabiliriz
            if (wheelState == WheelState.upDown)
            {
                if(i %2 == 1)
                {
                    
                    if(season == Season.yaz)
                    {
                        whellZrotate = -50;
                    }
                    else if(season == Season.sonbahar)
                    {

                        whellZrotate = -30;

                    }
                    else if(season == Season.kis)
                    {
                        whellZrotate = -29;
                    }
                    
                    newFan.GetComponent<Spoon>().CanShot = false;
                    whellSecondList.Add(newFan);
                }
                else
                {
                    whellZrotate = 0;
                    newFan.GetComponent<Spoon>().CanShot = true;
                    whellFirsList.Add(newFan);
                }
            }
            else
            {
                whellZrotate = 0;
                whellList[i].GetComponent<Spoon>().CanShot = true;

            }

            GameObject newball = new GameObject();

            //olu?an fanlar?n i?indeki toplara ula?mak i?in bunu kullan?yoruz
            if (season == Season.yaz)
            {
                newball = newFan.transform.GetChild(0).transform.GetChild(0).transform.GetChild(0).transform.GetChild(0).gameObject;
                newFan.transform.localEulerAngles = new Vector3(angle * i, 90, 0);
                newFan.transform.GetChild(0).transform.GetChild(0).localEulerAngles = new Vector3(0, 0, whellZrotate);

            }
            else if (season == Season.sonbahar)
            {

                newball = newFan.transform.GetChild(0).transform.GetChild(2).transform.GetChild(0).gameObject;

                newFan.transform.localEulerAngles = new Vector3(0, 0, angle * i);
                newFan.transform.GetChild(0).transform.localEulerAngles = new Vector3(whellZrotate, 0, 0);


            }
            else if(season == Season.kis)
            {

                newball = newFan.transform.GetChild(0).transform.GetChild(0).transform.GetChild(0).transform.gameObject;
                
                newFan.transform.localEulerAngles = new Vector3(0, 0, angle * i);

                newFan.transform.GetChild(0).transform.localEulerAngles = new Vector3(whellZrotate, 0, 0);
                
                


            }

            
            
            
            
            
            // toplara ula?t?ktan sonra ilk animasyonu yapmak i?in ve Suprise ballar? denetlemek i?in iki listeye at?yoruz
            
            ball.Add(newball);
            SupriseBall.Add(newball);
            

            // olu?an toplar?n material lar?n? random ?ekilde ayarl?yoruz
            int x = Random.Range(0, wheelBallMaterial.Count);

            newball.GetComponent<Renderer>().material = wheelBallMaterial[x];

            newball.transform.name = "Normal";



            newball.GetComponent<WhellBallStateManager>().OldMaterial = wheelBallMaterial[x];
            newball.GetComponent<WhellBallStateManager>().FirstMaterial = wheelBallMaterial[x];

            newball.GetComponent<WhellBallStateManager>().materialFirstColor = wheelBallMaterial[x].color;

            _gameManager.addBall(newball);

            Color oldColor = newball.GetComponent<MeshRenderer>().material.color;
            
            newball.GetComponent<MeshRenderer>().material.color = colorAlphaChange(oldColor,0.5f);


           

            if(i == fanCount - 1)
            {

                Destroy(fan);

            }
        }

    }

    private Color colorAlphaChange(Color color, float colorAlpha){
        Color newColor = new Color(color.r,color.g, color.b, colorAlpha);
        return newColor;
    }


    private void Suprise()
    {
        for (int j = 0; j < SupriseCount; j++)
        {

            int y = Random.Range(0, SupriseBall.Count);

            SupriseBall[y].transform.name = "Suprise";

            

          //  Debug.Log("Suprise objesi  " + y);

            SupriseBall.Remove(SupriseBall[y]);


        }

        for (int z = 0; z < shieldCount; z++)
        {
            int ny = Random.Range(0, SupriseBall.Count);
            if(shieldTwiceCount > 0)
            {
                SupriseBall[ny].transform.name = "ShieldTwice";
                shieldTwiceCount--;
                
            }

            else if(shieldindefiniteCount > 0)
            {
                SupriseBall[ny].transform.name = "Shieldindefinite"; 
                shieldindefiniteCount--;
            }
            else if (shieldindefiniteTwiceCount > 0)
            {
                SupriseBall[ny].transform.name = "ShieldindefiniteTwice";
                shieldindefiniteTwiceCount--;
            }
            else
            {
                SupriseBall[ny].transform.name = "Shield";
            }


            SupriseBall.Remove(SupriseBall[ny]);
        }


        for (int n = 0; n < indefiniteCount ; n++)
        {
            int newN = Random.Range(0, SupriseBall.Count);

            if (indefiniteTwiceCount > 0)
            {
                SupriseBall[newN].transform.name = "indefiniteTwice";
                indefiniteTwiceCount--;
            }
            else if(indefiniteshieldCount > 0)
            {
                SupriseBall[newN].transform.name = "indefiniteshield";
                indefiniteshieldCount--;
            }
            else if (indefiniteshieldTwiceCount > 0)
            {
                SupriseBall[newN].transform.name = "indefiniteshieldTwice";
                indefiniteshieldTwiceCount--;
            }
            else
            {
                SupriseBall[newN].transform.name = "indefinite";
            }
            
            SupriseBall[newN].GetComponent<Renderer>().material = indefiniteMat;
            SupriseBall.Remove(SupriseBall[newN]);
        }





    }


    private void hideAndSeekController()
    {
        for (int i = 0; i < hideAndSeekCounter; i++)
        {
            int x = Random.Range(0, whellHide.Count);
            var newObj = whellHide[x];

            whellHide2.Add(newObj);

            newObj.GetComponent<Spoon>().meshClose();

            whellHide.Remove(newObj);




        }
    }


    private void fullHide()
    {


        for (int i = 1; i < whellList.Count; i++)
        {
            int x = Random.Range(0, whellHide.Count);
            var newObj = whellHide[x];

            whellHide2.Add(newObj);

            newObj.GetComponent<Spoon>().meshClose();

            whellHide.Remove(newObj);



        }

    }


    public void newMeshOpen()
    {
        if(whellHide2 != null && whellHide2.Count != 0)
        {
            int x = Random.Range(0,whellHide2.Count);
            Spoon newSpoon = whellHide2[x].GetComponent<Spoon>();
            newSpoon.meshOpen();
            whellHide2.Remove(whellHide2[x]);


        }
        else
        {

        }


    }


    internal void WheelCanShot()
    {
        for (int i = 0; i < whellList.Count; i++)
        {
            whellList[i].gameObject.GetComponent<Spoon>().CanShot = true; 
        }
    }


    private IEnumerator spoonMove()
    {
        List<GameObject> newList = whellList;
        

        for(int i = 0;i < moveSpoonCount; i++)
        {
            
            int x = Random.Range(0, newList.Count);
            var spoonObj = newList[x];
            Spoon newSpoon = spoonObj.GetComponent<Spoon>();
            newSpoon.AnimBool = true;
            newList.Remove(newList[x]);
            yield return new WaitForSeconds(0.2f);
        }

        yield break;

        

    }

    


    protected void getLevelData()
    {
        
        int x = PlayerPrefs.GetInt("CurrentSceneIndex");

        wheelState = levelData.LevelManagers[x].wheelState;

        shieldBool = levelData.LevelManagers[x].shieldBool;
        fanCount  = levelData.LevelManagers[x].FanCount;
        SupriseCount = levelData.LevelManagers[x].SupriseCount;

        shieldCount = levelData.LevelManagers[x].shieldCount;
        shieldTwiceCount = levelData.LevelManagers[x].shieldTwiceCount;
        shieldindefiniteCount = levelData.LevelManagers[x].shieldindefiniteCount;
        shieldindefiniteTwiceCount = levelData.LevelManagers[x].shieldindefiniteTwiceCount;

        indefiniteCount = levelData.LevelManagers[x].indefiniteCount;
        indefiniteTwiceCount = levelData.LevelManagers[x].indefiniteTwiceCount;
        indefiniteshieldCount = levelData.LevelManagers[x].indefiniteshieldCount;
        indefiniteshieldTwiceCount =  levelData.LevelManagers[x].indefiniteshieldTwiceCount;

        hideAndSeekCounter = levelData.LevelManagers[x].hideAndSeekCounter;
        moveSpoonCount = levelData.LevelManagers[x].moveSpoonCount;

    }





}


