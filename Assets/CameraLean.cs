using UnityEngine;

public class CameraLean : MonoBehaviour
{
    public float leanAngle = 2f;        // max tilt degrees
    public float leanSpeed = 10f;       // how fast it tilts
    public float returnSpeed = 12f;     // how fast it returns
    public float leanSmooth = 4f;

    private Quaternion startLocalRot;

    float currentZ;

    void Start()
    {
        startLocalRot = transform.localRotation;
    }

    void Update()
    {
        float inputX = Input.GetAxisRaw("Horizontal"); // A/D
        float targetZ = -inputX * leanAngle;           // negative feels natural

        currentZ = Mathf.Lerp(currentZ, targetZ, Time.deltaTime * leanSpeed);

        Quaternion targetRot = startLocalRot * Quaternion.Euler(0f, 0f, targetZ);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRot, Time.deltaTime * leanSmooth);
    }
}