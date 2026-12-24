using UnityEngine;
using UnityEditor;

public class PlaneBuilderEditor : EditorWindow
{
    [MenuItem("Tools/Create 20-Part 2D Plane")]
    public static void BuildPlane()
    {
        // 1. 부모 오브젝트 생성 및 물리/충돌 컴포넌트 설정
        GameObject root = new GameObject("Player_Plane");
        root.transform.position = Vector3.zero;
        root.transform.rotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;

        Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.linearDamping = 2f; // Unity 6 이상에서 경고가 뜬다면 rb.linearDamping = 2f; 로 변경
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        BoxCollider2D col = root.AddComponent<BoxCollider2D>();
        col.size = new Vector2(3.0f, 3.5f);

        // 2. 20개 파츠 데이터 정의 (이름, 도형타입, 위치, Z회전, 크기, 색상, 레이어순서)
        PartData[] parts = new PartData[]
        {
            new PartData("01_Fuselage_Main",   "Capsule",  new Vector2(0f, 0f),       0f,   new Vector2(0.6f, 2.5f),  new Color(0.6f, 0.6f, 0.65f), 2),
            new PartData("02_Nose_Cone",       "Triangle", new Vector2(0f, 1.4f),     0f,   new Vector2(0.55f, 0.8f), new Color(0.85f, 0.2f, 0.2f), 1),
            new PartData("03_Cockpit_Glass",   "Capsule",  new Vector2(0f, 0.3f),     0f,   new Vector2(0.35f, 0.9f), new Color(0.2f, 0.75f, 0.95f), 3),
            new PartData("04_Cockpit_Frame",   "Capsule",  new Vector2(0f, 0.3f),     0f,   new Vector2(0.42f, 1.0f), new Color(0.25f, 0.25f, 0.3f), 2),
            new PartData("05_Wing_Left_Main",  "Triangle", new Vector2(-1.1f, -0.1f), 75f,  new Vector2(0.8f, 2.2f),  new Color(0.55f, 0.55f, 0.6f), 0),
            new PartData("06_Wing_Right_Main", "Triangle", new Vector2(1.1f, -0.1f),  -75f, new Vector2(0.8f, 2.2f),  new Color(0.55f, 0.55f, 0.6f), 0),
            new PartData("07_Wing_Left_Flap",  "Square",   new Vector2(-1.1f, -0.55f),15f,  new Vector2(1.2f, 0.15f), new Color(0.85f, 0.2f, 0.2f), 1),
            new PartData("08_Wing_Right_Flap", "Square",   new Vector2(1.1f, -0.55f), -15f, new Vector2(1.2f, 0.15f), new Color(0.85f, 0.2f, 0.2f), 1),
            new PartData("09_Wingtip_Left",    "Capsule",  new Vector2(-2.0f, -0.3f), 0f,   new Vector2(0.15f, 0.7f), new Color(0.95f, 0.8f, 0.1f), 1),
            new PartData("10_Wingtip_Right",   "Capsule",  new Vector2(2.0f, -0.3f),  0f,   new Vector2(0.15f, 0.7f), new Color(0.95f, 0.8f, 0.1f), 1),
            new PartData("11_Tail_Left",       "Triangle", new Vector2(-0.55f, -1.1f),65f,  new Vector2(0.4f, 0.9f),  new Color(0.35f, 0.35f, 0.4f), 0),
            new PartData("12_Tail_Right",      "Triangle", new Vector2(0.55f, -1.1f), -65f, new Vector2(0.4f, 0.9f),  new Color(0.35f, 0.35f, 0.4f), 0),
            new PartData("13_Tail_Fin_Center", "Square",   new Vector2(0f, -1.0f),    0f,   new Vector2(0.1f, 0.7f),  new Color(0.85f, 0.2f, 0.2f), 3),
            new PartData("14_Engine_Left",     "Square",   new Vector2(-0.22f, -1.35f),0f,  new Vector2(0.25f, 0.3f), new Color(0.15f, 0.15f, 0.15f), 1),
            new PartData("15_Engine_Right",    "Square",   new Vector2(0.22f, -1.35f),0f,   new Vector2(0.25f, 0.3f), new Color(0.15f, 0.15f, 0.15f), 1),
            new PartData("16_Flame_Left",      "Triangle", new Vector2(-0.22f, -1.65f),180f,new Vector2(0.22f, 0.5f), new Color(1.0f, 0.5f, 0.0f), 0),
            new PartData("17_Flame_Right",     "Triangle", new Vector2(0.22f, -1.65f),180f, new Vector2(0.22f, 0.5f), new Color(1.0f, 0.5f, 0.0f), 0),
            new PartData("18_Gun_Left",        "Square",   new Vector2(-0.7f, 0.4f),  0f,   new Vector2(0.08f, 0.4f), new Color(0.15f, 0.15f, 0.15f), 1),
            new PartData("19_Gun_Right",       "Square",   new Vector2(0.7f, 0.4f),   0f,   new Vector2(0.08f, 0.4f), new Color(0.15f, 0.15f, 0.15f), 1),
            new PartData("20_Stripe_Decal",    "Square",   new Vector2(0f, -0.4f),    0f,   new Vector2(0.58f, 0.15f),new Color(0.85f, 0.2f, 0.2f), 2)
        };

        // 3. 기본 도형 스프라이트 캐싱 (코드만으로 텍스처 동적 생성)
        Sprite squareSprite = CreateBasicSprite("Square");
        Sprite triangleSprite = CreateBasicSprite("Triangle");
        Sprite capsuleSprite = CreateBasicSprite("Capsule");

        // 4. 자식 오브젝트 20개 생성 및 배치
        foreach (PartData p in parts)
        {
            GameObject partObj = new GameObject(p.name);
            partObj.transform.SetParent(root.transform);
            partObj.transform.localPosition = new Vector3(p.pos.x, p.pos.y, 0f);
            partObj.transform.localRotation = Quaternion.Euler(0f, 0f, p.rotZ);
            partObj.transform.localScale = new Vector3(p.scale.x, p.scale.y, 1f);

            SpriteRenderer sr = partObj.AddComponent<SpriteRenderer>();
            sr.color = p.color;
            sr.sortingOrder = p.orderInLayer;

            if (p.shape == "Square") sr.sprite = squareSprite;
            else if (p.shape == "Triangle") sr.sprite = triangleSprite;
            else if (p.shape == "Capsule") sr.sprite = capsuleSprite;
        }

        // Ctrl+Z (실행 취소) 지원 및 생성된 오브젝트 자동 선택
        Undo.RegisterCreatedObjectUndo(root, "Create 20-Part 2D Plane");
        Selection.activeGameObject = root;
        Debug.Log("20개 파츠로 구성된 2D 비행기가 성공적으로 생성되었습니다!");
    }

    // 외부 이미지 파일 없이 코드만으로 사각형/삼각형/캡슐 스프라이트를 생성하는 함수
    private static Sprite CreateBasicSprite(string shape)
    {
        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] colors = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float u = (float)x / (size - 1);
                float v = (float)y / (size - 1);
                bool inside = false;

                if (shape == "Square")
                {
                    inside = true;
                }
                else if (shape == "Triangle")
                {
                    float halfWidth = (1f - v) * 0.5f;
                    inside = Mathf.Abs(u - 0.5f) <= halfWidth;
                }
                else if (shape == "Capsule")
                {
                    // 상하단 반원 + 중앙 직사각형 계산
                    if (v > 0.75f)
                        inside = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.75f)) <= 0.25f;
                    else if (v < 0.25f)
                        inside = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.25f)) <= 0.25f;
                    else
                        inside = Mathf.Abs(u - 0.5f) <= 0.25f;
                }

                colors[y * size + x] = inside ? Color.white : Color.clear;
            }
        }

        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private struct PartData
    {
        public string name;
        public string shape;
        public Vector2 pos;
        public float rotZ;
        public Vector2 scale;
        public Color color;
        public int orderInLayer;

        public PartData(string name, string shape, Vector2 pos, float rotZ, Vector2 scale, Color color, int order)
        {
            this.name = name;
            this.shape = shape;
            this.pos = pos;
            this.rotZ = rotZ;
            this.scale = scale;
            this.color = color;
            this.orderInLayer = order;
        }
    }
}
