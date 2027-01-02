using UnityEngine;

// Natural multi-axis sway with unique phase per instance for realistic flower motion.
public class Sway : MonoBehaviour
{
    public float speed = 1.4f;
    public float yawAmount = 12f;
    public float pitchAmount = 6f;
    public float rollAmount = 4f;

    float phase;
    Quaternion baseRot;

    void Start()
    {
        phase = Random.Range(0f, Mathf.PI * 2f);
        baseRot = transform.localRotation;
        speed *= Random.Range(0.75f, 1.35f);
        yawAmount *= Random.Range(0.7f, 1.3f);
        pitchAmount *= Random.Range(0.7f, 1.3f);
    }

    void Update()
    {
        float t = Time.time * speed + phase;
        float yaw = Mathf.Sin(t) * yawAmount;
        float pitch = Mathf.Sin(t * 0.73f + 1.1f) * pitchAmount;
        float roll = Mathf.Cos(t * 1.17f + 0.4f) * rollAmount;
        transform.localRotation = baseRot * Quaternion.Euler(pitch, yaw, roll);
    }
}
