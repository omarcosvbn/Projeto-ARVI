using UnityEngine;

public class Tracer : MonoBehaviour {
    // Starts each check slightly behind the shot, so enemies flying into it are not skipped
    private const float BackCheck = 1f;

    [SerializeField] private float speed = 150f;

    private RaycastShooter shooter;
    private RaycastShooter.GunType gun;
    private float remaining;

    public void Fire(RaycastShooter owner, RaycastShooter.GunType firingGun, Vector3 position, Quaternion rotation, float range) {
        shooter = owner;
        gun = firingGun;
        remaining = range;
        transform.SetPositionAndRotation(position, rotation);
        gameObject.SetActive(true);
    }

    void Update() {
        float step = speed * Time.deltaTime;
        Vector3 origin = transform.position - transform.forward * BackCheck;

        if (Physics.Raycast(origin, transform.forward, out RaycastHit hit, step + BackCheck, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) {
            if (hit.collider.TryGetComponent(out Enemy enemy)) {
                enemy.TakeDamage(gun.damage);
            }
            shooter.ShowImpact(gun, hit);
            gun.Tracers.Release(this);
            return;
        }

        transform.position += transform.forward * step;
        remaining -= step;
        if (remaining <= 0f) {
            gun.Tracers.Release(this);
        }
    }
}
