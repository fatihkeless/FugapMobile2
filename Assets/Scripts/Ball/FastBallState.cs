using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FastBallState : BallBaseState
{
    public override void EnterState(BallStateManager ball)
    {
        Debug.Log("ball");
    }

    public override void OnCollisionEnter(BallStateManager ball, Collision collision)
    {
        if(collision.gameObject.CompareTag("WheelObj") || collision.gameObject.CompareTag("Ball"))
        {
            ball.Wheel.WheelState = WheelState.fast;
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
