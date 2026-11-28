using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Hero : MonoBehaviour
{
    enum HeroState { Walk, Wait, Fall, Respawn, ReachedDoor, Emerge }

    [SerializeField] PlayerStats stats;
    [SerializeField] LayerMask groundMask;
    [SerializeField] Lives lives;

    public event System.Action Landed;
    public event System.Action Hit;
    public event System.Action Died;
    public event System.Action Respawned;

    Rigidbody2D body;
    HeroState state;
    float stateTimer;
    Vector2 respawnPoint;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        respawnPoint = transform.position;
        SetState(HeroState.Emerge);
    }

    void Update()
    {
        stateTimer += Time.deltaTime;

        switch (state)
        {
            case HeroState.Walk:
                SetHorizontalSpeed(stats.walkSpeed);
                if (!IsGrounded()) SetState(HeroState.Fall);
                else if (!HasGroundAhead()) SetState(HeroState.Wait);
                break;

            case HeroState.Wait:
                SetHorizontalSpeed(0f);
                if (!IsGrounded()) SetState(HeroState.Fall);
                else if (HasGroundAhead()) SetState(HeroState.Walk);
                break;

            case HeroState.Fall:
                SetHorizontalSpeed(0f);
                if (transform.position.y < stats.fallDeathHeight) Die();
                else if (IsGrounded()) SetState(HeroState.Walk);
                break;

            case HeroState.Respawn:
                if (stateTimer >= stats.respawnDelaySeconds)
                {
                    if (lives.HasLivesLeft) ReturnToRespawnPoint();
                    else lives.RestartLevel();
                }
                break;

            case HeroState.ReachedDoor:
                break;

            case HeroState.Emerge:
                SetHorizontalSpeed(0f);
                if (stateTimer >= stats.emergeSeconds) SetState(HeroState.Fall);
                break;
        }
    }

    public void SetRespawnPoint(Vector2 point)
    {
        respawnPoint = point;
    }

    public void EnterDoor()
    {
        SetState(HeroState.ReachedDoor);
    }

    bool CanDie => state != HeroState.Respawn && state != HeroState.ReachedDoor;

    public void DieFromHit()
    {
        if (!CanDie) return;

        SfxPlayer.Instance.Play(SfxPlayer.Instance.Bank.heroHit);
        Hit?.Invoke();
        Die();
    }

    public void Die()
    {
        if (!CanDie) return;

        SfxPlayer.Instance.Play(SfxPlayer.Instance.Bank.heroDeath);
        lives.LoseLife();
        SetState(HeroState.Respawn);
        Died?.Invoke();
    }

    void ReturnToRespawnPoint()
    {
        transform.position = respawnPoint;
        body.linearVelocity = Vector2.zero;
        body.simulated = true;
        SetState(HeroState.Fall);
        Respawned?.Invoke();
    }

    void SetState(HeroState next)
    {
        if (state == HeroState.Fall && next == HeroState.Walk && stateTimer >= stats.landingMinFallSeconds) Landed?.Invoke();

        state = next;
        stateTimer = 0f;

        if (next == HeroState.Respawn || next == HeroState.ReachedDoor)
        {
            body.linearVelocity = Vector2.zero;
            body.simulated = false;
        }
    }

    void SetHorizontalSpeed(float speed)
    {
        body.linearVelocity = new Vector2(speed, body.linearVelocity.y);
    }

    bool IsGrounded()
    {
        return Physics2D.Raycast(transform.position, Vector2.down, stats.groundCheckDistance, groundMask);
    }

    bool HasGroundAhead()
    {
        Vector2 lookPoint = (Vector2)transform.position + Vector2.right * stats.edgeLookAhead;
        return Physics2D.Raycast(lookPoint, Vector2.down, stats.edgeCheckDistance, groundMask);
    }

    void OnDrawGizmosSelected()
    {
        if (stats == null) return;

        Vector2 lookPoint = (Vector2)transform.position + Vector2.right * stats.edgeLookAhead;
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, (Vector2)transform.position + Vector2.down * stats.groundCheckDistance);
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(lookPoint, lookPoint + Vector2.down * stats.edgeCheckDistance);
    }
}
