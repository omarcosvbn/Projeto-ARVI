using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

public class PlayerHealth : MonoBehaviour {
    public static PlayerHealth Instance { get; private set; }

    [SerializeField] private int maxHealth = 6;
    [SerializeField] private float invulnerableTime = 1f;
    [SerializeField, Tooltip("Half the width and half the length of the area that can be hit")]
    private Vector2 hitArea = new Vector2(1.5f, 3f);

    [Header("Feedback")]
    [SerializeField] private Image healthBar;
    [SerializeField] private Image damageFlash;
    [SerializeField] private float flashAlpha = 0.35f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private HapticImpulsePlayer haptics;
    [SerializeField] private YawConnector chair;
    [SerializeField, Range(0, 100)] private int chairVibration = 70;
    [SerializeField] private float chairVibrationTime = 0.4f;

    private int health;
    private float invulnerableUntil;

    void Awake() {
        Instance = this;
    }

    void Update() {
        SetFlash(Mathf.MoveTowards(damageFlash.color.a, 0f, Time.deltaTime));
    }

    public void ResetHealth() {
        health = maxHealth;
        healthBar.fillAmount = 1f;
        SetFlash(0f);
    }

    public bool IsTouching(Vector3 position, float radius) {
        Vector3 offset = position - transform.position;
        return Mathf.Abs(offset.x) < hitArea.x + radius && Mathf.Abs(offset.z) < hitArea.y + radius;
    }

    public void TakeDamage(int amount) {
        if (Time.time < invulnerableUntil) {
            return;
        }
        invulnerableUntil = Time.time + invulnerableTime;
        health -= amount;
        healthBar.fillAmount = (float)health / maxHealth;

        SetFlash(flashAlpha);
        audioSource.PlayOneShot(hitSound);
        haptics.SendHapticImpulse(0.8f, 0.2f);
        chair.Vibrate(chairVibration, chairVibrationTime);

        if (health <= 0) {
            GameManager.Instance.Lose();
        }
    }

    void SetFlash(float alpha) {
        Color color = damageFlash.color;
        color.a = alpha;
        damageFlash.color = color;
    }
}
