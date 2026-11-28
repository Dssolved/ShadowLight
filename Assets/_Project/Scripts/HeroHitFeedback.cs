using UnityEngine;

public class HeroHitFeedback : MonoBehaviour
{
    [SerializeField] Hero hero;
    [SerializeField] HitFlash flash;

    void OnEnable()
    {
        hero.Hit += OnHit;
    }

    void OnDisable()
    {
        hero.Hit -= OnHit;
    }

    void OnHit()
    {
        if (!JuiceSwitch.On) return;

        flash.Flash();
    }
}
