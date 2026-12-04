using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NormalBallState : BallBaseState
{
    public override void EnterState(BallStateManager ball)
    {
        if(ball.gameObject.GetComponent<Renderer>().material.name.Substring(10, 1) == "1")
        {
            ball.count = ball.GameManager.NormalBallCountRed;
        }
        else if (ball.gameObject.GetComponent<Renderer>().material.name.Substring(10, 1) == "3")
        {
            ball.count = ball.GameManager.NormalBallCountGreen;
        }
        else if (ball.gameObject.GetComponent<Renderer>().material.name.Substring(10, 1) == "2")
        {
            ball.count = ball.GameManager.NormalBallCountYellow;
        }

        if (ball.count > 0)
        {
            ball.fireAble = true;
        }
        else
        {
            ball.fireAble = false;
        }


    }

    public override void OnCollisionEnter(BallStateManager ball, Collision collision)
    {
        if (collision.gameObject.CompareTag("Shield"))
        {
            collision.gameObject.SetActive(false);
            ball.Wheel.WheelCanShot();
            ball.Wheel.WheelState = WheelState.normal;
            ball.DestroyBall(ball.gameObject);

        }
        if (collision.gameObject.CompareTag("WheelObj"))
        {
            ball.DestroyBall(ball.gameObject);
        }

    }

    public override void UpdateState(BallStateManager ball)
    {
        if (ball.fireAble)
        {
            if (ball.fire)
            {
                if (ball.gameObject.GetComponent<Renderer>().material.name.Substring(10, 1) == "1")
                {
                    ball.GameManager.NormalBallCountRed += 1;
                }
                else if (ball.gameObject.GetComponent<Renderer>().material.name.Substring(10, 1) == "3")
                {
                    ball.GameManager.NormalBallCountGreen += 1;
                }
                else if (ball.gameObject.GetComponent<Renderer>().material.name.Substring(10, 1) == "2")
                {
                    ball.GameManager.NormalBallCountYellow += 1;
                }
                
                ball.fire = false;
            }
        }
    }

   
}
