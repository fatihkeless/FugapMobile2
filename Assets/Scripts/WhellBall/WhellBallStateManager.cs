using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class WhellBallStateManager : MonoBehaviour
{

    WhellBallBaseState currentState;

    internal WhellBallBaseState CurrentState { get => currentState; }

    protected WhellBallBaseState oldState;

   [SerializeField] internal WhellBallBaseState OldState { get => oldState; set => oldState = value; }

    protected Wheel _wheel;

    internal Wheel Wheel { get => _wheel; }

    protected WhellBallNormalState _normalState = new WhellBallNormalState();
    internal WhellBallNormalState NormalState{get => _normalState; }

    protected WhellBallSupriseState _supriseState = new WhellBallSupriseState();
    internal WhellBallSupriseState SupriseState{ get =>  _supriseState; }

    protected WhellBallShieldState _shieldState = new WhellBallShieldState();
    internal WhellBallShieldState ShieldState { get =>  _shieldState; }

    protected WhellBallSecondState _secondState = new WhellBallSecondState();

    internal WhellBallSecondState SecondState { get => _secondState; }

    protected WhellBallIndefiniteState _indefiniteState = new WhellBallIndefiniteState();

    internal WhellBallIndefiniteState IndefiniteState { get => _indefiniteState; }

    protected WhellBallTokenState _whellBallTokenState = new WhellBallTokenState();

    internal WhellBallTokenState WhellBallTokenState { get => _whellBallTokenState; }

    protected WhellBallTokenGiftState _whellBallTokenGiftState = new WhellBallTokenGiftState();

    internal WhellBallTokenGiftState WhellBallTokenGiftState { get => _whellBallTokenGiftState; }


    protected WhellBallGiftState _whellBallGiftState = new WhellBallGiftState();

    internal WhellBallGiftState WhellBallGiftState { get => _whellBallGiftState; }




    protected GameObject _objArm;
    internal GameObject ObjArm { get =>  _objArm; }

    [SerializeField] protected GameObject _shield;
    internal GameObject Shield { get => _shield; } 


   [SerializeField] protected Color _endColor;
    internal Color EndColor { get => _endColor;  set => _endColor = value; }

    protected Color _oldColor;
    public Color OldColor { get => _oldColor; set => _oldColor = value;  }

    [SerializeField] protected Material _oldMaterial;
    internal Material OldMaterial { get => _oldMaterial;  set => _oldMaterial = value; }

    [SerializeField] protected Material _firstMaterial;
    internal Material FirstMaterial { get => _firstMaterial; set => _firstMaterial = value; }

    public Color materialFirstColor;


    [SerializeField]  protected Material _tokenMaterial;



    internal Material TokenMaterial { get => _tokenMaterial; }

    [SerializeField] protected Material _giftMaterial;

    internal Material GiftMaterial { get => _giftMaterial; }



    protected Spoon _newSpoon;
    internal Spoon NewSpoon { get => _newSpoon; }

    protected GameManager _gameManager;
    internal SoundManager _soundManager;

    internal GameManager GameManager { get => _gameManager; }

    [SerializeField]protected Color firstColor;
    internal Color FirstColor { get => firstColor; }

   [SerializeField] protected GameObject fireWorkParticle;

    internal GameObject FireWorkParicle { get => fireWorkParticle; }

    [SerializeField] protected GameObject hitParticle;

    internal GameObject HitParicle { get => hitParticle; }

    [SerializeField] protected GameObject hitPurpleParticle;

    internal GameObject HitPurpleParticle { get => hitPurpleParticle; }

    private void Awake()
    {
        _gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        _soundManager = GameObject.FindGameObjectWithTag("SoundManager").GetComponent<SoundManager>();
        


    }

    // Start is called before the first frame update
    void Start()
    {
        
        _wheel = GetComponentInParent<Wheel>();
        _newSpoon = transform.GetComponentInParent<Spoon>();
        if(_wheel.Season == Season.yaz)
        {
            _objArm = transform.parent.transform.parent.gameObject;
            EndColor = _objArm.GetComponent<Renderer>().material.GetColor("_Color");
        }

        else if(_wheel.Season == Season.sonbahar)
        {
            _objArm = transform.parent.transform.parent.gameObject.transform.GetChild(0).gameObject;
            EndColor = _objArm.GetComponent<Renderer>().material.GetColor("_Color");
        }
        else if (_wheel.Season == Season.kis)
        {
            _objArm = transform.parent.transform.parent.gameObject;
            EndColor = _objArm.GetComponent<Renderer>().material.GetColor("_Color");
        }


        _shield = transform.GetChild(0).gameObject;

        if(transform.name == "Suprise")
        {
            currentState = _supriseState;

        }
        else if (transform.name.Substring(0, 6) == "Shield")
        {
            currentState = _shieldState;


        }
        else if (transform.name.Substring(0, 6) == "indefi")
        {
            
            currentState = _indefiniteState;

            Debug.Log(currentState);
        }
        else
        {
            currentState = _normalState;

        }

        currentState.EnterState(this);

        if (currentState != _indefiniteState)
        {
            firstColor = new Color(GetComponent<Renderer>().material.color.r, GetComponent<Renderer>().material.color.g, GetComponent<Renderer>().material.color.b, 1.0f);
        }
        

        



    }

    // Update is called once per frame
    void Update()
    {
        currentState.UpdateState(this);
        if(_endColor != null && _objArm != null)
        {

            Color newColor = Color.Lerp(ObjArm.GetComponent<Renderer>().material.color, EndColor, 0.05f);
            _objArm.GetComponent<Renderer>().material.SetColor("_Color", newColor);
        }
    }

    internal void SwitchState(WhellBallBaseState whellBall)
    {

        currentState = whellBall;
        whellBall.EnterState(this);

    }


    internal void destroyObj(GameObject obj)
    {
           
        Rigidbody rbObj = obj.GetComponent<Rigidbody>();
        rbObj.isKinematic = true;
        rbObj.velocity = Vector3.zero;
        Destroy(obj);


    }

    

    private void OnCollisionEnter(Collision collision)
    {
        currentState.OnCollisionEnter(this, collision);
        
    }
   
    
    
   internal void particleInstall(GameObject particle, float size)
    {
        GameObject newParticleObj  = (GameObject)Instantiate(particle, transform.position, Quaternion.identity);
        newParticleObj.transform.parent = transform;
        ParticleSystem newparticle = newParticleObj.GetComponent<ParticleSystem>();
        newparticle.Play();
        newParticleObj.transform.localPosition = Vector3.zero;
        newParticleObj.transform.localScale = Vector3.one  * size;
        Destroy(newParticleObj, 2);


    }





}
