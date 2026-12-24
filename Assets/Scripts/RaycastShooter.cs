using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

public class RaycastShooter : MonoBehaviour {
    [System.Serializable]
    public class GunType {
        public string name;
        public float damage;
        public float fireInterval;
        public Tracer tracerPrefab;
        public GameObject impactEffect;
        public AudioClip shotSound;
        [Range(0, 100)] public int chairVibration;
        public float chairVibrationTime;
        public float hapticAmplitude;
        public float hapticDuration;

        public ObjectPool<Tracer> Tracers { get; set; }
        public ObjectPool<GameObject> Impacts { get; set; }
    }

    [SerializeField] private InputAction shootAction;
    [SerializeField] private InputAction switchAction;
    [SerializeField] private Transform ship;
    [SerializeField] private float range = 100f;
    [SerializeField] private float impactDuration = 3f;
    [SerializeField] private YawConnector chair;
    [SerializeField] private HapticImpulsePlayer haptics;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private GunType[] guns = {
        new GunType { name = "Blaster", damage = 25f, fireInterval = 0.15f, hapticAmplitude = 0.4f, hapticDuration = 0.05f },
        new GunType { name = "Cannon", damage = 100f, fireInterval = 0.6f, chairVibration = 60, chairVibrationTime = 0.3f }
    };

    private int current;
    private float nextShotTime;

    void Awake() {
        foreach (GunType gun in guns) {
            gun.Tracers = new ObjectPool<Tracer>(() => Instantiate(gun.tracerPrefab), actionOnRelease: tracer => tracer.gameObject.SetActive(false));
            gun.Impacts = new ObjectPool<GameObject>(() => Instantiate(gun.impactEffect), actionOnRelease: impact => impact.SetActive(false));
        }
    }

    void OnEnable() {
        shootAction.Enable();
        switchAction.Enable();
    }

    void OnDisable() {
        shootAction.Disable();
        switchAction.Disable();
    }

    void Update() {
        if (switchAction.WasPressedThisFrame()) {
            current = (current + 1) % guns.Length;
        }
        if (shootAction.IsPressed() && Time.time >= nextShotTime) {
            nextShotTime = Time.time + guns[current].fireInterval;
            Shoot();
        }
    }

    public void Shoot() {
        GunType gun = guns[current];
        gun.Tracers.Get().Fire(this, gun, transform.position, ship.rotation, range);
        audioSource.PlayOneShot(gun.shotSound);
        if (gun.chairVibration > 0) {
            chair.Vibrate(gun.chairVibration, gun.chairVibrationTime);
        }
        haptics.SendHapticImpulse(gun.hapticAmplitude, gun.hapticDuration);
    }

    public void ShowImpact(GunType gun, RaycastHit hit) {
        StartCoroutine(PlayImpact(gun, hit.point, Quaternion.LookRotation(hit.normal)));
    }

    IEnumerator PlayImpact(GunType gun, Vector3 position, Quaternion rotation) {
        GameObject impact = gun.Impacts.Get();
        impact.transform.SetPositionAndRotation(position, rotation);
        impact.SetActive(true);
        yield return new WaitForSeconds(impactDuration);
        gun.Impacts.Release(impact);
    }
}
