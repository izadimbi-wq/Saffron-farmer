using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class FarmBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BuildWorld()
    {
        if (Object.FindFirstObjectByType<FirstPersonTouchController>() != null) return;

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.66f, 0.65f, 0.56f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.69f, 0.70f, 0.61f);
        RenderSettings.fogDensity = 0.0035f;

        var sun = new GameObject("Radkan Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

        Make("Ground • Radkan soil", PrimitiveType.Cube, new Vector3(0, -0.55f, 12), new Vector3(110, 1, 100), new Color(0.48f, 0.36f, 0.23f));
        BuildPond();
        BuildCanalAndRoad();
        BuildField();
        BuildFence();
        BuildWorkerRoom();
        BuildPlayer();
    }

    private static Material Mat(Color color)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        var m = new Material(shader);
        m.color = color;
        return m;
    }

    private static GameObject Make(string name, PrimitiveType type, Vector3 pos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = scale;
        var renderer = go.GetComponent<Renderer>();
        if (renderer) renderer.material = Mat(color);
        return go;
    }

    private static void BuildPond()
    {
        // حوض با کف در عمق ۶ متر و چهار دیواره پیرامونی، بدون مسدودکردن سطح آب.
        var bank = new Color(0.39f, 0.35f, 0.28f);
        Make("Pond bed • 20m x 50m", PrimitiveType.Cube, new Vector3(20, -5.75f, 20), new Vector3(22, 0.5f, 52), bank);
        Make("Pond west bank", PrimitiveType.Cube, new Vector3(9, -3f, 20), new Vector3(1f, 6f, 52f), bank);
        Make("Pond east bank", PrimitiveType.Cube, new Vector3(31, -3f, 20), new Vector3(1f, 6f, 52f), bank);
        Make("Pond north bank", PrimitiveType.Cube, new Vector3(20, -3f, -6), new Vector3(22f, 6f, 1f), bank);
        Make("Pond south bank", PrimitiveType.Cube, new Vector3(20, -3f, 46), new Vector3(22f, 6f, 1f), bank);
        Make("Pond water", PrimitiveType.Cube, new Vector3(20, -0.25f, 20), new Vector3(20, 0.12f, 50), new Color(0.10f, 0.39f, 0.49f));
        for (int x = 9; x <= 31; x += 2)
        {
            Make("Pond edge stone", PrimitiveType.Cube, new Vector3(x, 0.05f, -6), new Vector3(1.7f, 0.25f, 0.6f), new Color(0.48f, 0.45f, 0.38f));
            Make("Pond edge stone", PrimitiveType.Cube, new Vector3(x, 0.05f, 46), new Vector3(1.7f, 0.25f, 0.6f), new Color(0.48f, 0.45f, 0.38f));
        }
    }

    private static void BuildCanalAndRoad()
    {
        Make("Dirt road", PrimitiveType.Cube, new Vector3(0, -0.02f, -13), new Vector3(100, 0.12f, 5), new Color(0.35f, 0.29f, 0.21f));
        Make("Water channel", PrimitiveType.Cube, new Vector3(0, 0.02f, -8), new Vector3(100, 0.18f, 0.8f), new Color(0.16f, 0.43f, 0.49f));
        Make("Channel branch", PrimitiveType.Cube, new Vector3(10, 0.03f, -2), new Vector3(0.8f, 0.18f, 12), new Color(0.16f, 0.43f, 0.49f));
        Make("Water gate • pond branch", PrimitiveType.Cube, new Vector3(10, 0.4f, -3), new Vector3(1.1f, 1.0f, 0.18f), new Color(0.25f, 0.22f, 0.17f)).AddComponent<FarmInteraction>();
    }

    private static void BuildField()
    {
        Make("Saffron field", PrimitiveType.Cube, new Vector3(-23, -0.08f, 23), new Vector3(28, 0.2f, 42), new Color(0.39f, 0.28f, 0.18f));
        for (int row = 0; row < 14; row++)
        for (int col = 0; col < 10; col++)
        {
            float x = -35f + col * 2.5f;
            float z = 5f + row * 2.7f;
            var plant = Make("Saffron foliage", PrimitiveType.Sphere, new Vector3(x, 0.22f, z), new Vector3(0.22f, 0.55f, 0.18f), new Color(0.26f, 0.39f, 0.18f));
            plant.transform.rotation = Quaternion.Euler(0, (row * 17 + col * 23) % 50, 12);
            if ((row + col) % 4 == 0)
                Make("Saffron flower", PrimitiveType.Sphere, new Vector3(x, 0.49f, z), new Vector3(0.19f, 0.13f, 0.19f), new Color(0.55f, 0.22f, 0.56f));
        }
    }

    private static void BuildFence()
    {
        var wood = new Color(0.28f, 0.22f, 0.15f);
        for (int x = -48; x <= 48; x += 4)
        {
            Make("Fence post", PrimitiveType.Cube, new Vector3(x, 0.8f, -3), new Vector3(0.18f, 1.6f, 0.18f), wood);
            Make("Fence post", PrimitiveType.Cube, new Vector3(x, 0.8f, 48), new Vector3(0.18f, 1.6f, 0.18f), wood);
        }
        Make("Fence rail north", PrimitiveType.Cube, new Vector3(0, 1.15f, -3), new Vector3(96, 0.12f, 0.12f), wood);
        Make("Fence rail south", PrimitiveType.Cube, new Vector3(0, 1.15f, 48), new Vector3(96, 0.12f, 0.12f), wood);
        Make("Entrance gate", PrimitiveType.Cube, new Vector3(0, 0.9f, -3), new Vector3(3.2f, 1.7f, 0.16f), new Color(0.31f, 0.23f, 0.14f)).AddComponent<FarmInteraction>();
    }

    private static void BuildWorkerRoom()
    {
        // اتاق ۱۰ × ۴ متر؛ دیوارهای مستقل و ورودی باز در ضلع جنوبی.
        var wall = new Color(0.39f, 0.36f, 0.31f);
        var mud = new Color(0.61f, 0.48f, 0.31f);
        Make("Interior floor", PrimitiveType.Cube, new Vector3(-13, 0.08f, -1), new Vector3(9.7f, 0.16f, 3.7f), mud);
        Make("North wall", PrimitiveType.Cube, new Vector3(-13, 1.5f, -3), new Vector3(10, 3, 0.2f), wall);
        Make("West wall", PrimitiveType.Cube, new Vector3(-18, 1.5f, -1), new Vector3(0.2f, 3, 4), wall);
        Make("East wall", PrimitiveType.Cube, new Vector3(-8, 1.5f, -1), new Vector3(0.2f, 3, 4), wall);
        Make("South wall left", PrimitiveType.Cube, new Vector3(-17, 1.5f, 1), new Vector3(2, 3, 0.2f), wall);
        Make("South wall right", PrimitiveType.Cube, new Vector3(-9, 1.5f, 1), new Vector3(2, 3, 0.2f), wall);
        Make("South wall lintel", PrimitiveType.Cube, new Vector3(-13, 2.8f, 1), new Vector3(2, 0.4f, 0.2f), wall);
        Make("South window", PrimitiveType.Cube, new Vector3(-13, 2.05f, 1.02f), new Vector3(1.6f, 0.9f, 0.04f), new Color(0.28f, 0.58f, 0.65f));
        Make("Kitchen cabinet", PrimitiveType.Cube, new Vector3(-9.1f, 0.75f, -0.1f), new Vector3(1.5f, 1.2f, 0.7f), new Color(0.40f, 0.25f, 0.14f));
        Make("Kitchen sink", PrimitiveType.Cube, new Vector3(-9.1f, 1.4f, -0.1f), new Vector3(0.75f, 0.12f, 0.55f), new Color(0.65f, 0.68f, 0.66f));
        Make("Wood stove", PrimitiveType.Cube, new Vector3(-9.1f, 0.65f, -2.2f), new Vector3(0.9f, 1.25f, 0.9f), new Color(0.19f, 0.16f, 0.13f));
        Make("Stove fire", PrimitiveType.Sphere, new Vector3(-9.1f, 0.8f, -1.72f), new Vector3(0.28f, 0.3f, 0.08f), new Color(1f, 0.32f, 0.04f));
    }

    private static void BuildPlayer()
    {
        var player = new GameObject("First Person Farmer");
        player.transform.position = new Vector3(-2, 1.2f, -20);
        var cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.32f;
        cc.center = new Vector3(0, 0.9f, 0);
        var cameraRoot = new GameObject("Player Camera");
        cameraRoot.transform.SetParent(player.transform);
        cameraRoot.transform.localPosition = new Vector3(0, 1.55f, 0);
        var camera = cameraRoot.AddComponent<Camera>();
        camera.fieldOfView = 78f;
        camera.tag = "MainCamera";
        camera.tag = "MainCamera";
        cameraRoot.AddComponent<AudioListener>();
        player.AddComponent<FirstPersonTouchController>().SetCamera(cameraRoot.transform);
    }
}
