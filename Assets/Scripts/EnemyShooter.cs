using UnityEngine;

public class EnemyShooter : MonoBehaviour {
    [SerializeField] private int bulletCount = 1;
    [SerializeField, Tooltip("Degrees between bullets")] private float spread = 10f;
    [SerializeField] private float interval = 3f;
    [SerializeField, Tooltip("Stops shooting when closer than this")] private float minDistance = 25f;

    private float nextShotTime;

    void Start() {
        nextShotTime = Time.time + Random.Range(0.5f, interval);
    }

    void Update() {
        if (Time.time >= nextShotTime && transform.position.z > minDistance) {
            nextShotTime = Time.time + interval;
            EnemyBullets.Instance.Fire(transform.position, bulletCount, spread);
        }
    }
}
