using UnityEngine;
using UnityEngine.Events;

public class Enemy : MonoBehaviour {
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private int points = 100;
    [SerializeField] private float contactRadius = 2f;
    [SerializeField] private GameObject deathEffect;
    [SerializeField] private UnityEvent onDeath;

    private float health;

    void Awake() {
        health = maxHealth;
    }

    void Update() {
        if (PlayerHealth.Instance.IsTouching(transform.position, contactRadius)) {
            Die();
            PlayerHealth.Instance.TakeDamage(1);
        }
    }

    public void TakeDamage(float amount) {
        // Two shots can land in the same frame
        if (health <= 0f) {
            return;
        }
        health -= amount;
        if (health <= 0f) {
            GameManager.Instance.AddScore(points);
            Die();
        }
    }

    void Die() {
        onDeath.Invoke();
        Destroy(Instantiate(deathEffect, transform.position, transform.rotation), 5f);
        Destroy(gameObject);
    }
}
