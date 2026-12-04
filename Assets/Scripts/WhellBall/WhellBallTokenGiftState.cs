using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhellBallTokenGiftState : WhellBallBaseState
{


    float time = 5;
    bool shoot;
    public override void EnterState(WhellBallStateManager whellBall)
    {
        shoot = true;
        time = 0;
        whellBall.gameObject.GetComponent<Renderer>().material = whellBall.GetComponentInParent<Wheel>().indefiniteMat;
        Debug.Log("tokenGýftGýrdi");
        

        if(whellBall.Shield.activeSelf == true)
        {
            whellBall.Shield.SetActive(false);
        }
    }

    public override void OnCollisionEnter(WhellBallStateManager whellBall, Collision other)
    {
        // token topu sadece normal toplarlar vuruluyor çarktaki herhangi bir topu event ile deðiþtireceðiz
        // sadece normal top ile vurulacak
        // token ve hediye top verilecek

        if (whellBall.NewSpoon.CanShot)
        {
            BallStateManager ballState = other.gameObject.GetComponent<BallStateManager>();

            if ( ballState.CurrentBallState == ballState.NormalBall)
            {
                
                if (!whellBall.NewSpoon.Active)
                {
                    whellBall._soundManager.getBallCollectClip();
                    whellBall.gameObject.GetComponent<Renderer>().material = whellBall.OldMaterial;  
                    whellBall.GetComponent<Renderer>().material.color = other.gameObject.GetComponent<Renderer>().material.color;
                    whellBall.EndColor = other.gameObject.GetComponent<Renderer>().material.color;
                    whellBall.NewSpoon.Active = true;
                    whellBall.GameManager.removeBall(whellBall.gameObject);
                    whellBall.GameManager.gameControl();
                    whellBall.GameManager.Score += 1;
                    whellBall.destroyObj(other.gameObject);

                    // burada belirli bir zamanda oluþacak token topu vurulduðu benim,
                }


            }
        }
    }

    public override void UpdateState(WhellBallStateManager whellBall)
    {
        if (shoot)
        {
            if (time > 0)
            {
                time -= Time.deltaTime;
            }
            if (time <= 0)
            {
                whellBall.SwitchState(whellBall.OldState);
                if (whellBall.OldState != whellBall.IndefiniteState)
                {
                    Debug.Log("null");
                    
                }
                else if(whellBall.OldState == whellBall.ShieldState)
                {
                    Debug.Log("null");
                }
                else
                {
                    whellBall.gameObject.GetComponent<MeshRenderer>().material.color = whellBall.OldColor;

                    whellBall.gameObject.GetComponent<Renderer>().material = whellBall.OldMaterial;
                }

            }
        }

    }

    
}
