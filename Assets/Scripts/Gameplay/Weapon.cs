using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{

    [SerializeField] protected GameObject spawnPos;

    internal GameObject SpawnPos { get => spawnPos; }

    protected ParticleSystem smoke;

    internal ParticleSystem Smoke { get => smoke; }

    protected Animator animWeapon;

    [SerializeField] GameObject soldier;

    public string weaponName;
    

    [SerializeField] internal GameObject leftCube;
    [SerializeField] internal GameObject rightCube;


    protected Wheel wheelGame;


    private void Awake()
    {
        wheelGame = GameObject.FindGameObjectWithTag("Wheel").GetComponent<Wheel>();
        spawnPos = transform.GetChild(0).gameObject;
        smoke = spawnPos.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>();
        animWeapon = GetComponent<Animator>();
        


    }

    private void Start()
    {
        if (wheelGame.Season == Season.kis)
        {
            if (transform.name == "Weapon 2")
            {
                transform.localPosition = new Vector3(0, 0.207000002f, 0.725000024f);
                transform.localScale = new Vector3(10, 10, 10);
            }
            else if (transform.name == "Weapon 4")
            {
                transform.localPosition = new Vector3(0, 0.107000001f, 0.720000029f);
                transform.localScale = new Vector3(10, 10, 10);
            }
            else if (transform.name == "Weapon 1")
            {
                transform.localPosition = new Vector3(0, 0.135000005f, 0.736000001f);
                transform.localScale = new Vector3(8.18433475f, 8.18433475f, 8.18433475f);
            }
            else if (transform.name == "Weapon 3")
            {
                transform.localPosition = new Vector3(0, -0.063000001f, 0.865999997f);
                transform.localScale = new Vector3(6.58368826f, 6.58368826f, 6.58368826f);
            }
        }
        else if (wheelGame.Season == Season.yaz)
        {
            if (transform.name == "Weapon 2")
            {
                transform.localPosition = new Vector3(0, 0.0320000015f, 0.463999987f);
                transform.localScale = new Vector3(5, 5, 5);
            }
            else if (transform.name == "Weapon 4")
            {
                transform.localPosition = new Vector3(0, -0.0149999997f, 0.477999985f);
                transform.localScale = new Vector3(5, 5, 5);
            }
            else if (transform.name == "Weapon 1")
            {
                transform.localPosition = new Vector3(0, 0, 0.49f);
                transform.localScale = new Vector3(4.33937502f, 4.33937502f, 4.33937502f);
            }
            else if (transform.name == "Weapon 3")
            {
                transform.localPosition = new Vector3(0, -0.0560000017f, 0.497000009f);
                transform.localScale = new Vector3(3f, 3f, 3f);
            }
        }
        else if (wheelGame.Season == Season.sonbahar)
        {
            if (transform.name == "Weapon 2")
            {
                transform.localPosition = new Vector3(0, 0, 0.298000097f);
                transform.localScale = new Vector3(5, 5, 5);
            }
            else if (transform.name == "Weapon 4")
            {
                transform.localPosition = new Vector3(0, -0.072f, 0.337f);
                transform.localScale = new Vector3(5, 5, 5);
            }
            else if (transform.name == "Weapon 1")
            {
                transform.localPosition = new Vector3(0, -0.0489999987f, 0.34799999f);
                transform.localScale = new Vector3(4.33937502f, 4.33937502f, 4.33937502f);
            }
            else if (transform.name == "Weapon 3")
            {
                transform.localPosition =new  Vector3(0, -0.047f, 0.334f);
                transform.localScale = new Vector3(2.95492768f, 2.95492768f, 2.95492768f);
            }
        }

        weaponName = transform.name;
    }

    private void Update()
    {

    }
    internal void fireAnim()
    {
        animWeapon.Play("Fire");
    }

    internal void smokeParticle()
    {
        smoke.Play();
    }


}
