using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllBallState : BallBaseState
{
    public override void EnterState(BallStateManager ball)
    {
        ball.count = ball.GameManager.AllBallSwapCount;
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
                ball.GameManager.AllBallSwapCount += 1;
                ball.fire = false;
            }
        }
    }

    
}
