// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - the hologram matrix landing world, ported piece by piece from BuildStreet() in the
// C++ Renderer.cpp: glowing core, ring of pillars, floating cubes, blocks, the fruit store, trees, cars,
// the truck and the fences. The look stays the same, as Xi asked; richer graphics are only for quests.
//
// The C++ world is right-handed and Unity is left-handed, so every position has its Z flipped, and
// rotations about X and Y change sign (rotations about Z keep theirs).
using UnityEngine;

namespace XiWorld
{
    public enum PieceMesh { Cube, Sphere, Cylinder }

    public static class LandingWorld
    {
        public const float FloorSize = 240f;

        static Vector3 P(float x, float y, float z) => new Vector3(x, y, -z);

        // C++ radians (roll-pitch-yaw on X, Y, Z) to Unity degrees with the handedness flip.
        static Quaternion R(float rx, float ry, float rz) =>
            Quaternion.Euler(-rx * Mathf.Rad2Deg, -ry * Mathf.Rad2Deg, rz * Mathf.Rad2Deg);

        public static GameObject Build(Transform parent)
        {
            var root = new GameObject("Landing World (hologram matrix)");
            root.transform.SetParent(parent, false);

            BuildFloor(root.transform);
            BuildSolidScene(root.transform);
            BuildStore(root.transform);
            BuildTrees(root.transform);
            BuildCars(root.transform);
            BuildFences(root.transform);
            return root;
        }

        static void BuildFloor(Transform root)
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);   // 10 x 10 m, has a MeshCollider
            floor.name = "Floor grid";
            floor.transform.SetParent(root, false);
            floor.transform.localScale = new Vector3(FloorSize / 10f, 1f, FloorSize / 10f);
            var shader = XiMaterials.FloorShader != null ? XiMaterials.FloorShader : Shader.Find("Hidden/InternalErrorShader");
            var mat = new Material(shader) { name = "Xi Floor" };
            floor.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

        // Object with no pieces yet, placed like a C++ SceneObject.
        static Transform Obj(Transform root, string name, Vector3 pos, float yaw = 0f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = R(0f, yaw, 0f);
            return go.transform;
        }

        static GameObject Piece(Transform obj, Vector3 pos, Vector3 scale, Color color, bool hologram,
                                float emissive = 0f, PieceMesh mesh = PieceMesh.Cube, Quaternion? rot = null)
        {
            PrimitiveType type = mesh == PieceMesh.Sphere ? PrimitiveType.Sphere
                               : mesh == PieceMesh.Cylinder ? PrimitiveType.Cylinder : PrimitiveType.Cube;
            var go = GameObject.CreatePrimitive(type);
            go.name = mesh.ToString();
            go.transform.SetParent(obj, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = rot ?? Quaternion.identity;
            // Unity's cylinder is 2 m tall; the C++ one is 1 m.
            go.transform.localScale = mesh == PieceMesh.Cylinder ? new Vector3(scale.x, scale.y * 0.5f, scale.z) : scale;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = hologram ? XiMaterials.Hologram(color, emissive) : XiMaterials.Solid(color, emissive);
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            return go;
        }

        static void BuildSolidScene(Transform root)
        {
            void Solid(Vector3 pos, Vector3 scale, Color c, float emissive, float spin, float bob, float phase)
            {
                var o = Obj(root, "Solid", pos);
                Piece(o, Vector3.zero, scale, c, false, emissive);
                if (spin != 0f || bob != 0f)
                {
                    var sb = o.gameObject.AddComponent<SpinBob>();
                    sb.spinSpeed = spin; sb.bobAmount = bob; sb.bobPhase = phase;
                }
            }

            Solid(P(0, 1.6f, 0), Vector3.one, XiPalette.Cyan, 1.0f, 0.8f, 0.25f, 0f);   // glowing core
            for (int i = 0; i < 12; ++i)
            {
                float a = Mathf.PI * 2f * i / 12f;
                Solid(P(Mathf.Sin(a) * 14f, 3f, Mathf.Cos(a) * 14f), new Vector3(1f, 6f, 1f), XiPalette.Steel, 0f, 0f, 0f, 0f);
            }
            for (int i = 0; i < 24; ++i)
            {
                float a = Mathf.PI * 2f * i / 24f + 0.13f;
                float r = 4f + (i % 4) * 2.2f;
                float h = 0.8f + (i % 5) * 0.5f;
                float size = 0.35f + (i % 3) * 0.15f;
                float x = Mathf.Sin(a) * r;
                Solid(P(x, h, Mathf.Cos(a) * r), Vector3.one * size, (i % 2) == 1 ? XiPalette.Violet : XiPalette.Cyan,
                      0.35f, 0.4f + (i % 3) * 0.3f, 0.15f, x);
            }
            Vector3[] blocks = { P(-6, 0.5f, 8), P(7, 0.5f, 6), P(-9, 0.5f, -5), P(5, 0.5f, -9) };
            foreach (var b in blocks) Solid(b, new Vector3(2f, 1f, 2f), XiPalette.Steel, 0f, 0f, 0f, 0f);
        }

        // Fruit store facing the player's start, with its striped awning, counter, shelves, sign and crates.
        static void BuildStore(Transform root)
        {
            var s = Obj(root, "Fruit store", P(0, 0, -24));
            Color cy = XiPalette.HoloCyan, mg = XiPalette.HoloMagenta, am = XiPalette.HoloAmber;
            Piece(s, P(0, 1.6f, -2f), new Vector3(8f, 3.2f, 0.2f), cy, true);            // back wall
            Piece(s, P(-4f, 1.6f, 0f), new Vector3(0.2f, 3.2f, 4f), cy, true);           // side walls
            Piece(s, P(4f, 1.6f, 0f), new Vector3(0.2f, 3.2f, 4f), cy, true);
            Piece(s, P(0, 3.3f, 0.2f), new Vector3(8.6f, 0.2f, 4.6f), cy, true);         // roof
            for (int i = 0; i < 6; ++i)                                                    // striped awning
                Piece(s, P(-3.6f + i * 1.44f, 2.9f, 2.7f), new Vector3(1.44f, 0.08f, 1.3f), (i % 2) == 1 ? mg : cy, true,
                      0.2f, PieceMesh.Cube, R(-0.35f, 0f, 0f));
            Piece(s, P(0, 0.55f, 1.6f), new Vector3(7f, 1.1f, 0.8f), am, true);          // counter
            Piece(s, P(0, 1.0f, -1.5f), new Vector3(7.4f, 0.08f, 0.6f), am, true);       // shelves
            Piece(s, P(0, 1.8f, -1.5f), new Vector3(7.4f, 0.08f, 0.6f), am, true);
            Piece(s, P(0, 3.95f, 2.0f), new Vector3(5f, 0.8f, 0.12f), mg, true, 0.8f);   // sign

            for (int c = 0; c < 2; ++c)                                                    // fruit crates out front
            {
                float x = c == 1 ? 5.6f : -5.6f;
                var crate = Obj(root, "Crate", P(x, 0f, -20.6f), 0.2f * (c == 1 ? 1f : -1f));
                Piece(crate, P(0, 0.4f, 0), new Vector3(1f, 0.06f, 1f), am, true);
                Piece(crate, P(0, 0.05f, 0), new Vector3(1f, 0.06f, 1f), am, true);
                Piece(crate, P(-0.47f, 0.22f, 0), new Vector3(0.06f, 0.4f, 1f), am, true);
                Piece(crate, P(0.47f, 0.22f, 0), new Vector3(0.06f, 0.4f, 1f), am, true);
                Piece(crate, P(0, 0.22f, -0.47f), new Vector3(1f, 0.4f, 0.06f), am, true);
                Piece(crate, P(0, 0.22f, 0.47f), new Vector3(1f, 0.4f, 0.06f), am, true);
            }
        }

        static void BuildTrees(Transform root)
        {
            var rng = new System.Random(41);   // same trees every start
            Vector3[] spots = { P(-17, 0, -8), P(17, 0, -8), P(-18, 0, 6), P(18, 0, 6), P(-10, 0, -31), P(10, 0, -31), P(-22, 0, -20), P(22, 0, -20) };
            foreach (var t in spots)
            {
                var tree = Obj(root, "Tree", t, (float)rng.NextDouble() * Mathf.PI * 2f);
                Piece(tree, P(0, 1.3f, 0), new Vector3(0.4f, 2.6f, 0.4f), XiPalette.HoloAmber, true, 0f, PieceMesh.Cylinder);
                Piece(tree, P(0, 3.2f, 0), new Vector3(2.4f, 2.0f, 2.4f), XiPalette.HoloGreen, true, 0.1f, PieceMesh.Sphere);
                Piece(tree, P(0.7f, 3.8f, 0.3f), new Vector3(1.6f, 1.4f, 1.6f), XiPalette.HoloGreen, true, 0.1f, PieceMesh.Sphere);
                Piece(tree, P(-0.6f, 3.7f, -0.4f), new Vector3(1.7f, 1.5f, 1.7f), XiPalette.HoloGreen, true, 0.1f, PieceMesh.Sphere);
            }
        }

        static void BuildCars(Transform root)
        {
            Quaternion wheelRot = R(0f, 0f, Mathf.PI * 0.5f);
            void Car(Vector3 pos, float yaw, Color color)
            {
                var car = Obj(root, "Car", pos, yaw);
                Piece(car, P(0, 0.6f, 0), new Vector3(1.8f, 0.6f, 4f), color, true);          // body
                Piece(car, P(0, 1.15f, 0.2f), new Vector3(1.6f, 0.55f, 2f), color, true);     // cabin
                for (int w = 0; w < 4; ++w)
                    Piece(car, P((w % 2) == 1 ? 0.95f : -0.95f, 0.35f, (w / 2) == 1 ? 1.3f : -1.3f), new Vector3(0.7f, 0.25f, 0.7f),
                          XiPalette.HoloCyan, true, 0f, PieceMesh.Cylinder, wheelRot);
                Piece(car, P(-0.6f, 0.65f, -2.02f), new Vector3(0.35f, 0.15f, 0.05f), XiPalette.HoloYellow, true, 1f);   // headlights
                Piece(car, P(0.6f, 0.65f, -2.02f), new Vector3(0.35f, 0.15f, 0.05f), XiPalette.HoloYellow, true, 1f);
                Piece(car, P(-0.6f, 0.65f, 2.02f), new Vector3(0.35f, 0.15f, 0.05f), XiPalette.HoloRed, true, 1f);       // tail lights
                Piece(car, P(0.6f, 0.65f, 2.02f), new Vector3(0.35f, 0.15f, 0.05f), XiPalette.HoloRed, true, 1f);
            }
            Car(P(9f, 0f, -15f), 0.3f, XiPalette.HoloMagenta);
            Car(P(17f, 0f, -26f), 1.6f, XiPalette.HoloCyan);

            var truck = Obj(root, "Truck", P(-12f, 0f, -16f), 1.2f);
            Piece(truck, P(0, 0.55f, 0), new Vector3(2.2f, 0.3f, 6.6f), XiPalette.HoloAmber, true);        // chassis
            Piece(truck, P(0, 1.45f, -2.4f), new Vector3(2.2f, 1.6f, 1.8f), XiPalette.HoloAmber, true);    // cab
            Piece(truck, P(0, 1.9f, 1.0f), new Vector3(2.4f, 2.4f, 4.6f), XiPalette.HoloCyan, true);       // cargo box
            float[] wz = { -2.4f, 0.6f, 2.2f };
            for (int w = 0; w < 6; ++w)
                Piece(truck, P((w % 2) == 1 ? 1.15f : -1.15f, 0.45f, wz[w / 2]), new Vector3(0.9f, 0.35f, 0.9f),
                      XiPalette.HoloMagenta, true, 0f, PieceMesh.Cylinder, wheelRot);
            Piece(truck, P(-0.7f, 1.0f, -3.32f), new Vector3(0.4f, 0.2f, 0.05f), XiPalette.HoloYellow, true, 1f);
            Piece(truck, P(0.7f, 1.0f, -3.32f), new Vector3(0.4f, 0.2f, 0.05f), XiPalette.HoloYellow, true, 1f);
        }

        static void BuildFences(Transform root)
        {
            void Fence(Vector3 pos, float yaw)
            {
                var f = Obj(root, "Fence", pos, yaw);
                Piece(f, P(-1.2f, 0.6f, 0), new Vector3(0.12f, 1.2f, 0.12f), XiPalette.HoloCyan, true);
                Piece(f, P(1.2f, 0.6f, 0), new Vector3(0.12f, 1.2f, 0.12f), XiPalette.HoloCyan, true);
                Piece(f, P(0, 0.9f, 0), new Vector3(2.4f, 0.08f, 0.06f), XiPalette.HoloCyan, true, 0.2f);
                Piece(f, P(0, 0.45f, 0), new Vector3(2.4f, 0.08f, 0.06f), XiPalette.HoloCyan, true, 0.2f);
            }
            for (int i = 0; i < 3; ++i)
            {
                Fence(P(-13f + i * 2.4f, 0f, -18f), 0f);
                Fence(P(8.2f + i * 2.4f, 0f, -18f), 0f);
            }
            for (int i = 0; i < 4; ++i)
            {
                Fence(P(-14.2f, 0f, -19.2f - i * 2.4f), Mathf.PI * 0.5f);
                Fence(P(14.2f, 0f, -19.2f - i * 2.4f), Mathf.PI * 0.5f);
            }
        }
    }
}
