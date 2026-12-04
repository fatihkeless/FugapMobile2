using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllOtherBallState : BallBaseState
{
    public override void EnterState(BallStateManager ball)
    {

    }

    public override void OnCollisionEnter(BallStateManager ball, Collision collision)
    {
        if (collision.gameObject.CompareTag("WheelObj"))
        {
            ball.DestroyBall(ball.gameObject);
        }
    }

    public override void UpdateState(BallStateManager ball)
    {

    }



   
}
