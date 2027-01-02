using System;
using UnityEngine;

// Watches RunwayModel's hearts: bonk on each hit, KO show at zero, clears on reset.
[RequireComponent(typeof(RunwayModel))]
public class Knockout : MonoBehaviour
{
    public Transform head, armL, armR;
    public GameObject stars, label;

    RunwayModel model;
    AudioSource source;
    AudioClip bonk, wobble;
    int last;
    float hideAt;

    void Awake()
    {
        model = GetComponent<RunwayModel>();
        last = model.hearts;
        source = gameObject.AddComponent<AudioSource>();
        source.spatialBlend = 1;
        bonk = Tone(320, 80, .18f, 0);
        wobble = Tone(600, 150, .9f, 6);
    }

    void LateUpdate()
    {
        int now = model.hearts;
        if (now < last)
        {
            source.PlayOneShot(bonk);
            if (now <= 0)
            {
                source.PlayOneShot(wobble);
                stars.SetActive(true);
                label.SetActive(true);
                hideAt = Time.time + 2.5f;
            }
        }
        if (now > last) { stars.SetActive(false); label.SetActive(false); }
        last = now;

        if (now > 0) return;
        stars.transform.Rotate(0, 180 * Time.deltaTime, 0);
        head.localRotation = Quaternion.Euler(15, 0, 25);
        armL.localRotation = armR.localRotation = Quaternion.Euler(20, 0, 0);
        if (Time.time > hideAt) label.SetActive(false);
        if (Camera.main)
            label.transform.rotation = Quaternion.LookRotation(label.transform.position - Camera.main.transform.position);
    }

    static AudioClip Tone(float from, float to, float seconds, float wob)
    {
        var data = new float[(int)(44100 * seconds)];
        double phase = 0;
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)data.Length;
            float f = Mathf.Lerp(from, to, t) * (1 + .15f * Mathf.Sin(t * wob * 6.283f));
            phase += f * 6.283 / 44100;
            data[i] = (float)Math.Sin(phase) * (1 - t) * .6f;
        }
        var clip = AudioClip.Create("fx", data.Length, 1, 44100, false);
        clip.SetData(data, 0);
        return clip;
    }
}
