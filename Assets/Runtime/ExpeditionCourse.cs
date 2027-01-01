using System;
using System.Collections.Generic;
using UnityEngine;

namespace NexusAdventure.Runtime
{
    public sealed class ExpeditionCourse
    {
        static readonly Vector3[] RouteCheckpoints =
        {
            new Vector3(0, 1, 0),
            new Vector3(0, 1, 9)
        };

        readonly List<Material> materials = new List<Material>();

        public Vector3[] Checkpoints => (Vector3[])RouteCheckpoints.Clone();
        public CharacterController Player { get; }
        public Transform CameraRig { get; }
        public Transform Gate { get; }
        public Transform Hazard { get; }
        public IReadOnlyList<Transform> Crystals { get; }

        ExpeditionCourse(
            CharacterController player,
            Transform cameraRig,
            Transform gate,
            Transform hazard,
            List<Transform> crystals,
            List<Material> materials)
        {
            Player = player;
            CameraRig = cameraRig;
            Gate = gate;
            Hazard = hazard;
            Crystals = crystals;
            this.materials.AddRange(materials);
        }

        public static ExpeditionCourse Build(Transform root)
        {
            var course = new ExpeditionCourseBuilder(root).Build();
            return course;
        }

        public void Dispose()
        {
            foreach (var material in materials)
            {
                if (material) UnityEngine.Object.Destroy(material);
            }
            materials.Clear();
        }

        sealed class ExpeditionCourseBuilder
        {
            readonly Transform root;
            readonly List<Material> materials = new List<Material>();
            readonly List<Transform> crystals = new List<Transform>();
            Material floor, orange, blue, green, purple;

            public ExpeditionCourseBuilder(Transform root)
            {
                this.root = root;
            }

            public ExpeditionCourse Build()
            {
                floor = CreateMaterial(new Color(.12f, .22f, .29f));
                orange = CreateMaterial(new Color(.95f, .36f, .18f));
                blue = CreateMaterial(new Color(.18f, .76f, .89f));
                green = CreateMaterial(new Color(.36f, .84f, .57f));
                purple = CreateMaterial(new Color(.72f, .48f, .95f));

                Box("Start deck", new Vector3(0, -.35f, 0), new Vector3(8, .7f, 6), floor);
                Box("Stepping island A", new Vector3(-1.5f, -.25f, 4.8f), new Vector3(4, .5f, 2.1f), floor);
                Box("Stepping island B", new Vector3(1.2f, -.25f, 7.2f), new Vector3(4, .5f, 2.1f), floor);
                Box("Checkpoint deck", new Vector3(0, -.35f, 11), new Vector3(8, .7f, 6), floor);
                Box("Final deck", new Vector3(0, -.35f, 18), new Vector3(8, .7f, 6), floor);
                Box("Bridge", new Vector3(0, -.25f, 14.5f), new Vector3(2, .5f, 2), floor);
                Box("Checkpoint", new Vector3(0, .1f, 9), new Vector3(1.8f, .2f, 1.8f), green);

                var gate = Box("Locked gate", new Vector3(0, 1.4f, 17), new Vector3(8, 2.8f, .35f), purple).transform;
                var hazard = Box("Moving obstacle", new Vector3(0, .55f, 12), new Vector3(1.3f, 1.1f, 1.2f), orange).transform;
                DisableCollider(hazard.gameObject);

                AddCrystal(new Vector3(-1.5f, .65f, 4.8f));
                AddCrystal(new Vector3(1.2f, .65f, 7.2f));
                AddCrystal(new Vector3(2.8f, .65f, 11.5f));
                Box("Exit", new Vector3(0, .08f, 19.5f), new Vector3(2, .16f, 2), green);

                var actor = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                actor.name = "Explorer";
                actor.transform.SetParent(root);
                DisableCollider(actor);
                actor.GetComponent<Renderer>().sharedMaterial = blue;
                var player = actor.AddComponent<CharacterController>();
                player.height = 2;
                player.radius = .45f;
                actor.transform.position = RouteCheckpoints[0];

                var camera = new GameObject("Main Camera");
                camera.transform.SetParent(root);
                camera.tag = "MainCamera";
                camera.AddComponent<Camera>();

                var sun = new GameObject("Sun");
                sun.transform.SetParent(root);
                sun.AddComponent<Light>().type = LightType.Directional;
                sun.transform.rotation = Quaternion.Euler(45, -30, 0);

                return new ExpeditionCourse(player, camera.transform, gate, hazard, crystals, materials);
            }

            Material CreateMaterial(Color color)
            {
                var shader = Shader.Find("Standard") ?? Shader.Find("Universal Render Pipeline/Lit");
                if (!shader) throw new InvalidOperationException("Compatible shader missing");
                var material = new Material(shader) { color = color };
                materials.Add(material);
                return material;
            }

            GameObject Box(string name, Vector3 position, Vector3 scale, Material material)
            {
                var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                obj.name = name;
                obj.transform.SetParent(root);
                obj.transform.position = position;
                obj.transform.localScale = scale;
                obj.GetComponent<Renderer>().sharedMaterial = material;
                return obj;
            }

            void AddCrystal(Vector3 position)
            {
                var obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                obj.name = "Crystal " + crystals.Count;
                obj.transform.SetParent(root);
                obj.transform.position = position;
                obj.transform.localScale = new Vector3(.55f, .85f, .55f);
                obj.GetComponent<Renderer>().sharedMaterial = blue;
                DisableCollider(obj);
                crystals.Add(obj.transform);
            }

            static void DisableCollider(GameObject obj)
            {
                var collider = obj.GetComponent<Collider>();
                if (!collider) return;
                collider.enabled = false;
                UnityEngine.Object.Destroy(collider);
            }
        }
    }
}
