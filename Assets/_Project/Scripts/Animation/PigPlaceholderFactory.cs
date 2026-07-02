using UnityEngine;

namespace StuntPig.Integrations.Animation
{
    /// <summary>
    /// Builds a primitive placeholder pig that reads clearly as a cute stunt pig.
    /// </summary>
    public static class PigPlaceholderFactory
    {
        private static readonly Color BodyColor = new Color(1f, 0.71f, 0.76f);
        private static readonly Color SnoutColor = new Color(1f, 0.56f, 0.64f);
        private static readonly Color EarColor = new Color(0.95f, 0.5f, 0.6f);
        private static readonly Color LegColor = new Color(0.92f, 0.55f, 0.62f);
        private static readonly Color EyeColor = new Color(0.12f, 0.12f, 0.12f);

        public static PigRig Create(Transform parent)
        {
            var visual = new GameObject("PigVisual");
            visual.transform.SetParent(parent, false);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localScale = Vector3.one * 1.35f;

            var rig = visual.AddComponent<PigRig>();
            rig.PigRoot = CreateChild(visual.transform, "PigRoot");

            rig.Body = CreatePrimitive(rig.PigRoot, "Body", PrimitiveType.Capsule, BodyColor, new Vector3(0f, 0.55f, 0f), new Vector3(0.9f, 0.55f, 1.1f));
            rig.BodyRenderer = rig.Body.GetComponent<Renderer>();

            rig.Head = CreatePrimitive(rig.Body, "Head", PrimitiveType.Sphere, BodyColor, new Vector3(0f, 0.45f, 0.55f), new Vector3(0.72f, 0.72f, 0.72f));
            rig.Snout = CreatePrimitive(rig.Head, "Snout", PrimitiveType.Cube, SnoutColor, new Vector3(0f, -0.05f, 0.34f), new Vector3(0.42f, 0.28f, 0.3f));
            rig.EarLeft = CreatePrimitive(rig.Head, "Ear_L", PrimitiveType.Cube, EarColor, new Vector3(-0.28f, 0.28f, -0.05f), new Vector3(0.18f, 0.28f, 0.08f));
            rig.EarRight = CreatePrimitive(rig.Head, "Ear_R", PrimitiveType.Cube, EarColor, new Vector3(0.28f, 0.28f, -0.05f), new Vector3(0.18f, 0.28f, 0.08f));

            CreatePrimitive(rig.Head, "Eye_L", PrimitiveType.Sphere, EyeColor, new Vector3(-0.14f, 0.08f, 0.28f), new Vector3(0.1f, 0.1f, 0.1f));
            CreatePrimitive(rig.Head, "Eye_R", PrimitiveType.Sphere, EyeColor, new Vector3(0.14f, 0.08f, 0.28f), new Vector3(0.1f, 0.1f, 0.1f));

            rig.Tail = CreatePrimitive(rig.Body, "Tail", PrimitiveType.Cylinder, EarColor, new Vector3(0f, 0.15f, -0.62f), new Vector3(0.12f, 0.18f, 0.12f));
            rig.Tail.localRotation = Quaternion.Euler(70f, 0f, 0f);

            rig.Legs = new[]
            {
                CreatePrimitive(rig.Body, "Leg_FL", PrimitiveType.Cylinder, LegColor, new Vector3(-0.28f, -0.42f, 0.28f), new Vector3(0.14f, 0.22f, 0.14f)),
                CreatePrimitive(rig.Body, "Leg_FR", PrimitiveType.Cylinder, LegColor, new Vector3(0.28f, -0.42f, 0.28f), new Vector3(0.14f, 0.22f, 0.14f)),
                CreatePrimitive(rig.Body, "Leg_BL", PrimitiveType.Cylinder, LegColor, new Vector3(-0.28f, -0.42f, -0.28f), new Vector3(0.14f, 0.22f, 0.14f)),
                CreatePrimitive(rig.Body, "Leg_BR", PrimitiveType.Cylinder, LegColor, new Vector3(0.28f, -0.42f, -0.28f), new Vector3(0.14f, 0.22f, 0.14f))
            };

            CreatePrimitive(visual.transform, "Shadow", PrimitiveType.Cylinder, new Color(0f, 0f, 0f, 0.25f), new Vector3(0f, 0.01f, 0f), new Vector3(1.1f, 0.02f, 1.1f));

            return rig;
        }

        private static Transform CreateChild(Transform parent, string name)
        {
            var child = new GameObject(name);
            child.transform.SetParent(parent, false);
            return child.transform;
        }

        private static Transform CreatePrimitive(
            Transform parent,
            string name,
            PrimitiveType type,
            Color color,
            Vector3 localPosition,
            Vector3 localScale)
        {
            var primitive = GameObject.CreatePrimitive(type);
            primitive.name = name;
            primitive.transform.SetParent(parent, false);
            primitive.transform.localPosition = localPosition;
            primitive.transform.localScale = localScale;

            var collider = primitive.GetComponent<Collider>();
            if (collider != null)
            {
                Object.Destroy(collider);
            }

            var renderer = primitive.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material = CreateMaterial(color);
            }

            return primitive.transform;
        }

        private static Material CreateMaterial(Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            if (shader == null)
            {
                shader = Shader.Find("Diffuse");
            }

            var material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}