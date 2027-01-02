using UnityEngine;

// Put on a sign that has a trigger collider.
[RequireComponent(typeof(Rigidbody))]
public class ShamerSign : MonoBehaviour
{
    public float swingSpeed = 1.5f;
    Vector3 last;
    float speed, nextHit;

    void Awake()
    {
        GetComponent<Rigidbody>().isKinematic = true;
        last = transform.position;
    }

    void FixedUpdate()
    {
        speed = (transform.position - last).magnitude / Time.fixedDeltaTime;
        last = transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        var owner = GetComponentInParent<Shamer>();
        if (owner && owner.Busy) return;   // can't smack while grabbed

        var model = other.GetComponentInParent<RunwayModel>();
        if (model && speed > swingSpeed && Time.time > nextHit)
        {
            nextHit = Time.time + 1;
            model.Smack();
        }
    }
}
