using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhellBallSecondState : WhellBallBaseState
{
    public override void EnterState(WhellBallStateManager whellBall)
    {
        if (whellBall == null) return;
        
        AssignNewRandomMaterial(whellBall);
    }

    private void AssignNewRandomMaterial(WhellBallStateManager whellBall)
    {
        var renderer = whellBall.GetComponent<MeshRenderer>();
        if (renderer == null) return;

        List<Material> availableMaterials = new List<Material>(whellBall.Wheel.WheelBallMaterial);
        if (whellBall.OldMaterial != null)
        {
            availableMaterials.Remove(whellBall.OldMaterial);
        }

        if (availableMaterials.Count > 0)
        {
            Material newMaterial = availableMaterials[Random.Range(0, availableMaterials.Count)];
            renderer.material = newMaterial;
            UpdateMaterialColor(renderer.material, renderer.material.color, 0.5f);
        }
    }

    public override void UpdateState(WhellBallStateManager whellBall)
    {
        if (whellBall == null) return;

        UpdateBallScale(whellBall);
    }

    private void UpdateBallScale(WhellBallStateManager whellBall)
    {
        float targetScale = GetTargetScaleBasedOnSeason(whellBall.Wheel.Season);
        float currentScale = whellBall.transform.localScale.x;

        if (currentScale < targetScale)
        {
            Vector3 scaleIncrease = Vector3.one * targetScale * Time.deltaTime * 2.5f;
            whellBall.transform.localScale += scaleIncrease;
        }
    }

    private float GetTargetScaleBasedOnSeason(Season season)
    {
        switch (season)
        {
            case Season.yaz:
                return 0.025f;
            case Season.sonbahar:
                return 0.00736266281f;
            default:
                return 0.00894813612f;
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
               ballState.CurrentBallState == ballState.TimerBallState ||
               ballState.CurrentBallState == ballState.HalfBall ||
               ballState.CurrentBallState == ballState.AllBallState ||
               ballState.CurrentBallState == ballState.AllOtherballState;
    }

    private void HandleNormalBallCollision(WhellBallStateManager whellBall, Collision other)
    {
        if (!CompareColors(whellBall, other)) return;
        
        var renderer = whellBall.GetComponent<Renderer>();
        if (renderer != null && renderer.material.color.a != 1)
        {
            ProcessSuccessfulCollision(whellBall, other);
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

    private void HandleSpecialBallCollision(WhellBallStateManager whellBall, Collision other)
    {
        var renderer = whellBall.GetComponent<Renderer>();
        if (renderer != null && renderer.material.color.a != 1)
        {
            ProcessSpecialBallCollision(whellBall, other);
        }
    }

    private void ProcessSuccessfulCollision(WhellBallStateManager whellBall, Collision other)
    {
        UpdateBallProperties(whellBall, other);
        UpdateGameState(whellBall);
        SpawnParticleEffect(whellBall, whellBall.FireWorkParicle, 4);
        DestroyBall(whellBall, other.gameObject);
    }

    private void ProcessSpecialBallCollision(WhellBallStateManager whellBall, Collision other)
    {
        whellBall.Wheel.speed = 0;
        UpdateBallProperties(whellBall, useFirstColor: true);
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
            Color newColor;
            if (useFirstColor)
            {
                newColor = whellBall.FirstColor;
            }
            else if (other != null)
            {
                newColor = other.gameObject.GetComponent<Renderer>().material.color;
            }
            else
            {
                return;
            }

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
                }
}
