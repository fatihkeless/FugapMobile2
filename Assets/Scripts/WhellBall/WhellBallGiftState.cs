using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhellBallGiftState : WhellBallBaseState
{
    private float timer;
    private bool isActive;

    public override void EnterState(WhellBallStateManager whellBall)
    {
        if (whellBall == null) return;

        timer = DEFAULT_TIMER_DURATION;
        isActive = true;

        // Material ayarları
        var renderer = whellBall.gameObject.GetComponent<Renderer>();
       

        // Shield kontrolü
        if (whellBall.Shield != null && whellBall.Shield.activeSelf)
        {
            whellBall.Shield.SetActive(false);
        }
    }

    public override void OnCollisionEnter(WhellBallStateManager whellBall, Collision other)
    {
        if (!HandleBasicCollisionChecks(whellBall, other)) return;

        BallStateManager ballState = other.gameObject.GetComponent<BallStateManager>();
        
        if (ballState.CurrentBallState == ballState.NormalBall && isActive)
        {
            HandleNormalBallCollision(whellBall, other);
        }
    }

    private void HandleNormalBallCollision(WhellBallStateManager whellBall, Collision other)
    {
        // Ses ve efekt
        whellBall._soundManager.getBallCollectClip();
        SpawnParticleEffect(whellBall, whellBall.HitPurpleParticle, 1);

        // Material ve renk güncelleme
        var renderer = whellBall.gameObject.GetComponent<Renderer>();
        var otherRenderer = other.gameObject.GetComponent<Renderer>();
        if (renderer != null && otherRenderer != null)
        {
            renderer.material = otherRenderer.material;
            UpdateMaterialColor(renderer.material, otherRenderer.material.color);
            whellBall.EndColor = otherRenderer.material.color;
        }

        // Oyun mantığı güncellemeleri
        whellBall.GameManager.removeBall(whellBall.gameObject);
        whellBall.Wheel.newMeshOpen();
        whellBall.GameManager.gameControl();
        whellBall.NewSpoon.Active = true;
        
        // Top yok etme
        DestroyBall(whellBall, other.gameObject);
        isActive = false;
    }

    public override void UpdateState(WhellBallStateManager whellBall)
    {
        if (!isActive) return;

        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        else
        {
            RevertToOldState(whellBall);
        }
    }
}
