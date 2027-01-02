using UnityEngine;
using UnityEngine.XR;

// Left controller: X flips open, trigger snaps a pic to the billboard, Y changes outfit.
public class FlipPhone : MonoBehaviour
{
    public Transform lid;
    public Camera lens;
    public Renderer preview, billboard;
    public TextMesh status;
    public GameObject[] outfits;

    RunwayRound round;
    RunwayModel model;
    RenderTexture live, shot;
    bool open, wasX, wasY, wasTrigger;
    int outfit;

    void Start()
    {
        round = FindFirstObjectByType<RunwayRound>();
        model = FindFirstObjectByType<RunwayModel>();
        live = new RenderTexture(256, 256, 16);
        lens.targetTexture = live;
        preview.material.mainTexture = live;
        Wear(0);
    }

    void Update()
    {
        var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        if (Pressed(device, CommonUsages.primaryButton, ref wasX)) open = !open;
        if (Pressed(device, CommonUsages.secondaryButton, ref wasY)) Wear(outfit + 1);
        if (Pressed(device, CommonUsages.triggerButton, ref wasTrigger) && open) Snap();

        lens.enabled = open;
        lid.localRotation = Quaternion.Slerp(lid.localRotation,
            Quaternion.Euler(open ? 140 : 0, 0, 0), Time.deltaTime * 12);
        status.text = round.Current + "  HP " + model.hearts;
    }

    static bool Pressed(InputDevice device, InputFeatureUsage<bool> button, ref bool was)
    {
        device.TryGetFeatureValue(button, out bool now);
        bool hit = now && !was;
        was = now;
        return hit;
    }

    void Snap()
    {
        if (!shot) shot = new RenderTexture(live.descriptor);
        Graphics.Blit(live, shot);
        billboard.material.mainTexture = shot;
        billboard.enabled = true;
    }

    void Wear(int next)
    {
        outfit = next % outfits.Length;
        for (int i = 0; i < outfits.Length; i++) outfits[i].SetActive(i == outfit);
    }
}
