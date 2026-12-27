using PoseKnight.Editor.ArtBuilder.Meshes;
using PoseKnight.Presentation.World.Effects;
using UnityEngine;
using UnityEngine.Rendering;

namespace PoseKnight.Editor.ArtBuilder.Assets
{
    /// <summary>Weapons, projectiles and effects. Both art sets use them.</summary>
    public sealed class SharedArt
    {
        private const float SplinterSeconds = 0.45f;
        private const float StarSeconds = 0.14f;
        private const float ArrowScale = 1.6f;

        private readonly MaterialLibrary _materials;
        private readonly Mesh _splinter;
        private readonly Mesh _star;

        public SharedArt(AssetFolder art, AssetFolder prefabs, MaterialLibrary materials)
        {
            _materials = materials;
            AssetFolder weapons = art.Inside("Weapons");
            Sword = weapons.Save(WeaponMeshes.Sword(), "Sword.asset");
            Shield = weapons.Save(WeaponMeshes.Shield(), "Shield.asset");
            Bow = weapons.Save(WeaponMeshes.Bow(), "Bow.asset");
            Mesh arrow = weapons.Save(WeaponMeshes.Arrow(), "Arrow.asset");
            Mesh bolt = weapons.Save(WeaponMeshes.Bolt(), "Bolt.asset");
            AssetFolder effects = art.Inside("Effects");
            _splinter = effects.Save(WeaponMeshes.Splinter(), "Splinter.asset");
            _star = effects.Save(WeaponMeshes.Star(), "Star.asset");

            AssetFolder projectiles = prefabs.Inside("Weapons");
            Arrow = projectiles.SavePrefab(BuildArrow(arrow)).gameObject;
            Bolt = projectiles.SavePrefab(BuildBolt(bolt)).gameObject;
            AssetFolder hits = prefabs.Inside("Effects");
            SwordHit = hits.SavePrefab(Burst("SwordHit", 18, 1f, Palette.Vermilion, Palette.White, Palette.Gold));
            ShieldHit = hits.SavePrefab(Burst("ShieldHit", 16, 0.9f, Palette.Azurite, Palette.White, Palette.Spell));
            ArrowHit = hits.SavePrefab(Burst("ArrowHit", 16, 0.8f, Palette.Malachite, Palette.White, Palette.Gold));
            KnightHit = hits.SavePrefab(Burst("KnightHit", 14, 1.1f, Palette.Vermilion, Palette.Madder));
        }

        public Mesh Sword { get; }

        public Mesh Shield { get; }

        public Mesh Bow { get; }

        public GameObject Arrow { get; }

        public GameObject Bolt { get; }

        public ParticleSystem SwordHit { get; }

        public ParticleSystem ShieldHit { get; }

        public ParticleSystem ArrowHit { get; }

        public ParticleSystem KnightHit { get; }

        public static Transform Model(string name, Mesh mesh, Material material, Transform parent = null)
        {
            var model = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            model.GetComponent<MeshFilter>().sharedMesh = mesh;
            model.GetComponent<MeshRenderer>().sharedMaterial = material;
            model.transform.SetParent(parent, false);
            return model.transform;
        }

        private Transform BuildArrow(Mesh mesh)
        {
            var root = new GameObject("Arrow").transform;
            Transform shaft = Model("Shaft", mesh, _materials.Solid, root);
            shaft.localScale = Vector3.one * ArrowScale;
            AddWake(root, 0.05f, Palette.White, Palette.Gold);
            return root;
        }

        private Transform BuildBolt(Mesh mesh)
        {
            var root = new GameObject("Bolt").transform;
            Transform star = Model("Star", mesh, _materials.Glowing, root);
            star.gameObject.AddComponent<Spin>();
            AddWake(root, 0.2f, Palette.Spell, Palette.White);
            return root;
        }

        /// <summary>Splinters that stay behind and show which way something came.</summary>
        private void AddWake(Transform root, float radius, params Color[] colors)
        {
            ParticleSystem wake = Particles("Wake", root, _splinter, colors);
            ParticleSystem.MainModule main = wake.main;
            main.loop = true;
            main.playOnAwake = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = 0.3f;
            main.startSpeed = 0.6f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.24f);
            ParticleSystem.EmissionModule emission = wake.emission;
            emission.rateOverTime = 45f;
            ParticleSystem.ShapeModule shape = wake.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = radius;
        }

        private ParticleSystem Burst(string name, short count, float size, params Color[] colors)
        {
            ParticleSystem star = Particles(name, null, _star, Palette.White);
            ParticleSystem.MainModule flash = star.main;
            flash.startLifetime = StarSeconds;
            flash.startSpeed = 0f;
            flash.startSize = 0.8f * size;
            flash.startRotationX = 0f;
            flash.startRotationY = 0f;
            star.emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 1) });
            star.GetComponent<ParticleSystemRenderer>().alignment = ParticleSystemRenderSpace.View;
            ParticleSystem.SizeOverLifetimeModule pop = star.sizeOverLifetime;
            pop.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
                new Keyframe(0f, 0.35f), new Keyframe(0.35f, 1f), new Keyframe(1f, 0.6f)));

            ParticleSystem splinters = Particles("Splinters", star.transform, _splinter, colors);
            ParticleSystem.MainModule main = splinters.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(SplinterSeconds * 0.7f, SplinterSeconds * 1.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 8f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.14f * size, 0.34f * size);
            main.gravityModifier = 1.6f;
            splinters.emission.SetBursts(new[] { new ParticleSystem.Burst(0f, count) });
            ParticleSystem.ShapeModule shape = splinters.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.15f;
            return star;
        }

        private ParticleSystem Particles(string name, Transform parent, Mesh mesh, params Color[] colors)
        {
            var particles = new GameObject(name, typeof(ParticleSystem)).GetComponent<ParticleSystem>();
            particles.transform.SetParent(parent, false);
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = particles.main;
            main.duration = 1f;
            main.loop = false;
            main.playOnAwake = false;
            main.maxParticles = 48;
            main.startRotation3D = true;
            var anyAngle = new ParticleSystem.MinMaxCurve(-Mathf.PI, Mathf.PI);
            main.startRotationX = anyAngle;
            main.startRotationY = anyAngle;
            main.startRotationZ = anyAngle;
            main.startColor = new ParticleSystem.MinMaxGradient(Steps(colors))
            {
                mode = ParticleSystemGradientMode.RandomColor
            };

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 0f;
            ParticleSystem.ShapeModule shape = particles.shape;
            shape.radius = 0.01f;

            // Pigments do not fade, so things that go away get smaller instead.
            ParticleSystem.SizeOverLifetimeModule size = particles.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
                new Keyframe(0f, 1f, 0f, 0f), new Keyframe(1f, 0f, -2f, 0f)));

            ParticleSystem.RotationOverLifetimeModule rotation = particles.rotationOverLifetime;
            rotation.enabled = mesh == _splinter;
            rotation.separateAxes = true;
            rotation.x = new ParticleSystem.MinMaxCurve(-9f, 9f);
            rotation.y = new ParticleSystem.MinMaxCurve(-9f, 9f);
            rotation.z = new ParticleSystem.MinMaxCurve(-9f, 9f);

            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Mesh;
            renderer.mesh = mesh;
            renderer.sharedMaterial = _materials.Flat;
            renderer.enableGPUInstancing = false;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return particles;
        }

        private static Gradient Steps(Color[] colors)
        {
            var keys = new GradientColorKey[colors.Length];
            for (int i = 0; i < colors.Length; i++)
            {
                keys[i] = new GradientColorKey(colors[i], (i + 1f) / colors.Length);
            }

            var steps = new Gradient { mode = GradientMode.Fixed };
            steps.SetKeys(keys, new[] { new GradientAlphaKey(1f, 1f) });
            return steps;
        }
    }
}
