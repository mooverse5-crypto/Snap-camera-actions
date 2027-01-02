using UnityEngine;
using UnityEditor;

public static class GameBuilder
{
    static Material black, gold, ivory, red;

    [MenuItem("Runway Raid/Build Whole Game")]
    static void Build()
    {
        if (Camera.main) Object.DestroyImmediate(Camera.main.gameObject);
        EditorApplication.ExecuteMenuItem("Runway Raid/Build Scene");
        EditorApplication.ExecuteMenuItem("Runway Raid/Add Test Dummies");
        Object.DestroyImmediate(GameObject.Find("TestModel"));
        black = Load("JetBlack");
        gold = Load("Gold");
        ivory = Flat("Porcelain", new Color(.9f, .84f, .74f));
        red = Flat("Lips", new Color(.6f, .03f, .08f));
        Doll();
        Signs();
        Player();
        LobbyExperienceBuilder.Build();
        EditorApplication.ExecuteMenuItem("Runway Raid/Add Extras");
        EditorApplication.ExecuteMenuItem("Runway Raid/Add Full Cast");
    }

    static Material Load(string n) { return AssetDatabase.LoadAssetAtPath<Material>("Assets/" + n + ".mat"); }

    static Material Flat(string n, Color c)
    {
        var m = new Material(Shader.Find("RunwayRaid/Gloss"));
        m.SetColor("_BaseColor", c);
        m.SetColor("_ShineColor", Color.white * .25f);
        m.SetFloat("_Rim", .2f);
        AssetDatabase.CreateAsset(m, AssetDatabase.GenerateUniqueAssetPath("Assets/" + n + ".mat"));
        return m;
    }

    static Transform Joint(Transform parent, string name, float x, float y, float z)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.localPosition = new Vector3(x, y, z);
        return t;
    }

    static Transform Shape(Transform parent, PrimitiveType type, Vector3 pos, Vector3 size, Material mat)
    {
        var g = GameObject.CreatePrimitive(type);
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = size;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        return g.transform;
    }

    static Vector3 V(float x, float y, float z) { return new Vector3(x, y, z); }

    static Transform Find(Transform root, string name)
    {
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t;
        Debug.LogError("Doll part missing: " + name);
        return null;
    }

    static void Doll()
    {
        var file = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RunwayRaid/Models/Doll.glb");
        var root = Object.Instantiate(file).transform;
        root.name = "DollModel";
        root.position = V(0, .5f, 1);

        foreach (var r in root.GetComponentsInChildren<Renderer>())
        {
            var mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
            {
                if (mats[i].name.StartsWith("Body")) mats[i] = black;
                else if (mats[i].name.StartsWith("Gold")) mats[i] = gold;
            }
            r.sharedMaterials = mats;
        }

        var head = Find(root, "Head");
        var wig = Find(root, "Wig");
        var arms = new[] { Find(root, "ArmL"), Find(root, "ArmR") };
        var legs = new[] { Find(root, "LegL"), Find(root, "LegR") };
        var eyes = new[] { Joint(head, "EyeL", 0, 0, 0), Joint(head, "EyeR", 0, 0, 0) };
        Find(root, "EarL").gameObject.AddComponent<EarringBounce>();
        Find(root, "EarR").gameObject.AddComponent<EarringBounce>();
        Find(root, "HeadMesh").gameObject.AddComponent<Blink>();

        var hit = root.gameObject.AddComponent<CapsuleCollider>();
        hit.center = V(0, .8f, 0);
        hit.height = 1.6f;
        hit.radius = .3f;

        var model = root.gameObject.AddComponent<RunwayModel>();
        model.wig = wig.gameObject;
        model.wigScrapPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/WigScrap.prefab");

        var a2 = root.gameObject.AddComponent<DollAnimator>();
        a2.legL = legs[0]; a2.legR = legs[1]; a2.armL = arms[0]; a2.armR = arms[1];
        a2.head = head; a2.eyeL = eyes[0]; a2.eyeR = eyes[1];

        var stars = Joint(root, "KnockoutStars", 0, 1.65f, 0);
        for (int i = 0; i < 3; i++)
            Shape(stars, PrimitiveType.Cube, Quaternion.Euler(0, i * 120, 0) * V(.28f, 0, 0), Vector3.one * .07f, gold)
                .localRotation = Quaternion.Euler(45, 45, 0);

        var text = Joint(root, "KnockoutLabel", 0, 1.95f, 0).gameObject.AddComponent<TextMesh>();
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.font = font;
        text.GetComponent<Renderer>().sharedMaterial = font.material;
        text.text = "KNOCKED OUT!";
        text.anchor = TextAnchor.MiddleCenter;
        text.fontSize = 60;
        text.characterSize = .03f;
        text.color = new Color(1, .8f, .2f);

        var ko = root.gameObject.AddComponent<Knockout>();
        ko.head = head; ko.armL = arms[0]; ko.armR = arms[1];
        ko.stars = stars.gameObject; ko.label = text.gameObject;
        stars.gameObject.SetActive(false);
        text.gameObject.SetActive(false);
    }

    static Transform Picture(Transform parent, string file, Vector3 pos, float height)
    {
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/RunwayRaid/Art/" + file + ".png");
        var m = new Material(Shader.Find("Unlit/Transparent"));
        m.mainTexture = tex;
        AssetDatabase.CreateAsset(m, AssetDatabase.GenerateUniqueAssetPath("Assets/" + file + ".mat"));
        var t = Joint(parent, file, pos.x, pos.y, pos.z);
        var size = V(height * tex.width / tex.height, height, 1);
        Shape(t, PrimitiveType.Quad, V(0, 0, -.005f), size, m);
        Shape(t, PrimitiveType.Quad, V(0, 0, .005f), size, m).localRotation = Quaternion.Euler(0, 180, 0);
        return t;
    }

    static void Signs()
    {
        var group = new GameObject("GoldenStaticSigns").transform;
        for (int i = 1; i <= 5; i++)
            Picture(group, "sign" + i, V(3.5f, .8f, i * 2 - 1), 1.1f).localRotation = Quaternion.Euler(0, 90, 0);

        var pole = new GameObject("GoldenStaticFlag").transform;
        pole.position = V(-3, 1.6f, 9);
        var cloth = Joint(pole, "Cloth", 0, 0, 0);
        Picture(cloth, "flag", V(.6f, 0, 0), 1.4f);
        cloth.gameObject.AddComponent<Sway>();

        var shamer = GameObject.Find("TestShamer");
        shamer.name = "Shamer";
        var sign = shamer.GetComponentInChildren<ShamerSign>();
        sign.GetComponent<Renderer>().enabled = false;
        Picture(null, "sign4", sign.transform.position, .9f).SetParent(sign.transform, true);
        shamer.AddComponent<ShamerBot>();
    }

    static void Player()
    {
        var root = new GameObject("Player");
        root.layer = 2;
        root.transform.position = V(-1.9f, .05f, 2);
        var body = root.AddComponent<CharacterController>();
        body.height = 1.6f;
        body.radius = .2f;
        body.center = V(0, .8f, 0);

        var head = Joint(root.transform, "Head", 0, 1.5f, 0);
        head.gameObject.tag = "MainCamera";
        head.gameObject.AddComponent<Camera>().nearClipPlane = .05f;
        head.gameObject.AddComponent<AudioListener>();

        var hands = new Transform[2];
        for (int i = 0; i < 2; i++)
        {
            hands[i] = Joint(root.transform, i == 0 ? "LeftHand" : "RightHand", i == 0 ? -.3f : .3f, 1, .3f);
            hands[i].gameObject.layer = 2;
            Shape(hands[i], PrimitiveType.Sphere, Vector3.zero, Vector3.one * .12f, black);
            hands[i].gameObject.AddComponent<GrabHand>().hand =
                i == 0 ? UnityEngine.XR.XRNode.LeftHand : UnityEngine.XR.XRNode.RightHand;
        }
        var mover = root.AddComponent<ArmMover>();
        mover.head = head; mover.left = hands[0]; mover.right = hands[1];
    }
}
