using UnityEngine;

public static class RadkanVillageDetails
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BuildVillageDetails()
    {
        if (GameObject.Find("Radkan asphalt village street") != null) return;
        var asphalt = new Color(0.16f, 0.17f, 0.17f);
        var wall = new Color(0.62f, 0.53f, 0.40f);
        var roof = new Color(0.25f, 0.22f, 0.18f);
        var glass = new Color(0.20f, 0.34f, 0.38f);
        var trim = new Color(0.27f, 0.22f, 0.17f);

        // پوشاندن مسیر خاکی قبلی با خیابان آسفالته واقعی‌نما در محدوده مغازه‌ها.
        Make("Radkan asphalt village street", PrimitiveType.Cube,
            new Vector3(-8f, 0.12f, -40.5f), new Vector3(45f, 0.12f, 7.2f), asphalt);

        // مغازه‌های پیوسته در دو طرف خیابان، با ویترین، در و سایبان.
        for (int i = 0; i < 7; i++)
        {
            float x = -26f + i * 6f;
            foreach (int side in new int[] { -1, 1 })
            {
                float z = -40.5f + side * 6.2f;
                Make("Radkan shop wall " + i + " " + side, PrimitiveType.Cube,
                    new Vector3(x, 1.55f, z), new Vector3(5.2f, 3.1f, 4.2f), wall);
                Make("Radkan shop roof " + i + " " + side, PrimitiveType.Cube,
                    new Vector3(x, 3.18f, z), new Vector3(5.45f, 0.22f, 4.45f), roof);
                Make("Radkan shop fascia " + i + " " + side, PrimitiveType.Cube,
                    new Vector3(x, 2.55f, z - side * 2.13f), new Vector3(4.5f, 0.48f, 0.12f), trim);
                Make("Radkan shop glass " + i + " " + side, PrimitiveType.Cube,
                    new Vector3(x - 0.55f, 1.45f, z - side * 2.14f), new Vector3(2.35f, 1.55f, 0.07f), glass);
                Make("Radkan shop door " + i + " " + side, PrimitiveType.Cube,
                    new Vector3(x + 1.55f, 1.15f, z - side * 2.16f), new Vector3(0.82f, 2.25f, 0.09f), trim);
                Make("Radkan shop awning " + i + " " + side, PrimitiveType.Cube,
                    new Vector3(x, 2.45f, z - side * 2.55f), new Vector3(4.8f, 0.12f, 0.9f),
                    i % 2 == 0 ? new Color(0.63f, 0.22f, 0.12f) : new Color(0.72f, 0.62f, 0.38f));
            }
        }

        // نیسان آبی پارک‌شده کنار مغازه‌های سمت شمال خیابان.
        var nissan = new GameObject("Blue Nissan pickup parked in Radkan");
        nissan.transform.SetPositionAndRotation(new Vector3(-2f, 0.12f, -34.2f), Quaternion.Euler(0f, 180f, 0f));
        Part(nissan, "cab and body", new Vector3(0f, 0.65f, 0f), new Vector3(1.72f, 0.55f, 3.7f), new Color(0.035f, 0.22f, 0.62f));
        Part(nissan, "cab roof", new Vector3(0f, 1.38f, -0.72f), new Vector3(1.62f, 1.0f, 1.55f), new Color(0.035f, 0.22f, 0.62f));
        Part(nissan, "windshield", new Vector3(0f, 1.48f, -1.51f), new Vector3(1.35f, 0.66f, 0.06f), glass);
        Part(nissan, "cargo bed", new Vector3(0f, 1.02f, 1.02f), new Vector3(1.65f, 0.16f, 1.35f), trim);
        for (int side = -1; side <= 1; side += 2)
        for (int axle = -1; axle <= 1; axle += 2)
        {
            var wheel = Part(nissan, "wheel", new Vector3(side * 0.88f, 0.45f, axle * 1.18f),
                new Vector3(0.56f, 0.18f, 0.56f), new Color(0.05f, 0.05f, 0.05f), PrimitiveType.Cylinder);
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        }

        // تراکتور آبی با چرخ‌های بزرگ عقب، کوچک جلو و حرکت رفت‌وبرگشتی در خیابان.
        var tractor = new GameObject("Radkan moving blue tractor");
        tractor.transform.SetPositionAndRotation(new Vector3(-29f, 0.12f, -42.1f), Quaternion.Euler(0f, 90f, 0f));
        var blue = new Color(0.045f, 0.20f, 0.58f);
        var black = new Color(0.045f, 0.05f, 0.05f);
        Part(tractor, "engine hood", new Vector3(0f, 0.9f, -0.65f), new Vector3(1.0f, 0.78f, 1.45f), blue);
        Part(tractor, "rear body", new Vector3(0f, 0.92f, 0.55f), new Vector3(1.25f, 0.8f, 0.9f), blue);
        Part(tractor, "seat", new Vector3(0f, 1.35f, 0.48f), new Vector3(0.42f, 0.16f, 0.42f), black);
        Part(tractor, "exhaust", new Vector3(-0.25f, 1.55f, -0.78f), new Vector3(0.09f, 0.85f, 0.09f), black);
        Part(tractor, "front grille", new Vector3(0f, 0.92f, -1.4f), new Vector3(0.72f, 0.42f, 0.06f), black);
        for (int side = -1; side <= 1; side += 2)
        {
            var rear = Part(tractor, "large rear tire", new Vector3(side * 0.72f, 0.65f, 0.58f),
                new Vector3(1.0f, 0.28f, 1.0f), black, PrimitiveType.Cylinder);
            rear.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            var front = Part(tractor, "small front tire", new Vector3(side * 0.63f, 0.43f, -1.0f),
                new Vector3(0.62f, 0.22f, 0.62f), black, PrimitiveType.Cylinder);
            front.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        }
        tractor.AddComponent<RadkanTractorTraffic>().Configure(
            new Vector3(-29f, 0.12f, -42.1f), new Vector3(9f, 0.12f, -42.1f), 3f);
    }

    private static GameObject Make(string name, PrimitiveType type, Vector3 position, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = scale;
        var renderer = go.GetComponent<Renderer>();
        if (renderer) renderer.material.color = color;
        return go;
    }

    private static GameObject Part(GameObject root, string name, Vector3 local, Vector3 scale, Color color,
        PrimitiveType type = PrimitiveType.Cube)
    {
        var part = Make(root.name + " • " + name, type, root.transform.position + root.transform.rotation * local, scale, color);
        part.transform.SetParent(root.transform, true);
        return part;
    }
}

public class RadkanTractorTraffic : MonoBehaviour
{
    private Vector3 startPoint;
    private Vector3 endPoint;
    private float speed;
    private bool returning;

    public void Configure(Vector3 start, Vector3 end, float movementSpeed)
    {
        startPoint = start;
        endPoint = end;
        speed = Mathf.Max(0.1f, movementSpeed);
        transform.position = startPoint;
    }

    private void Update()
    {
        Vector3 target = returning ? startPoint : endPoint;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        if (Vector3.Distance(transform.position, target) < 0.08f) returning = !returning;
    }
}