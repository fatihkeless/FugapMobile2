using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhellBallIndefiniteState : WhellBallBaseState
{
    public override void EnterState(WhellBallStateManager whellBall)
    {
        if (whellBall == null) return;

        var renderer = whellBall.GetComponent<Renderer>();
        var wheel = whellBall.GetComponentInParent<Wheel>();
        
        if (renderer != null && wheel != null)
        {
            renderer.material = wheel.indefiniteMat;
        }
    }

    public override void UpdateState(WhellBallStateManager whellBall)
    {
        // Boş implementasyon
    }

    public override void OnCollisionEnter(WhellBallStateManager whellBall, Collision other)
    {
        if (!HandleBasicCollisionChecks(whellBall, other)) return;

        BallStateManager ballState = other.gameObject.GetComponent<BallStateManager>();
        
        if (ballState.CurrentBallState == ballState.IndefineteState)
        {
            HandleIndefiniteCollision(whellBall, other);
        }
        else if (ballState.CurrentBallState == ballState.AllBallState)
        {
            Debug.Log("Çarpışma gerçekleşti");
        }
    }

    private void HandleIndefiniteCollision(WhellBallStateManager whellBall, Collision other)
    {
        if (!other.gameObject.CompareTag("Ball")) return;

        // Ses efekti
        whellBall._soundManager.getBallCollectClip();

        // Material ve renk ayarları
        UpdateBallMaterial(whellBall);

        // State değiştirme
        SwitchToAppropriateState(whellBall);

        // Efekt ve top yok etme
        SpawnParticleEffect(whellBall, whellBall.HitParicle, 1);
        DestroyBall(whellBall, other.gameObject);
    }

    private void UpdateBallMaterial(WhellBallStateManager whellBall)
    {
        if (whellBall.OldMaterial == null) return;

        var renderer = whellBall.gameObject.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = whellBall.OldMaterial;
            UpdateMaterialColor(renderer.material, whellBall.OldMaterial.color, 0.5f);
            whellBall.OldColor = new Color(whellBall.OldMaterial.color.r, 
                                         whellBall.OldMaterial.color.g, 
                                         whellBall.OldMaterial.color.b, 
                                         0.5f);
        }
    }

    private void SwitchToAppropriateState(WhellBallStateManager whellBall)
    {
        switch (whellBall.transform.name)
        {
            case "indefiniteTwice":
                whellBall.SwitchState(whellBall.SupriseState);
                break;
            case "indefiniteshield":
            case "indefiniteshieldTwice":
                whellBall.SwitchState(whellBall.ShieldState);
                break;
            case "indefinite":
                whellBall.SwitchState(whellBall.NormalState);
                break;
            case "ShieldindefiniteTwice":
                whellBall.SwitchState(whellBall.SupriseState);
                break;
            case "Shieldindefinite":
                whellBall.SwitchState(whellBall.NormalState);
                break;
        }
    }

    /* 

         shield
         ShieldTwice  
         Shieldindefinite
         ShieldindefiniteTwice

         indefinite
         indefiniteTwice
         indefiniteshield
         indefiniteshieldTwice

          */



}
