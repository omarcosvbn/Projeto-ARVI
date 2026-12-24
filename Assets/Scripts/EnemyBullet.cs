using UnityEngine;

public class EnemyBullet : MonoBehaviour {
    [SerializeField] private float speed = 30f;
    [SerializeField] private float radius = 0.3f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float despawnZ = -20f;

    void Update() {
        transform.position += transform.forward * speed * Time.deltaTime;

        if (PlayerHealth.Instance.IsTouching(transform.position, radius)) {
            // Released first, because losing the game clears every active bullet
            EnemyBullets.Instance.Release(this);
            PlayerHealth.Instance.TakeDamage(damage);
        } else if (transform.position.z < despawnZ) {
            EnemyBullets.Instance.Release(this);
        }
    }
}
