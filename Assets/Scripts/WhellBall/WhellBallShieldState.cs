using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhellBallShieldState : WhellBallBaseState
{
    

    public override void EnterState(WhellBallStateManager whellBall)
    {

        whellBall.GetComponent<Renderer>().material = whellBall.FirstMaterial;
        whellBall.GetComponent<Renderer>().material.color = new Color(whellBall.FirstMaterial.color.r, whellBall.FirstMaterial.color.g, whellBall.FirstMaterial.color.b, 0.5f);
        if (!whellBall.NewSpoon.Active)
        {
            whellBall.Shield.SetActive(true);

        }

    }

    public override void UpdateState(WhellBallStateManager whellBall)
    {

    }

    public override void OnCollisionEnter(WhellBallStateManager whellBall, Collision other)
    {
        if (whellBall.NewSpoon.CanShot)
        {
            BallStateManager ballState = other.gameObject.GetComponent<BallStateManager>();

            if (ballState.CurrentBallState == ballState.IndefineteState)
            {

                if (other.gameObject.CompareTag("Ball"))
                {
                    whellBall._soundManager.getBallCollectClip();
                    Debug.Log("shieldDegdi");
                    other.gameObject.CompareTag("Untagged");
                    other.gameObject.GetComponent<Renderer>().material.name = "ShieldUsedObject";
                    
                    if (whellBall.transform.name == "ShieldTwice")
                    {
                        whellBall.SwitchState(whellBall.SupriseState);
                    }

                    else if (whellBall.transform.name == "Shieldindefinite")
                    {
                        whellBall.SwitchState(whellBall.IndefiniteState);
                    }
                    else if(whellBall.transform.name == "ShieldindefiniteTwice")
                    {
                        whellBall.SwitchState(whellBall.IndefiniteState);
                    }

                    else if (whellBall.transform.name == "Shield")
                    {
                        whellBall.SwitchState(whellBall.NormalState);
                    }

                    else if (whellBall.transform.name == "indefiniteshieldTwice")
                    {
                        whellBall.SwitchState(whellBall.SupriseState);
                    }
                    else if(whellBall.transform.name == "indefiniteshield")
                    {
                        whellBall.SwitchState(whellBall.NormalState);
                    }
                    


                    whellBall.Shield.SetActive(false);
                    whellBall.destroyObj(other.gameObject);

                    whellBall.particleInstall(whellBall.HitParicle, 1);
                }
            }




        }
    }

}
