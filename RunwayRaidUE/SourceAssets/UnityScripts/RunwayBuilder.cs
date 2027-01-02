using UnityEngine;
using UnityEditor;

// Only colors what it builds, so your outfits keep their own materials.
public static class RunwayBuilder
{
    [MenuItem("Runway Raid/Build Scene")]
    static void Build()
    {
        var black = Mat("JetBlack", new Color(.005f, .005f, .005f), new Color(1f, .9f, .95f), 80, .35f, 0);
        var gold = Mat("Gold", new Color(.45f, .28f, .04f), new Color(1f, .82f, .4f), 20, .9f, .4f);
        var screen = Mat("GoldScreen", Color.black, new Color(1f, .7f, .15f), 60, 0, 1.2f);

        var root = new GameObject("RunwayRaid").transform;
        Box(root, "Floor", new Vector3(0, -.1f, 5), new Vector3(14, .2f, 20), black);
        Box(root, "Runway", new Vector3(0, .25f, 5), new Vector3(2.4f, .5f, 14), black);
        Box(root, "Screen", new Vector3(0, 2.5f, 12.5f), new Vector3(8, 4, .2f), screen);

        var barrier = new GameObject("Barrier");
        barrier.transform.SetParent(root);
        foreach (int side in new[] { -1, 1 })
        {
            Box(root, "Trim", new Vector3(side * 1.2f, .52f, 5), new Vector3(.08f, .06f, 14), gold);
            Box(barrier.transform, "Rope", new Vector3(side * 2, 1, 5), new Vector3(.08f, .08f, 14), gold);
            for (int z = -2; z <= 12; z += 2)
                Box(barrier.transform, "Post", new Vector3(side * 2, .5f, z), new Vector3(.12f, 1, .12f), gold);
        }

        var round = root.gameObject.AddComponent<RunwayRound>();
        round.barrier = barrier;
        round.confetti = Confetti(root);
    }

    static Material Mat(string name, Color baseColor, Color shine, float gloss, float rim, float sweep)
    {
        var m = new Material(Shader.Find("RunwayRaid/Gloss"));
        m.SetColor("_BaseColor", baseColor);
        m.SetColor("_ShineColor", shine);
        m.SetFloat("_Gloss", gloss);
        m.SetFloat("_Rim", rim);
        m.SetFloat("_Sweep", sweep);
        AssetDatabase.CreateAsset(m, AssetDatabase.GenerateUniqueAssetPath("Assets/" + name + ".mat"));
        return m;
    }

    static void Box(Transform parent, string name, Vector3 pos, Vector3 size, Material mat)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name;
        g.transform.SetParent(parent);
        g.transform.position = pos;
        g.transform.localScale = size;
        g.GetComponent<Renderer>().sharedMaterial = mat;
    }

    static ParticleSystem Confetti(Transform parent)
    {
        var ps = new GameObject("GoldConfetti").AddComponent<ParticleSystem>();
        ps.transform.SetParent(parent);
        ps.transform.position = new Vector3(0, 5, 5);
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.playOnAwake = false;
        main.startColor = new Color(1f, .75f, .2f);
        main.startSize = .05f;
        main.startSpeed = 0;
        main.startLifetime = 5;
        main.gravityModifier = .1f;
        var emission = ps.emission;
        emission.rateOverTime = 60;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(4, .1f, 14);
        var mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
        AssetDatabase.CreateAsset(mat, AssetDatabase.GenerateUniqueAssetPath("Assets/Confetti.mat"));
        ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = mat;
        return ps;
    }
}
