using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;

public static class FarmBootstrap
{
    private static readonly Dictionary<Color32, Material> MaterialCache = new Dictionary<Color32, Material>();
    private static GameObject FarmerVehicleRoot;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BuildWorld()
    {
        if (Object.FindFirstObjectByType<FirstPersonTouchController>() != null) return;

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.66f, 0.65f, 0.56f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.73f, 0.66f, 0.53f);
        RenderSettings.fogDensity = 0.0035f;
        RenderSettings.ambientIntensity = 1.05f;

        var sun = new GameObject("Radkan Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.25f;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.72f;
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

        var ground = Make("Ground • Radkan soil", PrimitiveType.Cube, new Vector3(0, -0.55f, 8), new Vector3(110, 1, 120), Color.white);
        ApplySurface(ground, new Color(0.25f, 0.18f, 0.11f), new Color(0.62f, 0.47f, 0.30f), 41, new Vector2(18, 18));
        BuildPond();
        BuildCanalAndRoad();
        BuildArrivalRouteAndVillage();
        BuildLocalShepherdFlock();
        BuildDryRadkanLandscape();
        BuildField();
        BuildFence();
        BuildWorkerRoom();
        BuildFarmerVehicle();
        BuildPlayer();
    }

    private static Material Mat(Color color)
    {
        var key = (Color32)color;
        if (MaterialCache.TryGetValue(key, out var cached)) return cached;
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        var m = new Material(shader);
        m.color = color;
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.18f);
        MaterialCache[key] = m;
        return m;
    }

    private static Texture2D MakeNoiseTexture(Color dark, Color light, int seed, int size = 128)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGB24, true);
        texture.name = "Generated farm surface";
        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Bilinear;
        var pixels = new Color[size * size];
        var random = new System.Random(seed);
        var noise = new float[16 * 16];
        for (int i = 0; i < noise.Length; i++) noise[i] = (float)random.NextDouble();
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float gx = x * 15f / (size - 1);
            float gy = y * 15f / (size - 1);
            int x0 = Mathf.FloorToInt(gx), y0 = Mathf.FloorToInt(gy);
            int x1 = Mathf.Min(x0 + 1, 15), y1 = Mathf.Min(y0 + 1, 15);
            float fx = gx - x0, fy = gy - y0;
            float a = Mathf.Lerp(noise[y0 * 16 + x0], noise[y0 * 16 + x1], fx);
            float b = Mathf.Lerp(noise[y1 * 16 + x0], noise[y1 * 16 + x1], fx);
            float n = Mathf.Lerp(a, b, fy);
            pixels[y * size + x] = Color.Lerp(dark, light, Mathf.Clamp01(0.18f + n * 0.72f));
        }
        texture.SetPixels(pixels);
        texture.Apply(true, true);
        return texture;
    }

    private static void ApplySurface(GameObject target, Color dark, Color light, int seed, Vector2 tiling)
    {
        var renderer = target.GetComponent<Renderer>();
        if (!renderer) return;
        var material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
        material.color = Color.white;
        material.mainTexture = MakeNoiseTexture(dark, light, seed);
        material.mainTextureScale = tiling;
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.08f);
        renderer.material = material;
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
        // استخر ۲۰×۵۰ متر با عمق ۶ متر، فنس فلزی پیرامونی و ماهی آزاد رودخانه‌ای.
        var bank = new Color(0.39f, 0.35f, 0.28f);
        var fence = new Color(0.22f, 0.25f, 0.25f);
        Make("Pond bed • 20m x 50m", PrimitiveType.Cube, new Vector3(20, -5.75f, 20), new Vector3(22, 0.5f, 52), bank);
        Make("Pond west bank", PrimitiveType.Cube, new Vector3(9, -3f, 20), new Vector3(1f, 6f, 52f), bank);
        Make("Pond east bank", PrimitiveType.Cube, new Vector3(31, -3f, 20), new Vector3(1f, 6f, 52f), bank);
        Make("Pond south bank", PrimitiveType.Cube, new Vector3(20, -3f, -6), new Vector3(22f, 6f, 1f), bank);
        Make("Pond north bank", PrimitiveType.Cube, new Vector3(20, -3f, 46), new Vector3(22f, 6f, 1f), bank);
        var water = Make("Pond water", PrimitiveType.Cube, new Vector3(20, -0.25f, 20), new Vector3(20, 0.12f, 50), new Color(0.10f, 0.39f, 0.49f));
        var waterMaterial = water.GetComponent<Renderer>().material;
        if (waterMaterial.HasProperty("_Smoothness")) waterMaterial.SetFloat("_Smoothness", 0.88f);

        // فنس فلزی دور تا دور استخر؛ ورودی آب از ضلع جنوبی و دروازه دسترسی در ضلع شمالی.
        for (int x = 9; x <= 31; x += 2)
        {
            if (x < 18 || x > 22)
                Make("Pond fence post south", PrimitiveType.Cube, new Vector3(x, 0.85f, -6), new Vector3(0.10f, 1.7f, 0.10f), fence);
            if (x < 18 || x > 22)
                Make("Pond fence post north", PrimitiveType.Cube, new Vector3(x, 0.85f, 46), new Vector3(0.10f, 1.7f, 0.10f), fence);
        }
        for (int z = -4; z <= 44; z += 2)
        {
            Make("Pond fence post west", PrimitiveType.Cube, new Vector3(9, 0.85f, z), new Vector3(0.10f, 1.7f, 0.10f), fence);
            Make("Pond fence post east", PrimitiveType.Cube, new Vector3(31, 0.85f, z), new Vector3(0.10f, 1.7f, 0.10f), fence);
        }
        Make("Pond fence south rail left", PrimitiveType.Cube, new Vector3(13.75f, 0.55f, -6), new Vector3(9.5f, 0.07f, 0.07f), fence);
        Make("Pond fence south rail right", PrimitiveType.Cube, new Vector3(26.25f, 0.55f, -6), new Vector3(9.5f, 0.07f, 0.07f), fence);
        Make("Pond fence south upper left", PrimitiveType.Cube, new Vector3(13.75f, 1.35f, -6), new Vector3(9.5f, 0.07f, 0.07f), fence);
        Make("Pond fence south upper right", PrimitiveType.Cube, new Vector3(26.25f, 1.35f, -6), new Vector3(9.5f, 0.07f, 0.07f), fence);
        Make("Pond fence north lower left", PrimitiveType.Cube, new Vector3(13.75f, 0.55f, 46), new Vector3(9.5f, 0.07f, 0.07f), fence);
        Make("Pond fence north lower right", PrimitiveType.Cube, new Vector3(26.25f, 0.55f, 46), new Vector3(9.5f, 0.07f, 0.07f), fence);
        Make("Pond fence north upper left", PrimitiveType.Cube, new Vector3(13.75f, 1.35f, 46), new Vector3(9.5f, 0.07f, 0.07f), fence);
        Make("Pond fence north upper right", PrimitiveType.Cube, new Vector3(26.25f, 1.35f, 46), new Vector3(9.5f, 0.07f, 0.07f), fence);
        Make("Pond fence west lower", PrimitiveType.Cube, new Vector3(9, 0.55f, 20), new Vector3(0.07f, 0.07f, 52f), fence);
        Make("Pond fence west upper", PrimitiveType.Cube, new Vector3(9, 1.35f, 20), new Vector3(0.07f, 0.07f, 52f), fence);
        Make("Pond fence east lower", PrimitiveType.Cube, new Vector3(31, 0.55f, 20), new Vector3(0.07f, 0.07f, 52f), fence);
        Make("Pond fence east upper", PrimitiveType.Cube, new Vector3(31, 1.35f, 20), new Vector3(0.07f, 0.07f, 52f), fence);
        var gate = Make("Pond access gate • north side", PrimitiveType.Cube, new Vector3(20f, 0.85f, 46), new Vector3(2.5f, 1.6f, 0.10f), fence);
        gate.AddComponent<FarmInteraction>();

        for (int i = 0; i < 9; i++)
        {
            var ripple = Make("Water surface ripple", PrimitiveType.Cube, new Vector3(12 + i * 2.1f, -0.185f, 8 + (i % 3) * 11), new Vector3(1.2f, 0.008f, 0.035f), new Color(0.32f, 0.62f, 0.66f));
            ripple.GetComponent<Collider>().enabled = false;
        }
        for (int x = 9; x <= 31; x += 2)
        {
            Make("Pond edge stone • south", PrimitiveType.Cube, new Vector3(x, 0.05f, -6), new Vector3(1.7f, 0.25f, 0.6f), new Color(0.48f, 0.45f, 0.38f));
            Make("Pond edge stone • north", PrimitiveType.Cube, new Vector3(x, 0.05f, 46), new Vector3(1.7f, 0.25f, 0.6f), new Color(0.48f, 0.45f, 0.38f));
        }

        // ماهی‌های آزاد رودخانه‌ای در عمق‌های متفاوت؛ حرکت آرام و حلقه‌ای در محدوده استخر.
        var fishColors = new Color[] {
            new Color(0.48f, 0.53f, 0.52f), new Color(0.57f, 0.60f, 0.55f),
            new Color(0.39f, 0.46f, 0.48f), new Color(0.66f, 0.59f, 0.45f)
        };
        for (int i = 0; i < 8; i++)
        {
            var fishRoot = new GameObject("River fish " + (i + 1));
            fishRoot.transform.position = new Vector3(15.5f + (i % 4) * 3f, -1.2f - (i % 3) * 1.1f, 10 + (i / 4) * 18f);
            var body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            body.name = "Fish body";
            body.transform.SetParent(fishRoot.transform, false);
            body.transform.localScale = new Vector3(0.18f, 0.22f, 0.72f);
            body.GetComponent<Renderer>().material = Mat(fishColors[i % fishColors.Length]);
            body.GetComponent<Collider>().enabled = false;
            var tail = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            tail.name = "Fish tail";
            tail.transform.SetParent(fishRoot.transform, false);
            tail.transform.localPosition = new Vector3(0f, 0f, -0.39f);
            tail.transform.localScale = new Vector3(0.07f, 0.26f, 0.24f);
            tail.GetComponent<Renderer>().material = Mat(fishColors[i % fishColors.Length]);
            tail.GetComponent<Collider>().enabled = false;

            var dorsal = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dorsal.name = "Fish dorsal fin";
            dorsal.transform.SetParent(fishRoot.transform, false);
            dorsal.transform.localPosition = new Vector3(0f, 0.115f, 0.02f);
            dorsal.transform.localScale = new Vector3(0.055f, 0.13f, 0.22f);
            dorsal.GetComponent<Renderer>().material = Mat(fishColors[i % fishColors.Length]);
            dorsal.GetComponent<Collider>().enabled = false;

            for (int side = -1; side <= 1; side += 2)
            {
                var eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                eye.name = "Fish eye";
                eye.transform.SetParent(fishRoot.transform, false);
                eye.transform.localPosition = new Vector3(side * 0.085f, 0.045f, 0.22f);
                eye.transform.localScale = new Vector3(0.045f, 0.045f, 0.045f);
                eye.GetComponent<Renderer>().material = Mat(new Color(0.025f, 0.025f, 0.022f));
                eye.GetComponent<Collider>().enabled = false;

                var pectoral = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                pectoral.name = "Fish pectoral fin";
                pectoral.transform.SetParent(fishRoot.transform, false);
                pectoral.transform.localPosition = new Vector3(side * 0.105f, -0.035f, 0.02f);
                pectoral.transform.localScale = new Vector3(0.11f, 0.035f, 0.19f);
                pectoral.transform.localRotation = Quaternion.Euler(0f, side * 24f, side * 18f);
                pectoral.GetComponent<Renderer>().material = Mat(fishColors[i % fishColors.Length]);
                pectoral.GetComponent<Collider>().enabled = false;
            }

            var swim = fishRoot.AddComponent<PondFishSwim>();
            swim.Initialize(fishRoot.transform.position, 2.5f + (i % 3), 4f + (i % 2) * 2f, 0.28f + (i % 3) * 0.08f, i * 0.8f);
        }
    }

        private static void BuildCanalAndRoad()
    {
        // جهت زمین: شرق-غرب. کانال از جنوب، کنار جاده خاکی، به سمت شمال و استخر می‌آید.
        // محور شمال در صحنه Unity برابر +Z و جنوب برابر -Z است.
        var earth = new Color(0.35f, 0.29f, 0.21f);
        var bank = new Color(0.46f, 0.38f, 0.27f);
        var water = new Color(0.16f, 0.43f, 0.49f);

        // جاده خاکی در جنوب زمین، امتداد شرقی-غربی؛ کانال از کنار جاده به شمال می‌رود.
        Make("South dirt access road • east-west", PrimitiveType.Cube,
            new Vector3(0, -0.02f, -39), new Vector3(100, 0.12f, 5), earth);

        // کانال روباز در امتداد جنوب به شمال؛ در انتها به استخر اصلی متصل می‌شود.
        Make("Open irrigation canal • south to north", PrimitiveType.Cube,
            new Vector3(20, 0.02f, -22), new Vector3(0.8f, 0.18f, 30), water);
        Make("Canal bank west", PrimitiveType.Cube,
            new Vector3(19.45f, 0.12f, -22), new Vector3(0.18f, 0.35f, 30), bank);
        Make("Canal bank east", PrimitiveType.Cube,
            new Vector3(20.55f, 0.12f, -22), new Vector3(0.18f, 0.35f, 30), bank);

        // ورودی آب از سمت جنوب و دریچه کنترل پیش از ورود به استخر در شمال.
        Make("Canal south intake", PrimitiveType.Cube,
            new Vector3(20, 0.03f, -36.5f), new Vector3(1.0f, 0.2f, 1.0f), water);
        Make("Water gate • pond inlet north", PrimitiveType.Cube,
            new Vector3(20, 0.48f, -8), new Vector3(1.1f, 1.0f, 0.18f), new Color(0.25f, 0.22f, 0.17f)).AddComponent<FarmInteraction>();
    }

    private static void BuildArrivalRouteAndVillage()
    {
        // مسیر نمایشی ورود از جاده اصلی، روستا، جاده خاکی و پل کانال تا اتاقک.
        var asphalt = new Color(0.20f, 0.21f, 0.20f);
        var villageWall = new Color(0.62f, 0.53f, 0.40f);
        var roof = new Color(0.25f, 0.22f, 0.18f);
        Make("Chenarān–Quchan main road • cinematic approach", PrimitiveType.Cube,
            new Vector3(-18f, -0.02f, -48f), new Vector3(100f, 0.16f, 4.5f), asphalt);
        // میدان ورودی رادکان و ماکت کوچک برج تاریخی نجومی رادکان در مرکز آن.
        var roundabout = Make("Radkan village entrance roundabout", PrimitiveType.Cylinder,
            new Vector3(-18f, 0.035f, -48f), new Vector3(11.5f, 0.07f, 11.5f), new Color(0.48f, 0.40f, 0.29f));
        roundabout.GetComponent<Collider>().enabled = false;
        Make("Radkan roundabout central plinth", PrimitiveType.Cylinder,
            new Vector3(-18f, 0.28f, -48f), new Vector3(3.0f, 0.42f, 3.0f), new Color(0.58f, 0.52f, 0.41f));
        var towerBrick = new Color(0.58f, 0.39f, 0.25f);
        var towerShadow = new Color(0.34f, 0.24f, 0.17f);
        // ماکت یادمانی با بدنه استوانه‌ای آجری، حلقه‌های تزئینی و کلاهک مخروطی.
        Make("Radkan astronomical tower miniature body", PrimitiveType.Cylinder,
            new Vector3(-18f, 1.55f, -48f), new Vector3(1.05f, 2.55f, 1.05f), towerBrick);
        Make("Radkan tower miniature lower stone band", PrimitiveType.Cylinder,
            new Vector3(-18f, 0.48f, -48f), new Vector3(1.18f, 0.18f, 1.18f), towerShadow);
        Make("Radkan tower miniature upper decorative band", PrimitiveType.Cylinder,
            new Vector3(-18f, 2.55f, -48f), new Vector3(1.12f, 0.14f, 1.12f), new Color(0.68f, 0.49f, 0.31f));
        Make("Radkan tower miniature crown", PrimitiveType.Cylinder,
            new Vector3(-18f, 3.05f, -48f), new Vector3(1.22f, 0.92f, 1.22f), towerShadow);
        Make("Radkan tower miniature top finial", PrimitiveType.Sphere,
            new Vector3(-18f, 3.58f, -48f), new Vector3(0.16f, 0.16f, 0.16f), new Color(0.70f, 0.57f, 0.34f));
        // تابلو کوچک معرفی بنای میدان.
        var towerLabel = new GameObject("Radkan astronomical tower monument label");
        towerLabel.transform.position = new Vector3(-18f, 0.92f, -46.45f);
        towerLabel.transform.rotation = Quaternion.identity;
        var labelText = towerLabel.AddComponent<TextMesh>();
        labelText.text = "برج نجومی رادکان";
        labelText.anchor = TextAnchor.MiddleCenter;
        labelText.alignment = TextAlignment.Center;
        labelText.characterSize = 0.12f;
        labelText.fontSize = 48;
        labelText.color = new Color(0.22f, 0.16f, 0.10f);
        labelText.richText = false;
        Make("Radkan village road", PrimitiveType.Cube,
            new Vector3(-8f, -0.01f, -42.5f), new Vector3(34f, 0.14f, 3.6f), earthColor());
        // چند حجم ساده برای ایجاد حس عبور از روستا؛ بعداً با عکس‌های واقعی جایگزین می‌شوند.
        Vector3[] homes =
        {
            new Vector3(-24f, 0f, -35f), new Vector3(-15f, 0f, -34f),
            new Vector3(-4f, 0f, -35f), new Vector3(5f, 0f, -34f)
        };
        for (int i = 0; i < homes.Length; i++)
        {
            var house = Make("Radkan village house " + (i + 1), PrimitiveType.Cube,
                homes[i] + new Vector3(0f, 1.35f, 0f), new Vector3(5.5f, 2.7f, 4.8f), villageWall);
            Make("Radkan village roof " + (i + 1), PrimitiveType.Cube,
                homes[i] + new Vector3(0f, 2.85f, 0f), new Vector3(5.9f, 0.3f, 5.2f), roof);
        }
        // جاده خاکی از روستا به سمت زمین و پل کوچک روی کانال.
        Make("Farm dirt track • village to bridge", PrimitiveType.Cube,
            new Vector3(14f, 0.01f, -41f), new Vector3(22f, 0.16f, 3.4f), new Color(0.43f, 0.34f, 0.23f));
        Make("Canal crossing bridge deck", PrimitiveType.Cube,
            new Vector3(20f, 0.22f, -37.2f), new Vector3(4.0f, 0.42f, 3.2f), new Color(0.48f, 0.46f, 0.40f));
        Make("Bridge side parapet west", PrimitiveType.Cube,
            new Vector3(18.15f, 0.72f, -37.2f), new Vector3(0.18f, 0.72f, 3.2f), new Color(0.38f, 0.38f, 0.34f));
        Make("Bridge side parapet east", PrimitiveType.Cube,
            new Vector3(21.85f, 0.72f, -37.2f), new Vector3(0.18f, 0.72f, 3.2f), new Color(0.38f, 0.38f, 0.34f));
        // تابلو مزرعه شاهگلی کنار پل، رو به خودرویی که از روستا وارد می‌شود.
        var signPost = new Color(0.20f, 0.16f, 0.11f);
        var signBoard = new Color(0.18f, 0.30f, 0.17f);
        Make("Shahgoli farm sign post left", PrimitiveType.Cube,
            new Vector3(23.1f, 1.15f, -39.1f), new Vector3(0.13f, 2.3f, 0.13f), signPost);
        Make("Shahgoli farm sign post right", PrimitiveType.Cube,
            new Vector3(23.1f, 1.15f, -37.2f), new Vector3(0.13f, 2.3f, 0.13f), signPost);
        Make("Shahgoli saffron farm sign board", PrimitiveType.Cube,
            new Vector3(23.1f, 2.05f, -38.15f), new Vector3(0.18f, 1.05f, 2.15f), signBoard);
        var signTextObject = new GameObject("Shahgoli farm sign • Persian lettering");
        signTextObject.transform.position = new Vector3(22.98f, 2.05f, -38.15f);
        signTextObject.transform.rotation = Quaternion.Euler(0f, -90f, 0f);
        var signText = signTextObject.AddComponent<TextMesh>();
        signText.text = "مزرعه زعفران شاهگلی";
        signText.anchor = TextAnchor.MiddleCenter;
        signText.alignment = TextAlignment.Center;
        signText.characterSize = 0.16f;
        signText.fontSize = 64;
        signText.color = new Color(1f, 0.91f, 0.58f);
        signText.richText = false;
        signTextObject.transform.localScale = new Vector3(1f, 1f, 1f);
        Make("Farm inner track • bridge to worker room", PrimitiveType.Cube,
            new Vector3(15f, 0.015f, 5f), new Vector3(3.2f, 0.13f, 82f), new Color(0.43f, 0.34f, 0.23f));
    }


    private static void BuildLocalShepherdFlock()
    {
        // گله محلی در حاشیه ابتدای جاده خاکی؛ مسیر عبور خودرو باز می‌ماند.
        var wool = new Color(0.78f, 0.73f, 0.62f);
        var woolDark = new Color(0.57f, 0.52f, 0.43f);
        var hide = new Color(0.48f, 0.34f, 0.22f);
        var black = new Color(0.12f, 0.11f, 0.10f);
        var dogCoat = new Color(0.66f, 0.55f, 0.39f);
        var cloth = new Color(0.43f, 0.31f, 0.20f);
        var groundY = 0.08f;

        // گله در سمت حاشیه‌ای جاده، نه وسط مسیر خودرو.
        Vector3[] sheepSpots =
        {
            new Vector3(5.2f, groundY, -44.4f), new Vector3(6.6f, groundY, -45.1f),
            new Vector3(8.0f, groundY, -44.3f), new Vector3(9.4f, groundY, -45.0f),
            new Vector3(10.8f, groundY, -44.2f), new Vector3(6.0f, groundY, -46.1f),
            new Vector3(7.5f, groundY, -46.3f), new Vector3(9.0f, groundY, -46.1f),
            new Vector3(10.5f, groundY, -46.0f)
        };
        for (int i = 0; i < sheepSpots.Length; i++)
        {
            var root = new GameObject("Radkan local sheep " + (i + 1));
            root.transform.position = sheepSpots[i];
            root.transform.rotation = Quaternion.Euler(0f, (i * 37f) % 360f, 0f);
            var coat = (i % 4 == 0) ? woolDark : wool;
            var body = Make("Sheep wool body", PrimitiveType.Sphere, root.transform.position + new Vector3(0f, 0.48f, 0f), new Vector3(0.82f, 0.62f, 1.12f), coat);
            body.transform.SetParent(root.transform, true);
            var head = Make("Sheep head", PrimitiveType.Sphere, root.transform.position + new Vector3(0f, 0.53f, -0.61f), new Vector3(0.34f, 0.38f, 0.42f), hide);
            head.transform.SetParent(root.transform, true);
            for (int leg = 0; leg < 4; leg++)
            {
                float sx = (leg % 2 == 0) ? -0.24f : 0.24f;
                float sz = (leg < 2) ? -0.34f : 0.34f;
                var limb = Make("Sheep leg", PrimitiveType.Cylinder, root.transform.position + new Vector3(sx, 0.19f, sz), new Vector3(0.085f, 0.20f, 0.085f), hide);
                limb.transform.SetParent(root.transform, true);
            }
            var ear = Make("Sheep ear", PrimitiveType.Sphere, root.transform.position + new Vector3(0.22f, 0.68f, -0.68f), new Vector3(0.20f, 0.08f, 0.13f), hide);
            ear.transform.SetParent(root.transform, true);
            foreach (var col in root.GetComponentsInChildren<Collider>()) col.enabled = false;
        }

        // سگ گله در کنار گوسفندان، رو به مسیر ورودی.
        var dog = new GameObject("Radkan shepherd dog");
        dog.transform.position = new Vector3(4.0f, groundY, -44.9f);
        var dogBody = Make("Shepherd dog body", PrimitiveType.Capsule, dog.transform.position + new Vector3(0f, 0.38f, 0f), new Vector3(0.48f, 0.34f, 0.88f), dogCoat);
        dogBody.transform.SetParent(dog.transform, true);
        var dogHead = Make("Shepherd dog head", PrimitiveType.Sphere, dog.transform.position + new Vector3(0f, 0.62f, -0.48f), new Vector3(0.42f, 0.38f, 0.42f), dogCoat);
        dogHead.transform.SetParent(dog.transform, true);
        var dogTail = Make("Shepherd dog tail", PrimitiveType.Cylinder, dog.transform.position + new Vector3(0f, 0.58f, 0.47f), new Vector3(0.10f, 0.28f, 0.10f), dogCoat);
        dogTail.transform.localRotation = Quaternion.Euler(45f, 0f, 0f);
        dogTail.transform.SetParent(dog.transform, true);
        foreach (var col in dog.GetComponentsInChildren<Collider>()) col.enabled = false;

        // الاغ چوپان با گوش‌های بلند و بار کوچک روی پشت.
        var donkey = new GameObject("Shepherd donkey");
        donkey.transform.position = new Vector3(12.0f, groundY, -45.1f);
        var donkeyBody = Make("Donkey body", PrimitiveType.Capsule, donkey.transform.position + new Vector3(0f, 0.70f, 0f), new Vector3(0.72f, 0.58f, 1.30f), new Color(0.48f, 0.43f, 0.36f));
        donkeyBody.transform.SetParent(donkey.transform, true);
        var donkeyHead = Make("Donkey head", PrimitiveType.Capsule, donkey.transform.position + new Vector3(0f, 1.03f, -0.72f), new Vector3(0.40f, 0.42f, 0.48f), new Color(0.43f, 0.38f, 0.32f));
        donkeyHead.transform.SetParent(donkey.transform, true);
        for (int side = -1; side <= 1; side += 2)
        {
            var ear = Make("Donkey long ear", PrimitiveType.Capsule, donkey.transform.position + new Vector3(side * 0.16f, 1.58f, -0.70f), new Vector3(0.12f, 0.34f, 0.13f), new Color(0.36f, 0.30f, 0.25f));
            ear.transform.SetParent(donkey.transform, true);
        }
        for (int leg = 0; leg < 4; leg++)
        {
            float sx = (leg % 2 == 0) ? -0.23f : 0.23f;
            float sz = (leg < 2) ? -0.40f : 0.40f;
            var limb = Make("Donkey leg", PrimitiveType.Cylinder, donkey.transform.position + new Vector3(sx, 0.32f, sz), new Vector3(0.11f, 0.32f, 0.11f), new Color(0.36f, 0.31f, 0.27f));
            limb.transform.SetParent(donkey.transform, true);
        }
        var saddle = Make("Donkey woven saddle", PrimitiveType.Cube, donkey.transform.position + new Vector3(0f, 1.12f, 0.05f), new Vector3(0.78f, 0.13f, 0.78f), new Color(0.55f, 0.25f, 0.12f));
        saddle.transform.SetParent(donkey.transform, true);
        foreach (var col in donkey.GetComponentsInChildren<Collider>()) col.enabled = false;

        // چوپان با لباس محلی ساده، شلوار، سرپوش و چوب‌دستی.
        var shepherd = new GameObject("Radkan local shepherd");
        shepherd.transform.position = new Vector3(13.8f, groundY, -44.7f);
        shepherd.transform.rotation = Quaternion.Euler(0f, 205f, 0f);
        var torso = Make("Shepherd traditional coat", PrimitiveType.Capsule, shepherd.transform.position + new Vector3(0f, 0.93f, 0f), new Vector3(0.58f, 0.70f, 0.34f), cloth);
        torso.transform.SetParent(shepherd.transform, true);
        var headMan = Make("Shepherd head", PrimitiveType.Sphere, shepherd.transform.position + new Vector3(0f, 1.82f, 0f), new Vector3(0.34f, 0.40f, 0.34f), new Color(0.55f, 0.38f, 0.27f));
        headMan.transform.SetParent(shepherd.transform, true);
        var turban = Make("Shepherd head wrap", PrimitiveType.Sphere, shepherd.transform.position + new Vector3(0f, 2.06f, 0f), new Vector3(0.38f, 0.20f, 0.38f), new Color(0.72f, 0.68f, 0.56f));
        turban.transform.SetParent(shepherd.transform, true);
        for (int side = -1; side <= 1; side += 2)
        {
            var leg = Make("Shepherd trousers leg", PrimitiveType.Cylinder, shepherd.transform.position + new Vector3(side * 0.17f, 0.34f, 0f), new Vector3(0.15f, 0.38f, 0.16f), new Color(0.25f, 0.23f, 0.20f));
            leg.transform.SetParent(shepherd.transform, true);
            var arm = Make("Shepherd coat sleeve", PrimitiveType.Capsule, shepherd.transform.position + new Vector3(side * 0.39f, 1.02f, 0.02f), new Vector3(0.15f, 0.42f, 0.15f), cloth);
            arm.transform.localRotation = Quaternion.Euler(0f, 0f, side * 18f);
            arm.transform.SetParent(shepherd.transform, true);
        }
        var staff = Make("Shepherd wooden staff", PrimitiveType.Cylinder, shepherd.transform.position + new Vector3(0.56f, 0.95f, 0.05f), new Vector3(0.045f, 0.95f, 0.045f), new Color(0.28f, 0.18f, 0.10f));
        staff.transform.SetParent(shepherd.transform, true);
        foreach (var col in shepherd.GetComponentsInChildren<Collider>()) col.enabled = false;
    }

    private static void BuildDryRadkanLandscape()
    {
        // پیرامون رادکان خشک و نیمه‌بیابانی است؛ سبزینگی فقط در باغ‌ها و چند درخت پراکنده دیده می‌شود.
        var drySoil = new Color(0.57f, 0.46f, 0.33f);
        var paleSoil = new Color(0.68f, 0.57f, 0.42f);
        var scrub = new Color(0.39f, 0.34f, 0.22f);
        var trunk = new Color(0.30f, 0.21f, 0.13f);
        var mutedCanopy = new Color(0.31f, 0.35f, 0.20f);

        // بافت خاک خشک و شن‌ریزه در حاشیه مسیر؛ بدون چمن‌زار یا پوشش سبز پیوسته.
        Vector3[] bareGround =
        {
            new Vector3(-38f, -0.035f, -42f), new Vector3(34f, -0.035f, -42f),
            new Vector3(-32f, -0.035f, -20f), new Vector3(36f, -0.035f, -16f),
            new Vector3(34f, -0.035f, 12f), new Vector3(-42f, -0.035f, 5f)
        };
        for (int i = 0; i < bareGround.Length; i++)
        {
            var patch = Make("Dry bare earth patch " + i, PrimitiveType.Cube,
                bareGround[i], new Vector3(19f, 0.035f, 15f), (i % 2 == 0) ? drySoil : paleSoil);
        }

        // بوته‌های کوتاه و تنک بیابانی در فاصله از جاده.
        Vector3[] scrubPositions =
        {
            new Vector3(-31f, 0f, -47f), new Vector3(-35f, 0f, -25f),
            new Vector3(32f, 0f, -29f), new Vector3(39f, 0f, -5f),
            new Vector3(-39f, 0f, 17f), new Vector3(34f, 0f, 31f),
            new Vector3(-31f, 0f, 43f), new Vector3(39f, 0f, 54f),
            new Vector3(-44f, 0f, 59f), new Vector3(27f, 0f, 66f)
        };
        for (int i = 0; i < scrubPositions.Length; i++)
        {
            var bush = Make("Sparse dry desert shrub " + i, PrimitiveType.Sphere,
                scrubPositions[i] + new Vector3(0f, 0.20f, 0f),
                new Vector3(0.65f, 0.32f, 0.72f), scrub);
        }

        // چند درخت پراکنده و دو لکه کوچک باغی؛ تاج‌ها کم‌حجم و سبز زیتونی کم‌رنگ هستند.
        Vector3[] treePositions =
        {
            new Vector3(-29f, 0f, -30f), new Vector3(-8f, 0f, -29f),
            new Vector3(9f, 0f, -31f), new Vector3(31f, 0f, 4f),
            new Vector3(-40f, 0f, 37f), new Vector3(35f, 0f, 61f)
        };
        for (int i = 0; i < treePositions.Length; i++)
        {
            Make("Scattered Radkan tree trunk " + i, PrimitiveType.Cylinder,
                treePositions[i] + new Vector3(0f, 1.15f, 0f),
                new Vector3(0.20f, 1.15f, 0.20f), trunk);
            Make("Scattered Radkan tree canopy " + i, PrimitiveType.Sphere,
                treePositions[i] + new Vector3(0f, 2.45f, 0f),
                new Vector3(1.35f, 0.95f, 1.25f), mutedCanopy);
        }

        // باغ‌های کوچک و محدود در حاشیه روستا؛ ردیف‌های درخت با فاصله زیاد.
        Vector3[] orchardTrees =
        {
            new Vector3(-21f, 0f, -24f), new Vector3(-16f, 0f, -24f),
            new Vector3(-11f, 0f, -24f), new Vector3(-21f, 0f, -18f),
            new Vector3(-16f, 0f, -18f), new Vector3(-11f, 0f, -18f)
        };
        for (int i = 0; i < orchardTrees.Length; i++)
        {
            Make("Radkan orchard tree trunk " + i, PrimitiveType.Cylinder,
                orchardTrees[i] + new Vector3(0f, 1.0f, 0f),
                new Vector3(0.16f, 1.0f, 0.16f), trunk);
            Make("Radkan orchard tree canopy " + i, PrimitiveType.Sphere,
                orchardTrees[i] + new Vector3(0f, 2.15f, 0f),
                new Vector3(1.05f, 0.78f, 1.0f), mutedCanopy);
        }
    }

    private static Color earthColor() => new Color(0.43f, 0.34f, 0.23f);

    private static void BuildField()
    {
        var field = Make("Saffron field", PrimitiveType.Cube, new Vector3(-23, -0.08f, 23), new Vector3(28, 0.2f, 42), Color.white);
        ApplySurface(field, new Color(0.22f, 0.13f, 0.08f), new Color(0.50f, 0.34f, 0.20f), 73, new Vector2(12, 20));
        for (int row = 0; row < 14; row++)
        for (int col = 0; col < 10; col++)
        {
            float x = -35f + col * 2.5f;
            float z = 5f + row * 2.7f;
            var leafTone = ((row + col) % 3 == 0) ? new Color(0.20f, 0.34f, 0.15f) : new Color(0.29f, 0.43f, 0.20f);
            var plant = Make("Saffron foliage", PrimitiveType.Capsule, new Vector3(x, 0.22f, z), new Vector3(0.075f, 0.34f, 0.075f), leafTone);
            plant.transform.rotation = Quaternion.Euler(0, (row * 17 + col * 23) % 50, 8);
            if ((row + col) % 4 == 0)
                Make("Saffron flower", PrimitiveType.Sphere, new Vector3(x, 0.49f, z), new Vector3(0.15f, 0.10f, 0.15f), new Color(0.55f, 0.22f, 0.56f));
        }
    }

    private static void BuildFence()
    {
        // مرز تقریبی چندضلعی بر اساس تصویر هوایی کاربر؛ ابعاد صرفاً مقیاس نمونه Unity هستند.
        // شمال +Z، جنوب -Z، شرق +X، غرب -X.
        var metal = new Color(0.25f, 0.28f, 0.27f);
        Vector3[] boundary =
        {
            new Vector3(-38f, 0f, -49f),
            new Vector3(34f, 0f, -49f),
            new Vector3(46f, 0f, -24f),
            new Vector3(43f, 0f, 48f),
            new Vector3(23f, 0f, 76f),
            new Vector3(-29f, 0f, 70f),
            new Vector3(-43f, 0f, 23f)
        };

        for (int edge = 0; edge < boundary.Length; edge++)
        {
            Vector3 a = boundary[edge];
            Vector3 b = boundary[(edge + 1) % boundary.Length];
            Vector3 delta = b - a;
            float length = delta.magnitude;
            Vector3 direction = delta.normalized;
            int postCount = Mathf.Max(1, Mathf.CeilToInt(length / 4f));
            bool southEdge = edge == 0;

            for (int i = 0; i <= postCount; i++)
            {
                float t = i / (float)postCount;
                Vector3 p = Vector3.Lerp(a, b, t);
                Make("Farm boundary fence post", PrimitiveType.Cube,
                    new Vector3(p.x, 0.9f, p.z), new Vector3(0.16f, 1.8f, 0.16f), metal);
            }

            // دروازه ۳٫۲ متری در ضلع جنوبی؛ ریل‌ها در دهانه قطع می‌شوند.
            int railPieces = Mathf.CeilToInt(length / 3f);
            for (int i = 0; i < railPieces; i++)
            {
                float t0 = i / (float)railPieces;
                float t1 = (i + 1) / (float)railPieces;
                float tm = (t0 + t1) * 0.5f;
                Vector3 mid = Vector3.Lerp(a, b, tm);
                if (southEdge && Mathf.Abs(mid.x - (-2f)) < 2.2f) continue;

                Vector3 p0 = Vector3.Lerp(a, b, t0);
                Vector3 p1 = Vector3.Lerp(a, b, t1);
                Vector3 center = (p0 + p1) * 0.5f;
                var railLow = Make("Farm boundary lower rail", PrimitiveType.Cube,
                    new Vector3(center.x, 0.55f, center.z),
                    new Vector3((p1 - p0).magnitude, 0.07f, 0.07f), metal);
                railLow.transform.rotation = Quaternion.FromToRotation(Vector3.right, direction);
                var railHigh = Make("Farm boundary upper rail", PrimitiveType.Cube,
                    new Vector3(center.x, 1.35f, center.z),
                    new Vector3((p1 - p0).magnitude, 0.07f, 0.07f), metal);
                railHigh.transform.rotation = Quaternion.FromToRotation(Vector3.right, direction);
            }
        }

        var entrance = Make("Farm entrance gate • south", PrimitiveType.Cube,
            new Vector3(-2f, 0.95f, -49f), new Vector3(3.2f, 1.7f, 0.14f),
            new Color(0.31f, 0.23f, 0.14f));
        entrance.AddComponent<FarmInteraction>();
    }

        private static void BuildWorkerRoom()
    {
        // اتاق ۱۰×۴ متر در شمال‌غربی استخر؛ درِ فلزی در شرق و پنجره جنوبی رو به آب.
        // مرکز اتاق در غرب (x کمتر از 9) و شمال (z بیشتر از 46) است.
        var offset = new Vector3(15f, 0f, 53f);
        GameObject RoomMake(string n, PrimitiveType t, Vector3 p, Vector3 s, Color col)
            => Make(n, t, p + offset, s, col);

        var wall = new Color(0.31f, 0.29f, 0.25f);
        var mud = new Color(0.62f, 0.49f, 0.33f);
        var darkMetal = new Color(0.12f, 0.14f, 0.15f);
        var glass = new Color(0.34f, 0.61f, 0.68f);

        RoomMake("Earthen floor • 10m x 4m", PrimitiveType.Cube, new Vector3(-13, 0.08f, -1), new Vector3(9.7f, 0.16f, 3.7f), mud);
        RoomMake("North wall • earthen plaster", PrimitiveType.Cube, new Vector3(-13, 1.5f, -3), new Vector3(10, 3, 0.2f), wall);
        RoomMake("West wall • earthen plaster", PrimitiveType.Cube, new Vector3(-18, 1.5f, -1), new Vector3(0.2f, 3, 4), wall);
        RoomMake("South wall left", PrimitiveType.Cube, new Vector3(-15.9f, 1.5f, 1), new Vector3(4.2f, 3, 0.2f), wall);
        RoomMake("South wall right", PrimitiveType.Cube, new Vector3(-9.2f, 1.5f, 1), new Vector3(2.4f, 3, 0.2f), wall);
        RoomMake("East wall north pier", PrimitiveType.Cube, new Vector3(-8, 1.5f, -2.45f), new Vector3(0.2f, 3, 1.1f), wall);
        RoomMake("East wall south pier", PrimitiveType.Cube, new Vector3(-8, 1.5f, 0.45f), new Vector3(0.2f, 3, 1.1f), wall);
        RoomMake("East wall lintel", PrimitiveType.Cube, new Vector3(-8, 2.85f, -1), new Vector3(0.2f, 0.3f, 1.6f), wall);

        var eastDoor = RoomMake("East metal door", PrimitiveType.Cube, new Vector3(-7.91f, 1.0f, -1), new Vector3(0.08f, 2.0f, 0.96f), darkMetal);
        eastDoor.AddComponent<FarmInteraction>();
        var upperGlass = RoomMake("Door upper glass", PrimitiveType.Cube, Vector3.zero, new Vector3(0.05f, 0.78f, 0.88f), glass);
        upperGlass.transform.SetParent(eastDoor.transform, false);
        upperGlass.transform.localPosition = new Vector3(0.055f, 0.58f, 0f);
        upperGlass.GetComponent<Collider>().enabled = false;
        var padlock = RoomMake("Door padlock", PrimitiveType.Cube, Vector3.zero, new Vector3(0.08f, 0.22f, 0.12f), new Color(0.68f, 0.57f, 0.25f));
        padlock.transform.SetParent(eastDoor.transform, false);
        padlock.transform.localPosition = new Vector3(0.08f, -0.18f, 0.39f);
        padlock.GetComponent<Collider>().enabled = false;

        RoomMake("South window glass • pond view", PrimitiveType.Cube, new Vector3(-13, 1.95f, 1.02f), new Vector3(1.9f, 1.55f, 0.05f), glass);
        RoomMake("South window sill", PrimitiveType.Cube, new Vector3(-13, 1.12f, 1.08f), new Vector3(2.15f, 0.12f, 0.28f), mud);

        // اتاق اصلی در غرب و دو فضای خدماتی ۲×۱٫۷ و ۲×۲ متر در سمت راست ورودی.
        RoomMake("Utility partition north", PrimitiveType.Cube, new Vector3(-10.2f, 1.35f, -2.75f), new Vector3(0.12f, 2.7f, 0.5f), mud);
        RoomMake("Utility partition middle", PrimitiveType.Cube, new Vector3(-10.2f, 1.35f, -1.0f), new Vector3(0.12f, 2.7f, 0.5f), mud);
        RoomMake("Utility partition south", PrimitiveType.Cube, new Vector3(-10.2f, 1.35f, 0.7f), new Vector3(0.12f, 2.7f, 0.5f), mud);
        RoomMake("WC and storage divider", PrimitiveType.Cube, new Vector3(-9.1f, 1.2f, -1.05f), new Vector3(2.0f, 2.4f, 0.12f), mud);
        RoomMake("WC door", PrimitiveType.Cube, new Vector3(-10.13f, 1.0f, -2.05f), new Vector3(0.06f, 2.0f, 0.72f), darkMetal).AddComponent<FarmInteraction>();
        RoomMake("Storage door", PrimitiveType.Cube, new Vector3(-10.13f, 1.0f, 0.05f), new Vector3(0.06f, 2.0f, 0.72f), darkMetal).AddComponent<FarmInteraction>();
        RoomMake("WC floor • 2m x 1.7m", PrimitiveType.Cube, new Vector3(-9.1f, 0.19f, -2.05f), new Vector3(1.8f, 0.08f, 1.65f), new Color(0.48f, 0.48f, 0.43f));
        RoomMake("Storage floor • 2m x 2m", PrimitiveType.Cube, new Vector3(-9.1f, 0.19f, 0.0f), new Vector3(1.8f, 0.08f, 1.85f), new Color(0.48f, 0.40f, 0.30f));

        RoomMake("Kitchen cabinet", PrimitiveType.Cube, new Vector3(-11.1f, 0.72f, -0.05f), new Vector3(2.0f, 1.1f, 0.62f), new Color(0.35f, 0.22f, 0.13f));
        RoomMake("Kitchen worktop", PrimitiveType.Cube, new Vector3(-11.1f, 1.3f, -0.05f), new Vector3(2.05f, 0.12f, 0.68f), new Color(0.55f, 0.52f, 0.44f));
        RoomMake("Kitchen sink", PrimitiveType.Cube, new Vector3(-11.1f, 1.39f, -0.05f), new Vector3(0.7f, 0.08f, 0.48f), new Color(0.68f, 0.71f, 0.69f));
        RoomMake("Wood stove", PrimitiveType.Cube, new Vector3(-17.0f, 0.62f, -2.15f), new Vector3(0.9f, 1.2f, 0.85f), new Color(0.16f, 0.14f, 0.12f));
        RoomMake("Stove fire", PrimitiveType.Sphere, new Vector3(-16.52f, 0.78f, -2.15f), new Vector3(0.08f, 0.28f, 0.3f), new Color(1f, 0.28f, 0.025f));
        RoomMake("Bitumen roof", PrimitiveType.Cube, new Vector3(-13, 3.08f, -1), new Vector3(10.2f, 0.18f, 4.2f), new Color(0.12f, 0.12f, 0.11f));
    }

    private static void BuildFarmerVehicle()
    {
        // خودروی سفید MVM X22 Pro IE کشاورز؛ جلوی درِ شرقی اتاقک، رو به در پارک شده است.
        // محور طولی خودرو شرق-غرب است؛ جلوی خودرو به سمت غرب و درِ شرقی اتاق قرار دارد.
        Vector3 center = new Vector3(11.7f, 0f, 52f);
        Color pearlWhite = new Color(0.88f, 0.89f, 0.87f);
        Color glass = new Color(0.12f, 0.19f, 0.22f);
        Color rubber = new Color(0.045f, 0.048f, 0.05f);
        Color trim = new Color(0.18f, 0.19f, 0.18f);

        Quaternion carFacing = Quaternion.Euler(0f, 90f, 0f);
        var vehicleRoot = new GameObject("MVM X22 Pro IE • vehicle");
        FarmerVehicleRoot = vehicleRoot;
        vehicleRoot.transform.SetPositionAndRotation(center, carFacing);
        GameObject CarPart(string name, PrimitiveType type, Vector3 local, Vector3 scale, Color color)
        {
            var part = Make("MVM X22 Pro IE • " + name, type, center + carFacing * local, scale, color);
            part.transform.SetParent(vehicleRoot.transform, true);
            return part;
        }

        CarPart("lower body", PrimitiveType.Cube, new Vector3(0f, 0.72f, 0f), new Vector3(1.78f, 0.62f, 4.18f), pearlWhite);
        CarPart("hood", PrimitiveType.Cube, new Vector3(0f, 1.02f, -1.42f), new Vector3(1.72f, 0.22f, 1.05f), pearlWhite);
        CarPart("roof", PrimitiveType.Cube, new Vector3(0f, 1.63f, 0.18f), new Vector3(1.55f, 0.18f, 2.0f), pearlWhite);
        CarPart("front windshield", PrimitiveType.Cube, new Vector3(0f, 1.36f, -0.91f), new Vector3(1.48f, 0.52f, 0.07f), glass);
        CarPart("rear windshield", PrimitiveType.Cube, new Vector3(0f, 1.36f, 1.22f), new Vector3(1.42f, 0.48f, 0.07f), glass);
        CarPart("left side windows", PrimitiveType.Cube, new Vector3(-0.79f, 1.38f, 0.12f), new Vector3(0.045f, 0.43f, 1.75f), glass);
        CarPart("right side windows", PrimitiveType.Cube, new Vector3(0.79f, 1.38f, 0.12f), new Vector3(0.045f, 0.43f, 1.75f), glass);
        CarPart("large black diamond front grille", PrimitiveType.Cube, new Vector3(0f, 0.79f, -2.115f), new Vector3(1.20f, 0.55f, 0.055f), new Color(0.055f, 0.062f, 0.065f));
        CarPart("lower front air intake", PrimitiveType.Cube, new Vector3(0f, 0.49f, -2.19f), new Vector3(1.22f, 0.16f, 0.07f), new Color(0.07f, 0.075f, 0.078f));
        CarPart("silver lower bumper trim", PrimitiveType.Cube, new Vector3(0f, 0.37f, -2.18f), new Vector3(1.30f, 0.055f, 0.07f), new Color(0.62f, 0.64f, 0.62f));
        CarPart("front bumper", PrimitiveType.Cube, new Vector3(0f, 0.48f, -2.13f), new Vector3(1.78f, 0.18f, 0.16f), trim);
        CarPart("rear bumper", PrimitiveType.Cube, new Vector3(0f, 0.48f, 2.13f), new Vector3(1.78f, 0.18f, 0.16f), trim);

        for (int side = -1; side <= 1; side += 2)
        {
            for (int axle = -1; axle <= 1; axle += 2)
            {
                var wheel = CarPart("tire", PrimitiveType.Cylinder,
                    new Vector3(side * 0.91f, 0.48f, axle * 1.32f),
                    new Vector3(0.58f, 0.17f, 0.58f), rubber);
                wheel.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                var hub = CarPart("wheel alloy", PrimitiveType.Cylinder,
                    new Vector3(side * 1.02f, 0.48f, axle * 1.32f),
                    new Vector3(0.30f, 0.18f, 0.30f), new Color(0.55f, 0.57f, 0.56f));
                hub.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            }
            CarPart("side mirror", PrimitiveType.Cube, new Vector3(side * 0.98f, 1.38f, -0.82f),
                new Vector3(0.22f, 0.16f, 0.25f), pearlWhite);
            CarPart("slim LED daytime running lamp", PrimitiveType.Cube, new Vector3(side * 0.65f, 1.10f, -2.14f),
                new Vector3(0.48f, 0.055f, 0.045f), new Color(0.88f, 0.94f, 0.93f));
            CarPart("lower main headlamp housing", PrimitiveType.Cube, new Vector3(side * 0.66f, 0.72f, -2.16f),
                new Vector3(0.34f, 0.28f, 0.08f), new Color(0.08f, 0.09f, 0.09f));
            CarPart("lower main headlamp lens", PrimitiveType.Cube, new Vector3(side * 0.66f, 0.75f, -2.205f),
                new Vector3(0.23f, 0.13f, 0.025f), new Color(0.86f, 0.91f, 0.87f));
            CarPart("amber front indicator", PrimitiveType.Cube, new Vector3(side * 0.66f, 0.56f, -2.21f),
                new Vector3(0.25f, 0.055f, 0.025f), new Color(0.95f, 0.48f, 0.08f));
            CarPart("rear lamp", PrimitiveType.Cube, new Vector3(side * 0.66f, 0.92f, 2.13f),
                new Vector3(0.28f, 0.38f, 0.06f), new Color(0.62f, 0.08f, 0.055f));
            CarPart("black wheel arch front", PrimitiveType.Cube, new Vector3(side * 0.91f, 0.56f, -1.32f),
                new Vector3(0.12f, 0.70f, 1.12f), trim);
            CarPart("black wheel arch rear", PrimitiveType.Cube, new Vector3(side * 0.91f, 0.56f, 1.32f),
                new Vector3(0.12f, 0.70f, 1.12f), trim);
            CarPart("black side cladding", PrimitiveType.Cube, new Vector3(side * 0.91f, 0.38f, 0f),
                new Vector3(0.12f, 0.22f, 2.15f), trim);
            CarPart("side door handle front", PrimitiveType.Cube, new Vector3(side * 0.91f, 1.02f, -0.48f),
                new Vector3(0.035f, 0.055f, 0.28f), new Color(0.60f, 0.62f, 0.61f));
            CarPart("side door handle rear", PrimitiveType.Cube, new Vector3(side * 0.91f, 1.02f, 0.72f),
                new Vector3(0.035f, 0.055f, 0.28f), new Color(0.60f, 0.62f, 0.61f));
        }

        for (int side = -1; side <= 1; side += 2)
        {
            CarPart("black roof rail", PrimitiveType.Cube, new Vector3(side * 0.59f, 1.78f, 0.12f),
                new Vector3(0.075f, 0.07f, 2.25f), rubber);
            CarPart("black side step", PrimitiveType.Cube, new Vector3(side * 0.94f, 0.29f, 0.05f),
                new Vector3(0.13f, 0.10f, 1.75f), rubber);
        }
        // پلاک ساده و بدون شماره ساختگی.
        CarPart("front license plate", PrimitiveType.Cube, new Vector3(0f, 0.57f, -2.225f),
            new Vector3(0.52f, 0.12f, 0.025f), new Color(0.82f, 0.84f, 0.82f));
    }

    private static void BuildPlayer()
    {
        var player = new GameObject("First Person Farmer");
        player.transform.position = new Vector3(0f, 1.2f, -30f);
        player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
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
        cameraRoot.AddComponent<AudioListener>();
        player.AddComponent<FirstPersonTouchController>().SetCamera(cameraRoot.transform);
        var arrival = player.AddComponent<FarmArrivalIntro>();
        arrival.Configure(FarmerVehicleRoot.transform, cameraRoot.transform);
    }
}
