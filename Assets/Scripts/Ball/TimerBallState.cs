using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimerBallState : BallBaseState
{
    public override void EnterState(BallStateManager ball)
    {

    }

    public override void OnCollisionEnter(BallStateManager ball, Collision collision)
    {
        if (collision.gameObject.CompareTag("WheelObj") || collision.gameObject.CompareTag("Ball"))
        {
            // zamaný artýrýcaðýz
            ball.PauseManager.TimeUp(20);
            

        }
        if (collision.gameObject.CompareTag("WheelObj"))
        {
            ball.DestroyBall(ball.gameObject);
        }
    }

    public override void UpdateState(BallStateManager ball)
    {

    }

}
