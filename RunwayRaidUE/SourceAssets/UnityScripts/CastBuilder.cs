using UnityEngine;
using UnityEditor;

public static class CastBuilder
{
    [MenuItem("Runway Raid/Add Full Cast")]
    static void Build()
    {
        var black = AssetDatabase.LoadAssetAtPath<Material>("Assets/JetBlack.mat");
        var gold = AssetDatabase.LoadAssetAtPath<Material>("Assets/Gold.mat");
        var file = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RunwayRaid/Models/Doll.glb");
        Object.DestroyImmediate(GameObject.Find("Shamer"));

        var doll = GameObject.Find("DollModel");
        for (int i = 0; i < 2; i++)
        {
            var copy = Object.Instantiate(doll);
            copy.name = "DollModel" + (i + 2);
            copy.transform.position = new Vector3(i == 0 ? -.65f : .65f, .5f, 2.5f + i * 1.5f);
            int n = 0;
            foreach (var t in copy.GetComponentsInChildren<Transform>(true))
                if (t.name.StartsWith("Outfit_")) t.gameObject.SetActive(n++ == i + 1);
        }

        for (int i = 0; i < 5; i++)
        {
            var root = new GameObject("StaticShamer" + (i + 1)).transform;
            root.position = new Vector3(i % 2 == 0 ? -3.5f : 3.5f, 0, 1 + i * 2);
            var body = Object.Instantiate(file, root, false).transform;
            foreach (var r in body.GetComponentsInChildren<Renderer>())
            {
                var mats = r.sharedMaterials;
                for (int k = 0; k < mats.Length; k++)
                {
                    if (mats[k].name.StartsWith("Body")) mats[k] = black;
                    else if (mats[k].name.StartsWith("Gold")) mats[k] = gold;
                }
                r.sharedMaterials = mats;
            }
            Find(body, "Wig").gameObject.SetActive(false);
            var beanie = Part(Find(body, "Head"), PrimitiveType.Sphere, new Vector3(0, .38f, -.01f), new Vector3(.4f, .2f, .38f), gold);

            var hit = root.gameObject.AddComponent<CapsuleCollider>();
            hit.center = new Vector3(0, .8f, 0);
            hit.height = 1.6f;
            hit.radius = .35f;
            root.gameObject.AddComponent<Shamer>();
            var bot = root.gameObject.AddComponent<ShamerBot>();
            bot.delay = i * 4;
            bot.legL = Find(body, "LegL");
            bot.legR = Find(body, "LegR");

            var sign = new GameObject("Sign").transform;
            sign.SetParent(root, false);
            sign.localPosition = new Vector3(.5f, 1.2f, .15f);
            var box = sign.gameObject.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(.6f, .7f, .2f);
            sign.gameObject.AddComponent<ShamerSign>();
            var art = AssetDatabase.LoadAssetAtPath<Material>("Assets/sign" + (i + 1) + ".mat");
            var size = new Vector3(.8f * art.mainTexture.width / art.mainTexture.height, .8f, 1);
            Part(sign, PrimitiveType.Quad, new Vector3(0, 0, -.005f), size, art);
            Part(sign, PrimitiveType.Quad, new Vector3(0, 0, .005f), size, art).localRotation = Quaternion.Euler(0, 180, 0);
        }

        var board = new GameObject("Scoreboard").AddComponent<TextMesh>();
        board.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        board.GetComponent<Renderer>().sharedMaterial = board.font.material;
        board.transform.position = new Vector3(0, 5.3f, 12.3f);
        board.fontSize = 60;
        board.characterSize = .055f;
        board.anchor = TextAnchor.MiddleCenter;
        board.alignment = TextAlignment.Center;
        board.color = new Color(1f, .8f, .25f);
        var match = board.gameObject.AddComponent<MatchDirector>();
        match.board = board;
        match.player = GameObject.Find("Player").transform;
    }

    static Transform Find(Transform root, string name)
    {
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t;
        return null;
    }

    static Transform Part(Transform parent, PrimitiveType type, Vector3 pos, Vector3 size, Material mat)
    {
        var g = GameObject.CreatePrimitive(type);
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = size;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        return g.transform;
    }
}
