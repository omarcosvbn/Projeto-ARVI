using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour {
    public static GameManager Instance { get; private set; }

    [Header("Game")]
    [SerializeField] private Shiptest ship;
    [SerializeField] private PlayerHealth player;
    [SerializeField] private RaycastShooter shooter;
    [SerializeField] private EnemySpawner spawner;
    [SerializeField] private EnemyBullets enemyBullets;

    [Header("Screens")]
    [SerializeField] private GameObject startMenu;
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject endScreen;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text endTitle;
    [SerializeField] private TMP_Text endScore;

    [Header("Sounds")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip startSound;
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip loseSound;

    private int score;

    void Awake() {
        Instance = this;
    }

    // Resets the run in place, because reloading the scene would disconnect the chair
    public void StartGame() {
        score = 0;
        AddScore(0);
        waveText.text = "GET READY";
        ship.ResetPosition();
        player.ResetHealth();

        startMenu.SetActive(false);
        endScreen.SetActive(false);
        hud.SetActive(true);

        shooter.enabled = true;
        spawner.StartWaves();
        audioSource.PlayOneShot(startSound);
    }

    public void AddScore(int points) {
        score += points;
        scoreText.text = $"SCORE {score}";
    }

    public void ShowWave(int wave, int total) {
        waveText.text = $"WAVE {wave}/{total}";
    }

    public void Win() {
        EndGame("YOU WIN", winSound);
    }

    public void Lose() {
        EndGame("GAME OVER", loseSound);
    }

    void EndGame(string title, AudioClip sound) {
        shooter.enabled = false;
        spawner.StopWaves();
        enemyBullets.Clear();

        endTitle.text = title;
        endScore.text = $"SCORE {score}";
        hud.SetActive(false);
        endScreen.SetActive(true);
        audioSource.PlayOneShot(sound);
    }
}
