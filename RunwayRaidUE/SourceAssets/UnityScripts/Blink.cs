using UnityEngine;

public class Blink : MonoBehaviour
{
    SkinnedMeshRenderer face;
    float full;

    void Start()
    {
        face = GetComponentInChildren<SkinnedMeshRenderer>();
        full = face.sharedMesh.GetBlendShapeFrameWeight(0, 0);
    }

    void Update() { face.SetBlendShapeWeight(0, Mathf.Repeat(Time.time, 3.5f) < .12f ? full : 0); }
}
