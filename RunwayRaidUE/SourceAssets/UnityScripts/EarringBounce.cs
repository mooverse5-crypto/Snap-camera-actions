using UnityEngine;

// Spring bounce for earrings. No extra downloads needed.
public class EarringBounce : MonoBehaviour
{
    public float swing = 25f;
    Quaternion rest;
    Vector3 last;
    float angle, speed;

    void Start() { rest = transform.localRotation; last = transform.position; }

    void LateUpdate()
    {
        float dt = Mathf.Min(Time.deltaTime, .03f);
        if (dt <= 0) return;
        float move = Vector3.Distance(transform.position, last) / Time.deltaTime;
        last = transform.position;

        if (move > .4f && Mathf.Abs(angle) < 2f && Mathf.Abs(speed) < 40f) speed = swing * 14f;
        speed += (-200f * angle - 5f * speed) * dt;
        angle += speed * dt;
        transform.localRotation = rest * Quaternion.Euler(angle, 0, angle * .5f);
    }
}
