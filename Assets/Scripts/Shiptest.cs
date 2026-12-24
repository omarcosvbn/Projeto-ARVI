using UnityEngine;

public class Shiptest : MonoBehaviour {
    [SerializeField] private Transform movementStick;
    [SerializeField, Range(1f, 180f)] private float maxStickAngle = 10f;
    [SerializeField, Min(0.1f)] private float speed = 22f;
    [SerializeField, Min(0f)] private float acceleration = 45f;
    [SerializeField] private Transform leftWall;
    [SerializeField] private Transform rightWall;

    private float velocity;

    // -1 is full speed left, 1 is full speed right
    public float SpeedRatio => velocity / speed;

    public void ResetPosition() {
        velocity = 0f;
        Vector3 position = transform.position;
        position.x = 0f;
        transform.position = position;
    }

    void Update() {
        float stickAngle = -Mathf.DeltaAngle(0f, movementStick.localEulerAngles.z);
        float input = Mathf.Clamp(stickAngle / maxStickAngle, -1f, 1f);
        velocity = Mathf.MoveTowards(velocity, input * speed, acceleration * Time.deltaTime);

        Vector3 position = transform.position;
        float targetX = position.x + velocity * Time.deltaTime;
        position.x = Mathf.Clamp(targetX, leftWall.position.x, rightWall.position.x);
        if (position.x != targetX) {
            velocity = 0f;
        }
        transform.position = position;
    }
}
