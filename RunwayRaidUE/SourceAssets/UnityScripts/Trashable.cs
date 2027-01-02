using UnityEngine;

// Racks and props: stay put until the full raid, then topple.
[RequireComponent(typeof(Rigidbody))]
public class Trashable : MonoBehaviour
{
    Rigidbody body;
    Vector3 position;
    Quaternion rotation;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        position = transform.position;
        rotation = transform.rotation;
    }

    public void Trash()
    {
        body.isKinematic = false;
        body.AddForce(Random.insideUnitSphere * 2f + Vector3.up, ForceMode.VelocityChange);
        body.AddTorque(Random.insideUnitSphere * 4f, ForceMode.VelocityChange);
    }

    public void Restore()
    {
        body.isKinematic = true;
        transform.SetPositionAndRotation(position, rotation);
    }
}
