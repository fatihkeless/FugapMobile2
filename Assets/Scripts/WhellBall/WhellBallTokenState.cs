using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhellBallTokenState : WhellBallBaseState
{
    private float timer;
    private bool isActive;

    public override void EnterState(WhellBallStateManager whellBall)
    {
        if (whellBall == null) return;

        InitializeState(whellBall);
    }

    private void InitializeState(WhellBallStateManager whellBall)
    {
        isActive = true;
        timer = DEFAULT_TIMER_DURATION;

        // Material ayarları
        var renderer = whellBall.gameObject.GetComponent<Renderer>();
        if (renderer != null && whellBall.TokenMaterial != null)
        {
            renderer.material = whellBall.TokenMaterial;
        }

        // Shield kontrolü
        if (whellBall.Shield != null && whellBall.Shield.activeSelf)
        {
            whellBall.Shield.SetActive(false);
        }
    }

    public override void OnCollisionEnter(WhellBallStateManager whellBall, Collision other)
    {
        if (!HandleBasicCollisionChecks(whellBall, other) || !isActive) return;

        BallStateManager ballState = other.gameObject.GetComponent<BallStateManager>();
        
        if (ballState.CurrentBallState == ballState.IndefineteState)
        {
            HandleIndefiniteCollision(whellBall, other);
        }
    }

    private void HandleIndefiniteCollision(WhellBallStateManager whellBall, Collision other)
    {
        // Efektler
        SpawnParticleEffect(whellBall, whellBall.HitPurpleParticle, 1);
        whellBall._soundManager.getBallCollectClip();

        // Material güncelleme
        UpdateMaterialProperties(whellBall);

        // Oyun durumu güncelleme
        UpdateGameState(whellBall);

        // Top yok etme
        DestroyBall(whellBall, other.gameObject);
        
        isActive = false;
    }

    private void UpdateMaterialProperties(WhellBallStateManager whellBall)
    {
        if (whellBall.OldMaterial != null)
        {
            UpdateMaterialColor(whellBall.OldMaterial, whellBall.OldMaterial.color, 1.0f);
            var renderer = whellBall.gameObject.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material = whellBall.OldMaterial;
            }
        }
    }

    private void UpdateGameState(WhellBallStateManager whellBall)
    {
        whellBall.GameManager.removeBall(whellBall.gameObject);
        whellBall.GameManager.gameControl();
        whellBall.NewSpoon.Active = true;
        whellBall.GameManager.Token += 1;
        ResetGameCounters(whellBall);
        whellBall.GameManager.textUpdate();
        whellBall.Wheel.newMeshOpen();
    }

    private void ResetGameCounters(WhellBallStateManager whellBall)
    {
        whellBall.GameManager.IndefineteBallSwapCount = 0;
        whellBall.GameManager.SlowBallCount = 0;
        whellBall.GameManager.HalfBallCount = 0;
    }

    public override void UpdateState(WhellBallStateManager whellBall)
    {
        if (!isActive) return;

        HandleTimer(whellBall);
    }

    private void HandleTimer(WhellBallStateManager whellBall)
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        else
        {
            RevertToOriginalState(whellBall);
        }
    }

    private void RevertToOriginalState(WhellBallStateManager whellBall)
    {
        whellBall.SwitchState(whellBall.OldState);

        if (whellBall.OldState != whellBall.IndefiniteState && 
            whellBall.OldState != whellBall.ShieldState)
        {
            var renderer = whellBall.gameObject.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material = whellBall.OldMaterial;
                UpdateMaterialColor(
                    renderer.material,
                    whellBall.OldMaterial.color,
                    0.5f
                );
            }
        }
    }
}
