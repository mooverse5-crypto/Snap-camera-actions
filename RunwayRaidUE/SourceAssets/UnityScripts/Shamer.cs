using System.Collections;
using UnityEngine;

public class Shamer : MonoBehaviour
{
    public Transform respawn;
    public bool Busy { get; private set; }   // grabbed or flying
    Vector3 home;

    void Awake() { home = transform.position; }

    public void Grab(Transform hand)
    {
        Busy = true;
        transform.SetParent(hand, true);
    }

    public void Throw(Vector3 velocity)
    {
        transform.SetParent(null, true);
        StartCoroutine(Fly(velocity));
    }

    IEnumerator Fly(Vector3 v)
    {
        for (float t = 0; t < 1f; t += Time.deltaTime)
        {
            v += Physics.gravity * Time.deltaTime;
            transform.position += v * Time.deltaTime;
            yield return null;
        }
        GoHome();
    }

    public void GoHome()
    {
        StopAllCoroutines();
        transform.SetParent(null);
        transform.position = respawn ? respawn.position : home;
        Busy = false;
    }
}
