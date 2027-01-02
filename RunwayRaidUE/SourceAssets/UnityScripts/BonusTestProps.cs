using UnityEngine;
using UnityEditor;

public static class BonusTestProps
{
    [MenuItem("Runway Raid/Add Test Dummies")]
    static void Add()
    {
        var black = AssetDatabase.LoadAssetAtPath<Material>("Assets/JetBlack.mat");
        var gold = AssetDatabase.LoadAssetAtPath<Material>("Assets/Gold.mat");

        var scrap = Part(null, PrimitiveType.Cube, Vector3.zero, new Vector3(.12f, .02f, .05f), black);
        scrap.AddComponent<Rigidbody>();
        var prefab = PrefabUtility.SaveAsPrefabAsset(scrap, "Assets/WigScrap.prefab");
        Object.DestroyImmediate(scrap);

        var model = Part(null, PrimitiveType.Capsule, new Vector3(0, 1.3f, 3), new Vector3(.5f, .8f, .5f), black);
        model.name = "TestModel";
        var wig = Part(model.transform, PrimitiveType.Sphere, Vector3.up, new Vector3(1.2f, .6f, 1.2f), gold);
        Object.DestroyImmediate(wig.GetComponent<Collider>());
        var m = model.AddComponent<RunwayModel>();
        m.wig = wig;
        m.wigScrapPrefab = prefab;

        var shamer = Part(null, PrimitiveType.Capsule, new Vector3(-2.8f, .8f, 3), new Vector3(.5f, .8f, .5f), black);
        shamer.name = "TestShamer";
        shamer.AddComponent<Shamer>();
        var sign = Part(shamer.transform, PrimitiveType.Cube, new Vector3(.9f, .8f, 0), new Vector3(1.6f, .75f, .1f), gold);
        sign.GetComponent<Collider>().isTrigger = true;
        sign.AddComponent<ShamerSign>();

        for (int i = 0; i < 3; i++)
        {
            var rack = new GameObject("ClothingRack");
            rack.transform.position = new Vector3(-4, 0, i * 3);
            foreach (int side in new[] { -1, 1 })
                Part(rack.transform, PrimitiveType.Cube, new Vector3(0, .8f, side * .7f), new Vector3(.08f, 1.6f, .08f), gold);
            Part(rack.transform, PrimitiveType.Cube, new Vector3(0, 1.6f, 0), new Vector3(.08f, .08f, 1.5f), gold);
            rack.AddComponent<Trashable>();
        }
    }

    static GameObject Part(Transform parent, PrimitiveType type, Vector3 pos, Vector3 size, Material mat)
    {
        var g = GameObject.CreatePrimitive(type);
        g.transform.SetParent(parent);
        g.transform.localPosition = pos;
        g.transform.localScale = size;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        return g;
    }
}
