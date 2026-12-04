using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    protected Animator characterAnim;

    [SerializeField] protected GameObject leftHand;
    [SerializeField] protected GameObject rightHand;

    [SerializeField] protected Weapon _weapon;

    internal Weapon _Weapon { get => _weapon; set => _weapon = value; }

    protected Vector3 leftOffset;
    protected Vector3 rightOffset;
    protected Wheel wheelGame;

    private void Awake()
    {
        wheelGame = GameObject.FindGameObjectWithTag("Wheel").GetComponent<Wheel>();
        

    }
    private void Start()
    {
        if (GetComponent<Animator>() != null)
        {
            characterAnim = GetComponent<Animator>();
        }

        if (wheelGame.Season == Season.kis)
        {

            if (_weapon.weaponName == "Weapon 1")
            {
                transform.localScale = Vector3.one;
                transform.localPosition = new Vector3(0, 0.0115f, -0.0153999999f);
            }
            else if (_weapon.weaponName == "Weapon 2")
            {
                transform.localScale = new Vector3(0.818433464f, 0.818433464f, 0.818433464f);
                transform.localPosition = new Vector3(0, 0.00224613328f, -0.0139079113f);
            }
            else if (_weapon.weaponName == "Weapon 3")
            {
                transform.localScale = new Vector3(1.24312305f, 1.24312294f, 1.24312294f);
                transform.localPosition = new Vector3(0, 0.0491603538f, -0.0280228648f);
            }
            else if (_weapon.weaponName == "Weapon 4")
            {
                transform.localScale = new Vector3(0.818433464f, 0.818433404f, 0.818433404f);
                transform.localPosition = new Vector3(0, 0.0115385354f, -0.0101794703f);
            }

            // kýþ içim weapon 1 ve soldier

            
        }
        else if (wheelGame.Season == Season.yaz)
        {
            if(_weapon.weaponName == "Weapon 3")
            {
                transform.localScale = new Vector3(1.46092296f, 1.46092296f, 1.46092296f);
                transform.localPosition = new Vector3(0, -0.01901686f, -0.02502657f);
            }

            else if(_weapon.weaponName == "Weapon 4")
            {
                transform.localScale = new Vector3(0.876553655f, 0.876553714f, 0.876553714f);
                transform.localPosition = new Vector3(-0.000313949597f, -0.02040053f, -0.01409262f);
                
            }
            else if(_weapon.weaponName == "Weapon 2")
            {
                transform.localScale = new Vector3(0.876553714f, 0.876553714f, 0.876553714f);
                transform.localPosition = new Vector3(0, -0.0302f, -0.0145055158f);
            }
            else if(_weapon.weaponName == "Weapon 1")
            {
                transform.localScale = Vector3.one * 1.01f;
                transform.localPosition = new Vector3(0, -0.02587437f, -0.01997819f);
            }


            
        }
        else
        {
            // sonbahar içim weapon 1 ve soldier
            if(_weapon.weaponName == "Weapon 1")
            {
                transform.localScale = Vector3.one;
                transform.localPosition = new Vector3(0, -0.01391703f, -0.03971151f);
            }
            else if (_weapon.weaponName == "Weapon 2")
            {
                transform.localScale = new Vector3(0.86787504f, 0.86787504f, 0.86787504f);
                transform.localPosition = new Vector3(0, -0.009919966f, -0.0282248f);
            }
            else if (_weapon.weaponName == "Weapon 3")
            {
                transform.localScale = new Vector3(1.468522f, 1.468522f, 1.468522f);
                transform.localPosition = new Vector3(0, -0.02261991f, -0.05405785f);
            }
            else if (_weapon.weaponName == "Weapon 4")
            {
                transform.localScale = new Vector3(0.867875f, 0.867875f, 0.867875f);
                transform.localPosition = new Vector3(0, -0.008445103f, -0.03088688f);
            }
            
        }

    }

    private void LateUpdate()
    {
      //  leftHand.transform.position = leftOffset + _weapon.leftCube.transform.position;
      //  rightHand.transform.position = rightOffset + _weapon.rightCube.transform.position;
    }

    internal void fireAnim()
    {
        characterAnim.Play("Fire");
    }


}
