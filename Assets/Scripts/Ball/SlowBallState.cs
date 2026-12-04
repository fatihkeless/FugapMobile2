using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlowBallState : BallBaseState
{
    public override void EnterState(BallStateManager ball)
    {
        ball.count = ball.GameManager.SlowBallCount;
        Debug.Log(ball.count);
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
        if (collision.gameObject.CompareTag("WheelObj") || collision.gameObject.CompareTag("Ball"))
        {
            ball.Wheel.WheelState = WheelState.slow;
            ball.DestroyBall(ball.gameObject);

        }
        if (collision.gameObject.CompareTag("WheelObj"))
        {
            ball.Wheel.WheelState = WheelState.slow;
            ball.DestroyBall(ball.gameObject);
        }
    }

    public override void UpdateState(BallStateManager ball)
    {
        if (ball.fireAble)
        {
            if (ball.fire)
            {
                ball.GameManager.SlowBallCount += 1;
                ball.fire = false;
            }
        }
    }

    
}
