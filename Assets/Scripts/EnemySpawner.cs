using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour {
    [System.Serializable]
    public class Wave {
        public string name;
        public PathFollower enemyPrefab;
        public EnemyPath path;
        public int count = 5;
        public float interval = 0.6f;
        public float startDelay = 3f;
    }

    [SerializeField] private Wave[] waves;
    [SerializeField, Min(1), Tooltip("How many times the wave list plays before the player wins")] private int rounds = 2;

    public void StartWaves() {
        StartCoroutine(RunWaves());
    }

    public void StopWaves() {
        StopAllCoroutines();
        foreach (Transform enemy in transform) {
            Destroy(enemy.gameObject);
        }
    }

    IEnumerator RunWaves() {
        int total = waves.Length * rounds;
        for (int i = 0; i < total; i++) {
            Wave wave = waves[i % waves.Length];
            yield return new WaitForSeconds(wave.startDelay);
            GameManager.Instance.ShowWave(i + 1, total);
            yield return Spawn(wave);
        }
        yield return new WaitUntil(() => transform.childCount == 0);
        GameManager.Instance.Win();
    }

    IEnumerator Spawn(Wave wave) {
        Vector3 start = wave.path.GetPoint(0);
        Quaternion facing = Quaternion.LookRotation(wave.path.GetPoint(1) - start);

        for (int i = 0; i < wave.count; i++) {
            Instantiate(wave.enemyPrefab, start, facing, transform).SetPath(wave.path);
            yield return new WaitForSeconds(wave.interval);
        }
    }
}
