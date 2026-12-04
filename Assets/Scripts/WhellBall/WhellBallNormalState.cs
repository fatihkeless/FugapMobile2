using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhellBallNormalState : WhellBallBaseState
{
    public override void EnterState(WhellBallStateManager whellBall)
    {
        // Boş implementasyon
    }

    public override void UpdateState(WhellBallStateManager whellBall)
    {
        // Boş implementasyon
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
               ballState.CurrentBallState == ballState.TimerBallState ||
               ballState.CurrentBallState == ballState.HalfBall ||
               ballState.CurrentBallState == ballState.AllBallState ||
               ballState.CurrentBallState == ballState.AllOtherballState;
    }

    private void HandleNormalBallCollision(WhellBallStateManager whellBall, Collision other)
    {
        var renderer = whellBall.GetComponent<Renderer>();
        var otherRenderer = other.gameObject.GetComponent<Renderer>();

        if (renderer == null || otherRenderer == null) return;

        if (CompareColors(renderer.material.color, otherRenderer.material.color) && 
            renderer.material.color.a != 1)
        {
            ProcessSuccessfulCollision(whellBall, other);
        }
    }

    private void HandleSpecialBallCollision(WhellBallStateManager whellBall, Collision other)
    {
        var renderer = whellBall.GetComponent<Renderer>();
        if (renderer == null || renderer.material.color.a == 1) return;

        ProcessSpecialBallCollision(whellBall, other);
    }

    private bool CompareColors(Color color1, Color color2)
    {
        return Mathf.Approximately(color1.r, color2.r) &&
               Mathf.Approximately(color1.g, color2.g) &&
               Mathf.Approximately(color1.b, color2.b);
    }

    private void ProcessSuccessfulCollision(WhellBallStateManager whellBall, Collision other)
    {
        whellBall._soundManager.getBallCollectClip();
        UpdateBallProperties(whellBall, other);
        UpdateGameState(whellBall);
        SpawnParticleEffect(whellBall, whellBall.FireWorkParicle, 4);
        DestroyBall(whellBall, other.gameObject);
    }

    private void ProcessSpecialBallCollision(WhellBallStateManager whellBall, Collision other)
    {
        whellBall._soundManager.getBallCollectClip();
        UpdateBallProperties(whellBall, null, true);
        UpdateGameState(whellBall);
        
        BallStateManager ballState = other.gameObject.GetComponent<BallStateManager>();
        if (ballState.CurrentBallState == ballState.HalfBall)
        {
            whellBall.GameManager.halfBall();
        }

        SpawnParticleEffect(whellBall, whellBall.FireWorkParicle, 4);
        DestroyBall(whellBall, other.gameObject);
    }

    private void UpdateBallProperties(WhellBallStateManager whellBall, Collision other = null, bool useFirstColor = false)
    {
        var renderer = whellBall.GetComponent<Renderer>();
        if (renderer != null)
        {
            Color newColor = useFirstColor ? whellBall.materialFirstColor : other.gameObject.GetComponent<Renderer>().material.color;
            UpdateMaterialColor(renderer.material, newColor);
            whellBall.EndColor = newColor;
        }
    }

    private void UpdateGameState(WhellBallStateManager whellBall)
    {
        whellBall.GameManager.removeBall(whellBall.gameObject);
        whellBall.GameManager.gameControl();
        whellBall.GameManager.Score += 1;
        whellBall.NewSpoon.Active = true;
        whellBall.Wheel.newMeshOpen();
        whellBall.Wheel.speed = 0;
    }
}
