using UnityEngine;
using UnityEngine.Pool;

public class EnemyBullets : MonoBehaviour {
    public static EnemyBullets Instance { get; private set; }

    [SerializeField] private EnemyBullet bulletPrefab;
    [SerializeField] private Transform player;

    private ObjectPool<EnemyBullet> pool;

    void Awake() {
        Instance = this;
        pool = new ObjectPool<EnemyBullet>(
            () => Instantiate(bulletPrefab, transform),
            bullet => bullet.gameObject.SetActive(true),
            bullet => bullet.gameObject.SetActive(false));
    }

    public void Fire(Vector3 origin, int count, float spread) {
        Quaternion aim = Quaternion.LookRotation(player.position - origin);
        for (int i = 0; i < count; i++) {
            float angle = (i - (count - 1) / 2f) * spread;
            pool.Get().transform.SetPositionAndRotation(origin, aim * Quaternion.Euler(0f, angle, 0f));
        }
    }

    public void Release(EnemyBullet bullet) {
        pool.Release(bullet);
    }

    public void Clear() {
        // Only finds active bullets, so the ones already in the pool are skipped
        foreach (EnemyBullet bullet in GetComponentsInChildren<EnemyBullet>()) {
            pool.Release(bullet);
        }
    }
}
