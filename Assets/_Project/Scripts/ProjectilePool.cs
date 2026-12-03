using UnityEngine;
using UnityEngine.Pool;

public class ProjectilePool : MonoBehaviour
{
    [SerializeField] Projectile projectilePrefab;
    [SerializeField] int prewarmCount = 3;
    [SerializeField] int maxSize = 10;

    ObjectPool<Projectile> pool;

    void Awake()
    {
        pool = new ObjectPool<Projectile>(
            createFunc: CreateProjectile,
            actionOnRelease: HideProjectile,
            actionOnDestroy: DestroyProjectile,
            defaultCapacity: prewarmCount,
            maxSize: maxSize);

        Prewarm();
    }

    public Projectile Spawn(Vector3 position)
    {
        Projectile projectile = pool.Get();
        projectile.transform.position = position;
        projectile.gameObject.SetActive(true);
        return projectile;
    }

    void Prewarm()
    {
        Projectile[] created = new Projectile[prewarmCount];
        for (int i = 0; i < prewarmCount; i++) created[i] = pool.Get();
        for (int i = 0; i < prewarmCount; i++) pool.Release(created[i]);
    }

    Projectile CreateProjectile()
    {
        Projectile projectile = Instantiate(projectilePrefab);
        projectile.Init(pool);
        projectile.gameObject.SetActive(false);
        return projectile;
    }

    void HideProjectile(Projectile projectile)
    {
        projectile.gameObject.SetActive(false);
    }

    void DestroyProjectile(Projectile projectile)
    {
        Destroy(projectile.gameObject);
    }
}
