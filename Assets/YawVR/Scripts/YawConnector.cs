using UnityEngine;
using YawVR;

public class YawConnector : MonoBehaviour {
    [SerializeField] private Shiptest ship;
    [SerializeField] private Transform cockpit;
    [SerializeField] private float maxRoll = 15f;
    [SerializeField] private float rollSmoothing = 5f;
    [SerializeField, Range(1, 100)] private int vibrationHz = 20;

    private float roll;
    private int vibration;
    private float vibrationEnd;

    public void Vibrate(int strength, float duration) {
        vibration = strength;
        vibrationEnd = Time.time + duration;
    }

    void Update() {
        roll = Mathf.Lerp(roll, -ship.SpeedRatio * maxRoll, rollSmoothing * Time.deltaTime);
        Vector3 tilt = new Vector3(0f, 0f, roll);

        YawController.Instance.Tracker.SetRotation(ship.transform.eulerAngles + tilt);
        YawController.Instance.SetVibration(Time.time < vibrationEnd ? vibration : 0, vibrationHz);

        // Without the chair the player's body stays level, so the cockpit does too
        bool chairMoving = YawController.Instance.State >= ControllerState.Connected;
        cockpit.localRotation = chairMoving ? Quaternion.Euler(tilt) : Quaternion.identity;
    }
}
