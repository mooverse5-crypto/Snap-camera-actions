using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public static class ExtrasBuilder
{
    static Material black, gold, cream, cyan, blue, sky, leaf, petalDeep, petalMid, petalLite, centerGlow;
    static Mesh petalMesh;

    [MenuItem("Runway Raid/Add Extras")]
    static void Build()
    {
        black = Mat(new Color(.005f, .005f, .008f), new Color(.9f, .95f, 1f));
        gold = Mat(new Color(.5f, .32f, .05f), new Color(1f, .85f, .45f));
        cream = Mat(new Color(.97f, .93f, .82f), new Color(.15f, .15f, .15f));
        cyan = Mat(new Color(0f, .85f, .9f), new Color(.6f, 1f, 1f));
        blue = Mat(new Color(.02f, .18f, .55f), new Color(.3f, .55f, 1f));
        sky = Mat(new Color(.15f, .55f, .95f), new Color(.55f, .8f, 1f));
        leaf = Mat(new Color(.02f, .18f, .08f), new Color(.2f, .5f, .25f));

        // Rich cyan-blue gradient materials for realistic flowers
        petalDeep = Mat(new Color(0.02f, 0.25f, 0.55f), new Color(0.3f, 0.6f, 1.0f));
        petalMid  = Mat(new Color(0.05f, 0.55f, 0.85f), new Color(0.45f, 0.9f, 1.0f));
        petalLite = Mat(new Color(0.25f, 0.85f, 0.95f), new Color(0.7f, 1.0f, 1.0f));
        centerGlow = Mat(new Color(0.95f, 0.95f, 0.7f), new Color(1f, 1f, 0.8f));
        centerGlow.SetFloat("_Rim", 0.9f);

        petalMesh = Petal();
        Apple(new Vector3(0, 0, 14));
        ScatterFlowersEverywhere();
        FloatingPetalVFX();
        Phone(Outfits());
        Words("STYLE INSPO: NORTH WEST", null, new Vector3(-4.5f, 2.2f, -4), 180, .04f);
    }

    static Material Mat(Color baseColor, Color shine)
    {
        var m = new Material(Shader.Find("RunwayRaid/Gloss"));
        m.SetColor("_BaseColor", baseColor);
        m.SetColor("_ShineColor", shine);
        m.SetFloat("_Rim", .35f);
        return m;
    }

    static GameObject Shape(Transform parent, PrimitiveType type, Vector3 pos, Vector3 size, Material mat)
    {
        var g = GameObject.CreatePrimitive(type);
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = size;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        return g;
    }

    static Transform Group(string name, Transform parent, Vector3 pos)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.localPosition = pos;
        return t;
    }

    static TextMesh Words(string text, Transform parent, Vector3 pos, float turn, float size)
    {
        var t = Group("Words", parent, pos).gameObject.AddComponent<TextMesh>();
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.font = font;
        t.GetComponent<Renderer>().sharedMaterial = font.material;
        t.text = text;
        t.fontSize = 60;
        t.characterSize = size;
        t.anchor = TextAnchor.MiddleCenter;
        t.color = new Color(1f, .8f, .25f);
        t.transform.localRotation = Quaternion.Euler(0, turn, 0);
        return t;
    }

    static Mesh Petal()
    {
        // Higher-res petal with natural curve and slight thickness variation
        const int R = 12, C = 8;
        var v = new List<Vector3>();
        var tris = new List<int>();
        for (int side = 0; side < 2; side++)
        {
            int s = v.Count;
            for (int j = 0; j <= R; j++)
                for (int i = 0; i <= C; i++)
                {
                    float a = j / (float)R;
                    float x = i / (float)C - .5f;
                    // Soft pointed tip, fuller base, gentle cup
                    float w = Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Lerp(.05f, .98f, a)), 0.65f) * 0.85f;
                    float cup = 0.12f * Mathf.Sin(a * Mathf.PI) * (1f - Mathf.Abs(x) * 1.4f);
                    float y = 0.42f * a * a + 0.55f * x * x * w + cup;
                    v.Add(new Vector3(x * w, y, a));
                }
            for (int j = 0; j < R; j++)
                for (int i = 0; i < C; i++)
                {
                    int p = s + j * (C + 1) + i, q = p + C + 1;
                    tris.AddRange(side == 0
                        ? new[] { p, q, p + 1, p + 1, q, q + 1 }
                        : new[] { p, p + 1, q, p + 1, q + 1, q });
                }
        }
        var mesh = new Mesh { name = "PetalRealistic" };
        mesh.SetVertices(v);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    static void Ring(Transform parent, int count, float offset, float tilt, float size, Material mat, float scaleJitter = 0.12f)
    {
        for (int k = 0; k < count; k++)
        {
            var p = Group("Petal", parent, Vector3.zero);
            float jitter = 1f + Random.Range(-scaleJitter, scaleJitter);
            float tiltJ = tilt + Random.Range(-8f, 8f);
            p.localRotation = Quaternion.Euler(0, k * 360f / count + offset + Random.Range(-6f, 6f), 0)
                            * Quaternion.Euler(tiltJ, 0, 0);
            p.localScale = Vector3.one * size * jitter;
            p.gameObject.AddComponent<MeshFilter>().sharedMesh = petalMesh;
            p.gameObject.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }
    }

    // More realistic multi-layer cyan-blue flower
    static void Flower(Transform parent, Vector3 world, Vector3 facing, float scale = 1f)
    {
        var f = Group("CyanFlower", parent, Vector3.zero);
        f.position = world;
        if (facing.sqrMagnitude > 0.001f)
            f.rotation = Quaternion.FromToRotation(Vector3.up, facing.normalized);
        else
            f.rotation = Quaternion.Euler(Random.Range(-15f, 15f), Random.Range(0f, 360f), Random.Range(-10f, 10f));

        f.localScale = Vector3.one * scale * Random.Range(0.85f, 1.15f);

        // Outer deep blue petals
        Ring(f, 8, 0f, 8f, 0.28f, petalDeep, 0.1f);
        // Mid cyan layer
        Ring(f, 7, 22f, -22f, 0.20f, petalMid, 0.12f);
        // Inner bright cyan / sky
        Ring(f, 6, 11f, -38f, 0.13f, petalLite, 0.15f);
        // Soft cream-yellow center with slight glow
        Shape(f, PrimitiveType.Sphere, new Vector3(0, 0.025f, 0), Vector3.one * 0.055f, centerGlow);
        // Tiny inner highlight
        Shape(f, PrimitiveType.Sphere, new Vector3(0, 0.04f, 0), Vector3.one * 0.025f, cream);

        // Natural sway
        var sway = f.gameObject.AddComponent<Sway>();
        sway.speed = Random.Range(0.9f, 1.8f);
        sway.yawAmount = Random.Range(8f, 18f);
        sway.pitchAmount = Random.Range(4f, 9f);
    }

    static void ScatterFlowersEverywhere()
    {
        var root = Group("CyanFlowerField", null, Vector3.zero);

        // Dense carpet along both sides of the runway (outside the gold posts)
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 55; i++)
            {
                float z = Random.Range(-1.5f, 12.5f);
                float x = side * (2.35f + Random.Range(0.15f, 2.8f));
                float y = 0.02f + Random.Range(0f, 0.06f);
                Flower(root, new Vector3(x, y, z), Vector3.up, Random.Range(0.55f, 1.05f));
            }
        }

        // Clusters near the big screen / back wall
        for (int i = 0; i < 35; i++)
        {
            float x = Random.Range(-5.5f, 5.5f);
            float z = Random.Range(11.2f, 13.8f);
            Flower(root, new Vector3(x, 0.03f, z), Vector3.up, Random.Range(0.7f, 1.2f));
        }

        // Front area / lobby side
        for (int i = 0; i < 28; i++)
        {
            float x = Random.Range(-5f, 5f);
            float z = Random.Range(-3.5f, 0.5f);
            Flower(root, new Vector3(x, 0.02f, z), Vector3.up, Random.Range(0.5f, 0.95f));
        }

        // Occasional larger statement flowers slightly elevated near barriers
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 8; i++)
            {
                float z = Random.Range(0f, 11f);
                Flower(root, new Vector3(side * 2.1f, 0.35f + Random.Range(0f, 0.25f), z),
                    new Vector3(side * 0.4f, 0.9f, 0f), Random.Range(0.9f, 1.35f));
            }
        }

        // Small ground cover flowers closer to the runway edge
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 40; i++)
            {
                float z = Random.Range(-1f, 12f);
                float x = side * (1.35f + Random.Range(0.05f, 0.55f));
                Flower(root, new Vector3(x, 0.01f, z), Vector3.up, Random.Range(0.35f, 0.65f));
            }
        }
    }

    static void FloatingPetalVFX()
    {
        var go = new GameObject("CyanPetalVFX");
        var ps = go.AddComponent<ParticleSystem>();
        ps.transform.position = new Vector3(0, 2.2f, 5f);

        var main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(4f, 9f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.15f, 0.55f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.11f);
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.1f, 0.7f, 0.95f, 0.85f),
            new Color(0.4f, 0.95f, 1f, 0.7f));
        main.gravityModifier = -0.02f;
        main.maxParticles = 180;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 18f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(12f, 3.5f, 16f);

        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.x = new ParticleSystem.MinMaxCurve(-0.25f, 0.25f);
        vel.y = new ParticleSystem.MinMaxCurve(0.05f, 0.35f);
        vel.z = new ParticleSystem.MinMaxCurve(-0.2f, 0.2f);

        var sizeOver = ps.sizeOverLifetime;
        sizeOver.enabled = true;
        sizeOver.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0, 0.3f, 1, 0f));

        var colorOver = ps.colorOverLifetime;
        colorOver.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(
            new[] {
                new GradientColorKey(new Color(0.2f, 0.8f, 1f), 0f),
                new GradientColorKey(new Color(0.05f, 0.4f, 0.8f), 1f)
            },
            new[] {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(0.85f, 0.2f),
                new GradientAlphaKey(0.6f, 0.7f),
                new GradientAlphaKey(0f, 1f)
            });
        colorOver.color = grad;

        var rot = ps.rotationOverLifetime;
        rot.enabled = true;
        rot.z = new ParticleSystem.MinMaxCurve(-90f, 90f);

        // Soft unlit particle material in cyan
        var mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
        mat.SetColor("_BaseColor", new Color(0.3f, 0.9f, 1f, 0.8f));
        AssetDatabase.CreateAsset(mat, AssetDatabase.GenerateUniqueAssetPath("Assets/CyanPetalParticle.mat"));
        ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = mat;
        ps.GetComponent<ParticleSystemRenderer>().renderMode = ParticleSystemRenderMode.Billboard;
    }

    static void Apple(Vector3 at)
    {
        const int N = 96, M = 64;
        var v = new Vector3[(N + 1) * (M + 1)];
        var depth = new float[v.Length];
        var bite = new Vector3(.5f, .1f, -.28f);
        for (int j = 0; j <= M; j++)
            for (int i = 0; i <= N; i++)
            {
                float th = j * Mathf.PI / M, ph = i * 2 * Mathf.PI / N;
                var d = new Vector3(Mathf.Sin(th) * Mathf.Cos(ph), Mathf.Cos(th), Mathf.Sin(th) * Mathf.Sin(ph));
                float radius = .55f * (1 + .08f * d.y) - .1f * Mathf.Exp(-(1 - Mathf.Abs(d.y)) / .05f);
                float teeth = .33f * (1 + .08f * Mathf.Abs(Mathf.Sin(Mathf.Atan2(d.y, d.z) * 14)));
                float b = Vector3.Dot(d, bite), disc = b * b - (bite.sqrMagnitude - teeth * teeth);
                int n = j * (N + 1) + i;
                if (disc > 0 && b - Mathf.Sqrt(disc) < radius)
                {
                    depth[n] = radius - (b - Mathf.Sqrt(disc));
                    radius = b - Mathf.Sqrt(disc);
                }
                v[n] = d * radius;
            }

        var parts = new[] { new List<int>(), new List<int>(), new List<int>() };
        for (int j = 0; j < M; j++)
            for (int i = 0; i < N; i++)
            {
                int a = j * (N + 1) + i, c = a + N + 1;
                foreach (var t in new[] { new[] { a, a + 1, c }, new[] { a + 1, c + 1, c } })
                {
                    float deep = Mathf.Max(depth[t[0]], depth[t[1]], depth[t[2]]);
                    parts[deep <= 0 ? 0 : deep < .12f ? 1 : 2].AddRange(t);
                }
            }

        var mesh = new Mesh { name = "BittenApple", vertices = v, subMeshCount = 3 };
        for (int s = 0; s < 3; s++) mesh.SetTriangles(parts[s], s);
        mesh.RecalculateNormals();

        var egg = Group("AppleEasterEgg", null, at);
        var apple = Group("Apple", egg, new Vector3(0, .55f, 0)).gameObject;
        apple.AddComponent<MeshFilter>().sharedMesh = mesh;
        apple.AddComponent<MeshRenderer>().sharedMaterials = new[] { black, cream, cyan };
        Shape(apple.transform, PrimitiveType.Cylinder, new Vector3(0, .52f, 0), new Vector3(.04f, .1f, .04f), leaf);

        var levels = new GameObject[10];
        for (int k = 0; k < levels.Length; k++)
        {
            Vector3 from = Step(at, k), to = Step(at, k + 1);
            var g = Group("Level" + (k + 1), egg, Vector3.zero);
            g.position = from;
            var vine = Shape(null, PrimitiveType.Cylinder, Vector3.zero,
                new Vector3(.04f, Vector3.Distance(from, to) / 2, .04f), leaf).transform;
            vine.SetPositionAndRotation((from + to) / 2, Quaternion.FromToRotation(Vector3.up, to - from));
            vine.SetParent(g, true);
            for (int n = 0; n < 4; n++)
            {
                var side = Quaternion.Euler(0, n * 90 + k * 35, 0) * new Vector3(0, .4f, -.85f);
                Flower(g, Vector3.Lerp(from, to, (n + 1) / 4.5f) + side * .18f, side, 0.85f);
            }
            if (k == 0)
                for (int n = 0; n < 7; n++)
                {
                    var side = Quaternion.Euler(0, n * 51.4f, 0) * new Vector3(0, .75f, -.55f);
                    Flower(g, at + new Vector3(0, .55f, 0) + side * .55f, side, 1.05f);
                }
            levels[k] = g.gameObject;
        }
        egg.gameObject.AddComponent<FlowerGrowth>().levels = levels;
    }

    static Vector3 Step(Vector3 at, int k)
    {
        return at + new Vector3(Mathf.Sin(k * 1.4f) * .6f, 1.05f + k * .55f, Mathf.Cos(k * 1.4f) * .4f);
    }

    static Transform Bone(string name)
    {
        foreach (var t in GameObject.Find("DollModel").GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t;
        return null;
    }

    static GameObject[] Outfits()
    {
        var plain = Group("Outfit_Plain", Bone("Spine"), Vector3.zero);

        var crown = Group("Outfit_Crown", Bone("Head"), new Vector3(0, .5f, 0));
        for (int i = 0; i < 7; i++)
        {
            var pos = Quaternion.Euler(0, i * 360f / 7, 0) * new Vector3(0, 0, .11f);
            Shape(crown, PrimitiveType.Cube, pos, new Vector3(.05f, .09f, .02f), gold)
                .transform.localRotation = Quaternion.LookRotation(pos);
        }

        var chain = Group("Outfit_Chain", Bone("Spine"), Vector3.zero);
        for (int i = 0; i < 36; i++)
        {
            float a = i * Mathf.PI * 2 / 36;
            var pos = new Vector3(Mathf.Sin(a) * .23f, .42f - .11f * Mathf.Max(0, Mathf.Cos(a)), Mathf.Cos(a) * .23f);
            Shape(chain, PrimitiveType.Sphere, pos, Vector3.one * .045f, gold);
        }

        var tutu = Group("Outfit_Tutu", Bone("Hips"), new Vector3(0, .08f, 0));
        Ring(tutu, 16, 0, 12, .45f, gold);
        Ring(tutu, 16, 11, 28, .38f, cream);

        return new[] { plain.gameObject, crown.gameObject, chain.gameObject, tutu.gameObject };
    }

    static void Phone(GameObject[] outfits)
    {
        var phone = Group("FlipPhone", GameObject.Find("LeftHand").transform, new Vector3(0, .08f, .04f));
        Shape(phone, PrimitiveType.Cube, Vector3.zero, new Vector3(.08f, .012f, .13f), gold);
        var lid = Group("Lid", phone, new Vector3(0, .013f, .065f));
        Shape(lid, PrimitiveType.Cube, new Vector3(0, 0, -.065f), new Vector3(.08f, .012f, .13f), black);

        var unlit = Shader.Find("Unlit/Texture");
        var screen = Shape(lid, PrimitiveType.Quad, new Vector3(0, -.007f, -.065f),
            new Vector3(.07f, .11f, 1), new Material(unlit));
        screen.transform.localRotation = Quaternion.Euler(-90, 0, 0);

        var status = Words("", phone, new Vector3(0, .008f, 0), 0, .0016f);
        status.transform.localRotation = Quaternion.Euler(90, 0, 0);

        var lens = Group("Lens", phone, new Vector3(0, .02f, .09f)).gameObject.AddComponent<Camera>();
        lens.stereoTargetEye = StereoTargetEyeMask.None;
        lens.nearClipPlane = .05f;
        lens.enabled = false;

        var board = Shape(null, PrimitiveType.Quad, new Vector3(0, 2.5f, 12.38f),
            new Vector3(3, 3, 1), new Material(unlit));
        board.name = "PromoBillboard";
        board.GetComponent<Renderer>().enabled = false;

        var flip = phone.gameObject.AddComponent<FlipPhone>();
        flip.lid = lid;
        flip.lens = lens;
        flip.preview = screen.GetComponent<Renderer>();
        flip.billboard = board.GetComponent<Renderer>();
        flip.status = status;
        flip.outfits = outfits;
    }
}
