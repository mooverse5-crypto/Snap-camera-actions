using UnityEngine;

// A slap button for VR. A real Meta checkout must be connected before any purchase can be taken.
public class FreezeTimeRunwayUI : MonoBehaviour
{
    public RunwayRound round;
    public Transform player;
    public Transform runwayDestination;
    Transform button, left, right;
    TextMesh status;
    bool touching;

    void Start()
    {
        left = player.Find("LeftHand");
        right = player.Find("RightHand");
        button = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
        Destroy(button.GetComponent<Collider>());
        button.position = new Vector3(-1.9f, 1f, 3.2f);
        button.localScale = new Vector3(.18f, .1f, .18f);
        var mat = new Material(Shader.Find("RunwayRaid/Gloss"));
        mat.SetColor("_BaseColor", new Color(.6f, .4f, .06f));
        button.GetComponent<Renderer>().material = mat;

        status = new GameObject("FreezeLabel").AddComponent<TextMesh>();
        status.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        status.GetComponent<Renderer>().sharedMaterial = status.font.material;
        status.transform.position = button.position + Vector3.up * .2f;
        status.fontSize = 60;
        status.characterSize = .008f;
        status.anchor = TextAnchor.MiddleCenter;
        status.text = "SLAP TO FREEZE TIME";
    }

    void Update()
    {
        bool now = Vector3.Distance(left.position, button.position) < .15f
                || Vector3.Distance(right.position, button.position) < .15f;
        if (now && !touching) Press();
        touching = now;
    }

    void Press()
    {
        var body = player.GetComponent<CharacterController>();
        body.enabled = false;
        player.position = runwayDestination.position;
        body.enabled = true;
        status.text = "SHOP NOT CONNECTED YET";
    }

    // Call this only from a verified successful Meta IAP callback.
    public void OnMetaPurchaseVerified()
    {
        round.FreezeTime();
        status.text = "TIME FROZEN";
    }

    public void OnMetaPurchaseCancelled() { status.text = "PURCHASE CANCELLED"; }
}
