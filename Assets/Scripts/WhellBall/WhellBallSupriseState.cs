using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhellBallSupriseState : WhellBallBaseState
{
    private float timer;
    private float scaleTimer = SCALE_TIMER_DURATION;
    private Vector3 localScale;
    private bool scaleDown;

    public override void EnterState(WhellBallStateManager whellBall)
    {
        if (whellBall == null) return;

        InitializeState(whellBall);
    }

    private void InitializeState(WhellBallStateManager whellBall)
    {
        localScale = whellBall.transform.localScale;
        scaleDown = false;
        timer = 0;
    }

    public override void UpdateState(WhellBallStateManager whellBall)
    {
        if (!scaleDown) return;

        HandleScaling(whellBall);
    }

    private void HandleScaling(WhellBallStateManager whellBall)
    {
        timer += Time.deltaTime;
        
        if (timer >= scaleTimer)
        {
            if (whellBall.transform.localScale.x >= 0)
            {
                whellBall.transform.localScale -= localScale * Time.deltaTime * 4f;
            }
            else
            {
                whellBall.SwitchState(whellBall.SecondState);
            }
        }
    }

    public override void OnCollisionEnter(WhellBallStateManager whellBall, Collision other)
    {
        if (!HandleBasicCollisionChecks(whellBall, other)) return;

        BallStateManager ballState = other.gameObject.GetComponent<BallStateManager>();
        
        if (ballState.CurrentBallState == ballState.NormalBall)
        {
            HandleNormalBallCollision(whellBall, other);
        }
        else if (IsSpecialBallState(ballState))
        {
            HandleSpecialBallCollision(whellBall, other);
        }
    }

    private bool IsSpecialBallState(BallStateManager ballState)
    {
        return ballState.CurrentBallState == ballState.FastBall || 
               ballState.CurrentBallState == ballState.SlowBall ||
               ballState.CurrentBallState == ballState.AllBallState ||
               ballState.CurrentBallState == ballState.AllOtherballState;
    }

    private void HandleNormalBallCollision(WhellBallStateManager whellBall, Collision other)
    {
        if (!CompareColors(whellBall, other)) return;

        var renderer = whellBall.GetComponent<Renderer>();
        if (renderer != null && renderer.material.color.a != 1)
        {
            ProcessNormalCollision(whellBall, other);
        }
    }

    private bool CompareColors(WhellBallStateManager whellBall, Collision other)
    {
        Color color1 = whellBall.gameObject.GetComponent<Renderer>().material.color;
        Color color2 = other.gameObject.GetComponent<Renderer>().material.color;

        return Mathf.Approximately(color1.r, color2.r) &&
               Mathf.Approximately(color1.g, color2.g) &&
               Mathf.Approximately(color1.b, color2.b);
    }

    private void ProcessNormalCollision(WhellBallStateManager whellBall, Collision other)
    {
        whellBall._soundManager.getBallCollectClip();
        UpdateBallProperties(whellBall, other);
        scaleDown = true;
        SpawnParticleEffect(whellBall, whellBall.FireWorkParicle, 4);
        UpdateGameState(whellBall);
        DestroyBall(whellBall, other.gameObject);
    }

    private void HandleSpecialBallCollision(WhellBallStateManager whellBall, Collision other)
    {
        var renderer = whellBall.GetComponent<Renderer>();
        if (renderer != null && renderer.material.color.a != 1)
        {
            ProcessSpecialCollision(whellBall, other);
        }
    }

    private void UpdateBallProperties(WhellBallStateManager whellBall, Collision other)
    {
        var renderer = whellBall.GetComponent<Renderer>();
        if (renderer != null)
        {
            UpdateMaterialColor(renderer.material, other.gameObject.GetComponent<Renderer>().material.color);
            whellBall.EndColor = other.gameObject.GetComponent<Renderer>().material.color;
        }
    }

    private void UpdateGameState(WhellBallStateManager whellBall)
    {
        whellBall.GameManager.gameControl();
        whellBall.GameManager.Score += 1;
        whellBall.Wheel.newMeshOpen();
        whellBall.Wheel.speed = 0;
    }

    private void ProcessSpecialCollision(WhellBallStateManager whellBall, Collision other)
    {
        whellBall._soundManager.getBallCollectClip();
        UpdateMaterialColor(whellBall.GetComponent<Renderer>().material, whellBall.FirstColor);
        whellBall.EndColor = whellBall.FirstColor;
        whellBall.Wheel.speed = 0;
        SpawnParticleEffect(whellBall, whellBall.FireWorkParicle, 4);
        whellBall.GameManager.removeBall(whellBall.gameObject);
        UpdateGameState(whellBall);
        DestroyBall(whellBall, other.gameObject);
        whellBall.NewSpoon.Active = true;
    }
}
