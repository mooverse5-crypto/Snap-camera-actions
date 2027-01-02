using UnityEngine;
using UnityEngine.XR;

// Put on each hand. Squeeze grip near a shamer, swing, let go.
public class GrabHand : MonoBehaviour
{
    public XRNode hand = XRNode.RightHand;
    public float reach = .3f, throwBoost = 2f;

    Shamer held;
    Vector3 last, velocity;
    bool wasGripping;

    void Update()
    {
        var now = (transform.position - last) / Mathf.Max(Time.deltaTime, .0001f);
        velocity = Vector3.Lerp(velocity, now, .5f);
        last = transform.position;

        InputDevices.GetDeviceAtXRNode(hand)
            .TryGetFeatureValue(CommonUsages.gripButton, out bool grip);

        if (held && !held.Busy) held = null;   // round reset
        if (grip && !wasGripping) TryGrab();
        if (!grip && held) { held.Throw(velocity * throwBoost); held = null; }
        wasGripping = grip;
    }

    void TryGrab()
    {
        foreach (var hit in Physics.OverlapSphere(transform.position, reach))
        {
            var shamer = hit.GetComponentInParent<Shamer>();
            if (shamer && !shamer.Busy)
            {
                held = shamer;
                shamer.Grab(transform);
                return;
            }
        }
    }
}
