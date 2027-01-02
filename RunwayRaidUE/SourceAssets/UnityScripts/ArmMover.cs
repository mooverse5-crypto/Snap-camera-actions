using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

// Gorilla-style movement: push off floors with your hands.
[RequireComponent(typeof(CharacterController))]
public class ArmMover : MonoBehaviour
{
    public Transform head, left, right;
    CharacterController body;
    Vector3 lastL, lastR, velocity;

    void Start()
    {
        body = GetComponent<CharacterController>();
        var systems = new List<XRInputSubsystem>();
        SubsystemManager.GetSubsystems(systems);
        foreach (var s in systems) s.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor);
    }

    void OnEnable() { Application.onBeforeRender += TrackAll; }
    void OnDisable() { Application.onBeforeRender -= TrackAll; }

    void TrackAll()
    {
        Track(XRNode.CenterEye, head);
        Track(XRNode.LeftHand, left);
        Track(XRNode.RightHand, right);
    }

    void Update()
    {
        if (Time.deltaTime <= 0) return;
        TrackAll();

        int touching = 0;
        Vector3 push = Push(left, ref lastL, ref touching) + Push(right, ref lastR, ref touching);

        if (touching > 0) velocity = push / touching / Time.deltaTime;
        else if (body.isGrounded) velocity = Vector3.down;
        else velocity += Physics.gravity * Time.deltaTime;

        body.Move(Vector3.ClampMagnitude(velocity, 7) * Time.deltaTime);
    }

    Vector3 Push(Transform hand, ref Vector3 last, ref int touching)
    {
        var delta = transform.TransformVector(hand.localPosition - last);
        last = hand.localPosition;
        if (!Physics.CheckSphere(hand.position, .1f, ~(1 << 2), QueryTriggerInteraction.Ignore))
            return Vector3.zero;
        touching++;
        return -delta;
    }

    static void Track(XRNode node, Transform t)
    {
        var device = InputDevices.GetDeviceAtXRNode(node);
        if (device.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 p)) t.localPosition = p;
        if (device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion r)) t.localRotation = r;
    }
}
