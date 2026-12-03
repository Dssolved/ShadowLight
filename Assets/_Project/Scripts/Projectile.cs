using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    [SerializeField] LayerMask wallMask;

    Rigidbody2D body;
    IObjectPool<Projectile> pool;
    float lifeTimer;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    public void Init(IObjectPool<Projectile> ownerPool)
    {
        pool = ownerPool;
    }

    public void Launch(Vector2 direction, float speed, float lifetimeSeconds)
    {
        transform.right = direction;
        body.linearVelocity = direction.normalized * speed;
        lifeTimer = lifetimeSeconds;
    }

    void Update()
    {
        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f) Despawn();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameObject.activeSelf) return;

        if (other.TryGetComponent(out Hero hero))
        {
            hero.DieFromHit();
            Despawn();
        }
        else if (IsWall(other.gameObject))
        {
            Despawn();
        }
    }

    void Despawn()
    {
        if (gameObject.activeSelf) pool.Release(this);
    }

    bool IsWall(GameObject other)
    {
        return (wallMask.value & (1 << other.layer)) != 0;
    }
}
