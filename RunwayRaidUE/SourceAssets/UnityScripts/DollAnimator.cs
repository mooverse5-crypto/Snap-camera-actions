using UnityEngine;

// Runway strut, run during the raid, blinking and head sway.
public class DollAnimator : MonoBehaviour
{
    public Transform legL, legR, armL, armR, head, eyeL, eyeR;
    RunwayRound round;
    RunwayModel model;
    Vector3 start;
    float walked;

    void Start()
    {
        round = FindFirstObjectByType<RunwayRound>();
        model = GetComponent<RunwayModel>();
        start = transform.position;
    }

    void Update()
    {
        if (model.hearts <= 0) return;
        float speed = round.Current == RunwayRound.Phase.Show ? .8f
                    : round.Current == RunwayRound.Phase.Raid ? 1.8f : 0;
        walked += speed * Time.deltaTime;
        transform.position = start + Vector3.forward * Mathf.PingPong(walked, 7);
        transform.rotation = Quaternion.Euler(0, Mathf.Repeat(walked, 14) < 7 ? 0 : 180, 0);

        float swing = speed > 0 ? Mathf.Sin(walked * 7) * 30 : 0;
        legL.localRotation = armR.localRotation = Quaternion.Euler(swing, 0, 0);
        legR.localRotation = armL.localRotation = Quaternion.Euler(-swing, 0, 0);
        head.localRotation = Quaternion.Euler(0, Mathf.Sin(Time.time) * 10, Mathf.Sin(Time.time * 1.7f) * 5);
        var blink = new Vector3(1, Mathf.Repeat(Time.time, 3.5f) < .12f ? .15f : 1, 1);
        eyeL.localScale = eyeR.localScale = blink;
    }
}
