using UnityEngine;

public abstract class WhellBallBaseState 
{
    // Sabit değerler
    protected const float DEFAULT_TIMER_DURATION = 5f;
    protected const float SCALE_TIMER_DURATION = 0.5f;
    
    // Temel metodlar
    public abstract void EnterState(WhellBallStateManager whellBall);
    public abstract void UpdateState(WhellBallStateManager whellBall);
    public abstract void OnCollisionEnter(WhellBallStateManager whellBall, Collision other);

    // Ortak çarpışma işleme mantığı
    protected virtual bool HandleBasicCollisionChecks(WhellBallStateManager whellBall, Collision other)
    {
        if (!whellBall.NewSpoon.CanShot) return false;
        
        BallStateManager ballState = other.gameObject.GetComponent<BallStateManager>();
        if (ballState == null) return false;

        return true;
    }

    // Ortak renk işleme mantığı
    protected virtual void UpdateMaterialColor(Material material, Color color, float alpha = 1.0f)
    {
        if (material == null) return;
        material.color = new Color(color.r, color.g, color.b, alpha);
    }

    // Ortak particle efekt mantığı
    protected virtual void SpawnParticleEffect(WhellBallStateManager whellBall, GameObject particlePrefab, float size)
    {
        if (particlePrefab == null) return;
        whellBall.particleInstall(particlePrefab, size);
    }

    // Ortak top yok etme mantığı
    protected virtual void DestroyBall(WhellBallStateManager whellBall, GameObject ball)
    {
        if (ball == null) return;
        whellBall.destroyObj(ball);
    }

    // Ortak skor güncelleme mantığı
    protected virtual void UpdateScore(WhellBallStateManager whellBall)
    {
        whellBall.GameManager.Score += 1;
        whellBall.GameManager.gameControl();
    }

    // Ortak state değiştirme mantığı
    protected virtual void RevertToOldState(WhellBallStateManager whellBall)
    {
        if (whellBall.OldState != null)
        {
            whellBall.SwitchState(whellBall.OldState);
            
            // Eğer eski state normal veya shield değilse
            if (whellBall.OldState != whellBall.IndefiniteState && 
                whellBall.OldState != whellBall.ShieldState &&
                whellBall.OldState != whellBall.WhellBallGiftState &&
                whellBall.OldState != whellBall.WhellBallTokenState)
            {
                UpdateMaterialColor(
                    whellBall.gameObject.GetComponent<Renderer>().material,
                    whellBall.OldMaterial.color,
                    0.5f
                );
            }
        }
    }
}
