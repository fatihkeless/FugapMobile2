using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Player : MonoBehaviour
{

    [SerializeField] protected GameObject ballPrefab;

    protected int index;

    [SerializeField] protected Transform spawnPos;



    [SerializeField] protected Material currentMaterial;



    [SerializeField] protected float time;
    [SerializeField] protected float timer;
    [SerializeField] protected GameObject ball;
    [SerializeField] protected bool timerBool;

    [SerializeField] protected GameObject weapon;
    [SerializeField] protected List<GameObject> WeaponList = new List<GameObject>();
    protected int currentWeaponIndex;
    internal int CurrentWeaponIndex { get => currentWeaponIndex; }

    [SerializeField] protected GameObject character;
    [SerializeField] protected List<GameObject> CharacterList = new List<GameObject>();
    protected int currentCharacterIndex;   



    [SerializeField] protected Joystick _joystick;
    
    float horizontal;
    float vertical;
    
    [SerializeField] protected AudioClip click;

    GameManager _gameManager;
    PauseManager PauseManager;

    public ProjectileThrow projectileThrow;

    public LineRenderer _lineRenderer;

    protected Wheel wheelGame;
    private float rotSpeed;
    private SoundManager _soundManager;

    bool soundActive;

    protected AudioSource joystickSound;

    // Sabit değerleri const olarak tanımlayalım
    private const float MIN_Y_ANGLE = 341f;
    private const float MAX_Y_ANGLE = 19f;
    private const float MIN_X_ANGLE = 341f;
    private const float MAX_X_ANGLE = 351f;

    // Start is called before the first frame update

    private void Awake()
    {
        soundActive = false;
        rotSpeed = 50f;
        _soundManager = GameObject.FindGameObjectWithTag("SoundManager").GetComponent<SoundManager>();
        _gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        PauseManager = GameObject.FindGameObjectWithTag("PauseManager").GetComponent<PauseManager>();
        joystickSound = GameObject.FindGameObjectWithTag("JoystickAudio").GetComponent<AudioSource>();
        wheelGame = GameObject.FindGameObjectWithTag("Wheel").GetComponent<Wheel>();
        currentWeaponIndex = PlayerPrefs.GetInt("CurrentWeaponIndex");
        currentCharacterIndex = PlayerPrefs.GetInt("CurrentCharacterIndex");
        weapon = WeaponList[currentWeaponIndex];
        character = CharacterList[currentCharacterIndex];

        spawnWeapon(WeaponList, currentWeaponIndex);
        spawnCharacter(CharacterList, currentCharacterIndex);
        

        projectileThrow = weapon.GetComponent<ProjectileThrow>();
        _lineRenderer = weapon.GetComponent<LineRenderer>();

    }

    void Start()
    {
        index = 0;
        spawnPos = weapon.GetComponent<Weapon>().SpawnPos.transform;
        spawn();
    }

    // Update is called once per frame
    void Update()
    {
        
        

        


        if (_gameManager.GameStage != GameStage.Win || _gameManager.GameStage != GameStage.Fail)
        {

            weaponMove();

            if(_gameManager.listCount() != 0)
            {
                index = index % _gameManager.listCount();
            }

            

            if (timerBool)
            {
                time += Time.deltaTime;
                if (time >= timer)
                {
                    spawn();
                    time = 0;
                }
            }

           
           
        }
        

        

       

    }

   

    private void LateUpdate()
    {
        weaponRotControl();

    }


    #region controller


    private void weaponMove()
    {
        // Joystick değerlerini tek seferde alalım
        Vector2 joystickInput = new Vector2(_joystick.Horizontal, -_joystick.Vertical);
        Vector3 newInput = new Vector3(joystickInput.y, joystickInput.x, 0);

        // Silah rotasyonunu güncelle
        weapon.transform.localEulerAngles += newInput * rotSpeed * Time.deltaTime;

        // Joystick aktif/pasif durumunu kontrol et
        bool isJoystickActive = joystickInput.sqrMagnitude > 0;
        _lineRenderer.enabled = isJoystickActive;
        joystickSound.mute = !isJoystickActive;
    }

    private void weaponRotControl()
    {
        Vector3 eulerAngles = weapon.transform.eulerAngles;

        // Y açısını kontrol et
        eulerAngles.y = eulerAngles.y > 339 
            ? Mathf.Clamp(eulerAngles.y, MIN_Y_ANGLE, 360)
            : Mathf.Clamp(eulerAngles.y, 0, MAX_Y_ANGLE);

        // X açısını kontrol et
        eulerAngles.x = Mathf.Clamp(eulerAngles.x, MIN_X_ANGLE, MAX_X_ANGLE);

        weapon.transform.eulerAngles = eulerAngles;
    }


    private void addForce(GameObject obj)
    {
        float newX = new float();
        float newY = new float();

        if (20 > weapon.transform.eulerAngles.y && weapon.transform.eulerAngles.y >= 0)
        {
            newX = (weapon.transform.localEulerAngles.y / 4.5f);
        }
        else
        {
            newX = -(360 - weapon.transform.eulerAngles.y) / 4.5f;


        }



        if (20 >weapon.transform.eulerAngles.x && weapon.transform.eulerAngles.x >= 0)
        {
             newY = -(weapon.transform.localEulerAngles.x / 10);
        }
         else 
        {
            newY =  (360 - weapon.transform.eulerAngles.x) / 10;
            

        }

        weapon.GetComponent<Weapon>().fireAnim();
        weapon.GetComponent<Weapon>().smokeParticle();
        character.GetComponent<Character>().fireAnim();

        obj.GetComponent<BallStateManager>().BallRb.isKinematic = false;
        if(wheelGame.Season == Season.kis)
        {
            obj.GetComponent<BallStateManager>().BallRb.AddForce(newX, 6.85f + newY, 12, ForceMode.Impulse);
        }
        else if(wheelGame.Season == Season.yaz)
        {
            obj.GetComponent<BallStateManager>().BallRb.AddForce(newX, 5 + newY, 10, ForceMode.Impulse);
        }
        else
        {
            obj.GetComponent<BallStateManager>().BallRb.AddForce(newX, 5.2f + newY, 7f, ForceMode.Impulse);
        }
       
        ball.transform.parent = null;
        ball = null;
        timerBool = true;
        Destroy(obj, 5f);
    }

    private void Fire()
    {
        if (ball != null)
        {
            if (ball.GetComponent<BallStateManager>().fireAble)
            {
                ball.GetComponent<BallStateManager>().fire = true;
                addForce(ball);
                _soundManager.getFireClip();

            }

        }
    }


    #endregion

    #region matSwap

    // fast ball yok slow var sadecee
    protected void fastBallMatSwap(Material mat)
    {
        ball.GetComponent<Renderer>().material = mat;
        ball.GetComponent<BallStateManager>().SwitchState(ball.GetComponent<BallStateManager>().FastBall);

    }

    public void FastBallMatSwap(Material mat)
    {
        if (ball.GetComponent<BallStateManager>().fireAble)
            fastBallMatSwap(mat);
    }

    protected void slowBallMatSwap(Material mat)
    {
        ball.GetComponent<Renderer>().material = mat;
        ball.GetComponent<BallStateManager>().SwitchState(ball.GetComponent<BallStateManager>().SlowBall);
        Fire();

    }

    public void SlowBallMatSwap(Material mat)
    {
        if (ball.GetComponent<BallStateManager>().fireAble)
            slowBallMatSwap(mat);
    }


    protected void timerBallSwap(Material mat)
    {
        ball.GetComponent<Renderer>().material = mat;
        
        ball.GetComponent<BallStateManager>().SwitchState(ball.GetComponent<BallStateManager>().TimerBallState);
        Fire();

    }

    public void TimerBallSwap(Material mat)
    {
        if(ball.GetComponent<BallStateManager>().fireAble)
            timerBallSwap(mat);
    }


    protected void normalBallSwap(Material mat)
    {
        ball.GetComponent<Renderer>().material = mat;
        currentMaterial = mat;
        ball.GetComponent<BallStateManager>().SwitchState(ball.GetComponent<BallStateManager>().NormalBall);
        Fire();

    }

    public void NormalBallSwap(Material mat)
    {
        if (ball.GetComponent<BallStateManager>().fireAble && ball.gameObject != null)
            normalBallSwap(mat);
    }


    protected void allBallAllBallSwap(Material mat)
    {
        ball.GetComponent<Renderer>().material = mat;
        ball.GetComponent<BallStateManager>().SwitchState(ball.GetComponent<BallStateManager>().AllBallState);
        Fire();
    }

    public void AllBallBallSwap(Material mat)
    {
        if (ball.GetComponent<BallStateManager>().fireAble)
            allBallAllBallSwap(mat);
    }



    protected void allOtherBallAllBallSwap(Material mat)
    {
        
        ball.GetComponent<Renderer>().material = mat;
        ball.GetComponent<BallStateManager>().SwitchState(ball.GetComponent<BallStateManager>().AllOtherballState);
        Fire();
    }

    public void AllOtherBallAllBallSwap(Material mat)
    {
        if (ball.GetComponent<BallStateManager>().fireAble)
            allOtherBallAllBallSwap(mat);
    }

    protected void indefineteBallSwap(Material mat)
    {
        ball.GetComponent<Renderer>().material = mat;
        ball.GetComponent<BallStateManager>().SwitchState(ball.GetComponent<BallStateManager>().IndefineteState);
        Fire();
    }
    public void IndefineteBallSwap(Material mat)
    {
        if (ball.GetComponent<BallStateManager>().fireAble)
            indefineteBallSwap(mat);
    }



    protected void halfBallSwap(Material mat)
    {
        ball.GetComponent<Renderer>().material = mat;
        ball.GetComponent<BallStateManager>().SwitchState(ball.GetComponent<BallStateManager>().HalfBall);
        Fire();
    }
    public void HalfBallSwap(Material mat)
    {
        if (ball.GetComponent<BallStateManager>().fireAble)
            halfBallSwap(mat);
    }

    #endregion


    #region spawnMethods

    private void spawnCharacter(List<GameObject> _objList,int _index)
    {
        GameObject newCh = Instantiate(_objList[_index], transform.position, Quaternion.identity);
        newCh.transform.parent = transform;
        newCh.transform.name = _objList[_index].transform.name;
        character = newCh;
        character.transform.parent = weapon.transform;
        character.GetComponent<Character>()._Weapon = weapon.GetComponent<Weapon>();
    }

    private void spawnWeapon(List<GameObject> _objList, int _index)
    {
        GameObject newWp = Instantiate(_objList[_index], transform.position, Quaternion.identity);
        newWp.transform.name = "Weapon " + (_index + 1).ToString();
        newWp.transform.parent = transform;
        weapon = newWp;
    }

    private void spawn()
    {
        timerBool = false;
        var newList = _gameManager.GetList();
        
        GameObject newBall = Instantiate(ballPrefab, spawnPos.position, Quaternion.identity);
        newBall.GetComponent<Renderer>().material = currentMaterial;
        newBall.transform.parent = spawnPos.parent;
        
        projectileThrow.objectToThrow = newBall.GetComponent<Rigidbody>();
        ball = newBall;
        index++;



    }

    
    #endregion

}
