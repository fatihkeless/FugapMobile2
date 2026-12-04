using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallStateManager : MonoBehaviour
{

     protected BallBaseState currentBallState;

    internal BallBaseState CurrentBallState { get => currentBallState; }

    protected FastBallState fastBall = new FastBallState();
    internal FastBallState FastBall { get => fastBall; }

    protected SlowBallState slowBall = new SlowBallState();
    
    internal SlowBallState SlowBall { get => slowBall; }

    protected HalfBallState halfBall = new HalfBallState();

    internal HalfBallState HalfBall { get => halfBall; }

    protected NormalBallState normalBall = new NormalBallState();

    internal NormalBallState NormalBall { get => normalBall; }

    protected AllBallState allBallState = new AllBallState();

    internal AllBallState AllBallState { get => allBallState; }


    protected AllOtherBallState allOtherballState = new AllOtherBallState();

    internal AllOtherBallState AllOtherballState { get => allOtherballState; }

    protected TimerBallState timerBallState = new TimerBallState();

    internal TimerBallState TimerBallState { get => timerBallState; }

    protected IndefineteState indefineteState = new IndefineteState();

    internal IndefineteState IndefineteState { get => indefineteState; }




    [SerializeField] protected Rigidbody _ballRb;
    internal Rigidbody BallRb { get => _ballRb; }

    [SerializeField] protected Wheel _wheel;

    internal Wheel Wheel { get => _wheel; }

    protected PauseManager _pauseManager;

    protected GameManager _gameManager;

    internal GameManager GameManager { get => _gameManager; }

    internal int count;

    protected Player _player;

    internal bool fireAble;

    internal bool fire;

    internal PauseManager PauseManager { get => _pauseManager; }

    public Vector3 newScale;
    public Vector3 lossyScale;



    public Material matNew;

    private void Awake()
    {
        fire = false;
        _ballRb = GetComponent<Rigidbody>();

        if (_wheel == null)
            _wheel = GameObject.FindGameObjectWithTag("Wheel")?.GetComponent<Wheel>();

        if (_player == null)
            _player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<Player>();

        if (_pauseManager == null)
            _pauseManager = GameObject.FindGameObjectWithTag("PauseManager")?.GetComponent<PauseManager>();

        if (_gameManager == null)
            _gameManager = GameObject.FindGameObjectWithTag("GameManager")?.GetComponent<GameManager>();



    }





    // Start is called before the first frame update
    void Start()
    {

        currentBallState = normalBall;

        currentBallState.EnterState(this);

        AdjustScaleBasedOnSeason();

    }

    private void AdjustScaleBasedOnSeason()
    {
        if (_wheel.Season == Season.kis)
        {


            if (_player.CurrentWeaponIndex == 2)
            {
                transform.localScale = new Vector3(0.05445f, 0.05445f, 0.05445f);
            }
            else
            {
                transform.localScale = new Vector3(0.0363f, 0.0363f, 0.0363f);
            }

        }
        else if (_wheel.Season == Season.yaz)
        {
            if (_player.CurrentWeaponIndex == 2)
            {
                transform.localScale = new Vector3(0.05f, 0.05f, 0.045f);
            }
            else
            {
                transform.localScale = new Vector3(0.03f, 0.03f, 0.03f);
            }

        }
        else if (_wheel.Season == Season.sonbahar)
        {
            if (_player.CurrentWeaponIndex == 2)
            {
                transform.localScale = new Vector3(0.06f, 0.06f, 0.06f);
            }
            else
            {
                transform.localScale = new Vector3(0.0400000024f, 0.0400000024f, 0.0400000024f);
            }

        }
    }

    // Update is called once per frame
    void Update()
    {
        currentBallState.UpdateState(this);
        lossyScale = transform.lossyScale;
        newScale = transform.lossyScale;
    }


    private void OnCollisionEnter(Collision collision)
    {
        currentBallState.OnCollisionEnter(this, collision);

    }


    internal void SwitchState(BallBaseState ball)
    {

        currentBallState = ball;
        ball.EnterState(this);

    }

    internal void DestroyBall(GameObject obj)
    {
        Destroy(obj);
    }

    /* zemin 1
     * Vector3(0.0280000009,-1.88800001,-2.14899993)
     * Vector3(0,180,0)
     * Vector3(32.3233871,27.9275112,32.3233871)
     * zemin 2
     * Vector3(0.0467999987,-1.14709997,1.01999998)
     * Quaternion(0,1,0,0)
     * Vector3(34.7431221,49.3202171,30.1124992)
     */
}
