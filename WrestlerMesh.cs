using System.Numerics;
using Raylib_cs;

namespace KachiKoshi;

// Rigid skinning: each surface is authored in its Bepu body's local frame.
// Left/right limbs share geometry; the solver supplies their individual transforms.
sealed class WrestlerMesh : IDisposable
{
    readonly Wrestler wrestler;
    readonly Dictionary<BodyPart, Mesh> meshes = new();
    readonly Material material = Raylib.LoadMaterialDefault();

    public WrestlerMesh(Wrestler wrestler, Color belt, Color skin)
    {
        this.wrestler = wrestler;
        foreach (var part in wrestler.Parts)
            if (!meshes.ContainsKey(part.Kind))
                meshes.Add(part.Kind, Sculpt(part, belt, skin));
    }

    public void Draw(PracticeScene scene)
    {
        foreach (var part in wrestler.Parts)
        {
            var pose = scene.Pose(part);
            var transform = Matrix4x4.CreateFromQuaternion(pose.Orientation);
            transform.Translation = pose.Position;
            Raylib.DrawMesh(meshes[part.Kind], material, Matrix4x4.Transpose(transform));
        }
    }

    public void Dispose()
    {
        foreach (var mesh in meshes.Values) Raylib.UnloadMesh(mesh);
        Raylib.UnloadMaterial(material);
    }

    static Mesh Sculpt(Segment part, Color belt, Color skin)
    {
        var mesh = new Sculptor();
        float r = part.Size.X, end = part.Size.Y / 2;
        var hair = new Color(47, 41, 40, 255);
        var wrap = new Color(245, 231, 203, 255);
        var palm = new Color(244, 181, 150, 255);
        switch (part.Kind)
        {
            case BodyPart.Pelvis:
                // Wound mawashi with a tucked knot on the small of the back (+Z).
                mesh.Loft(belt, new(-end, .19f, .16f), new(-.085f, .31f, .21f),
                    new(.08f, .32f, .22f), new(end, .29f, .20f));
                mesh.Loft(belt, new(.025f, .315f, .215f), new(.043f, .327f, .225f),
                    new(.070f, .318f, .218f));
                mesh.Loft(belt, new(-.075f, .05f, .039f, .218f),
                    new(.042f, .11f, .064f, .209f), new(.10f, .072f, .037f, .202f));
                break;
            case BodyPart.Chest:
                mesh.Loft(skin, new(-.29f, .22f, .19f), new(-.21f, .31f, .26f, -.02f),
                    new(-.09f, .352f, .302f, -.028f), new(.045f, .34f, .285f),
                    new(.16f, .36f, .24f), new(.23f, .30f, .20f), new(.32f, .115f, .124f));
                break;
            case BodyPart.Head:
                mesh.Loft(skin, new(-.19f, .085f, .091f), new(-.13f, .132f, .134f, -.015f),
                    new(-.035f, .157f, .158f), new(.071f, .15f, .155f), new(.13f, .125f, .132f));
                mesh.Loft(skin, new(-.065f, .034f, .027f, -.15f),
                    new(-.027f, .038f, .039f, -.149f), new(.017f, .017f, .016f, -.15f));
                foreach (int side in new[] { -1, 1 })
                {
                    float x = side * .061f;
                    mesh.Loft(hair, new(.003f, .036f, .013f, -.139f, x),
                        new(.020f, .039f, .018f, -.14f, x));
                }
                mesh.Loft(hair, new(-.057f, .112f, .085f, .077f), new(.048f, .157f, .151f, .012f),
                    new(.09f, .158f, .159f),
                    new(.162f, .122f, .125f), new(.19f, .065f, .078f, .018f));
                mesh.Loft(hair, new(.173f, .040f, .04f, .036f), new(.209f, .043f, .05f, .045f),
                    new(.224f, .085f, .081f, .024f), new(.251f, .065f, .062f, .009f));
                break;
            case BodyPart.Thigh:
            case BodyPart.Shin:
            case BodyPart.UpperArm:
                // In the bind pose +Y is the hip, knee or shoulder, respectively.
                float bulge = part.Kind == BodyPart.Shin ? end * .22f : end * .59f;
                mesh.Loft(skin, new(-end - r * .65f, r * .43f, r * .45f),
                    new(-end, r * .82f, r * .86f), new(-end * .39f, r * .85f, r * .89f),
                    new(bulge, r * 1.09f, r * 1.04f), new(end, r, r),
                    new(end + r * .76f, r * .46f, r * .45f));
                break;
            case BodyPart.Forearm:
                // PalmIndex scores the +Y cap. The wrist narrows just before it.
                mesh.Loft(skin, new(-end - .058f, .045f, .045f), new(-end, r, r),
                    new(-end * .44f, .097f, .089f), new(end - .049f, .064f, .061f));
                mesh.Loft(wrap, new(end - .058f, .067f, .065f), new(end - .015f, .067f, .063f));
                mesh.Loft(belt, new(end - .044f, .068f, .066f), new(end - .027f, .068f, .065f));
                mesh.Loft(palm, new(end - .022f, .064f, .060f), new(end + .016f, .095f, .080f),
                    new(end + .057f, .085f, .050f));
                for (int finger = 0; finger < 4; finger++)
                {
                    float x = (finger - 1.5f) * .039f;
                    mesh.Loft(palm, new(end + .038f, .025f, .044f, 0, x),
                        new(end + r - MathF.Abs(x) * .2f, .016f, .033f, .006f, x));
                }
                break;
            case BodyPart.Foot:
                // A broad, nearly rectangular sole follows the box's contact plane.
                float halfWidth = part.Size.X / 2, halfLength = part.Size.Z / 2;
                mesh.RoundBoxLoft(new Color(170, 103, 80, 255), new(-end, halfWidth, halfLength),
                    new(-end + .024f, halfWidth, halfLength));
                mesh.RoundBoxLoft(skin, new(-end + .024f, halfWidth, halfLength),
                    new(-.001f, halfWidth * .96f, halfLength * .88f, .017f),
                    new(.028f, .105f, .16f, .037f), new(end, .080f, .095f, .082f));
                for (int toe = -2; toe <= 2; toe++)
                {
                    float x = toe * .045f;
                    mesh.Loft(skin, new(-end + .022f, .024f, .039f, -.174f, x),
                        new(-.018f, .023f, .038f, -.174f, x), new(-.006f, .017f, .026f, -.168f, x));
                }
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(part), part.Kind, "Missing wrestler mesh");
        }
        return mesh.Upload();
    }

    // Cross sections from bottom to top; Z shifts the profile toward the face or back.
    readonly record struct Ring(float Y, float Width, float Depth, float Z = 0, float X = 0)
    {
        public Vector3 Center => new(X, Y, Z);
        public Vector3 Point(Vector2 outline) => Center + new Vector3(Width * outline.X, 0, Depth * outline.Y);
    }

    sealed class Sculptor
    {
        const int Sides = 16;
        static readonly Vector3 Light = Vector3.Normalize(new(-.45f, .85f, .40f));
        readonly List<Vector3> vertices = new();
        readonly List<Color> colors = new();

        public void Loft(Color color, params Ring[] rings) => JoinRings(color, rings, 1);
        public void RoundBoxLoft(Color color, params Ring[] rings) => JoinRings(color, rings, .28f);

        void JoinRings(Color color, Ring[] rings, float exponent)
        {
            Vector2 Outline(int i)
            {
                // Offset by half a facet for flat ends on the toes and heel.
                float angle = (i + .5f) * MathF.Tau / Sides;
                float Shape(float v) => MathF.CopySign(MathF.Pow(MathF.Abs(v) / MathF.Cos(MathF.PI / Sides), exponent), v);
                return new(Shape(MathF.Cos(angle)), Shape(MathF.Sin(angle)));
            }
            for (int i = 0; i < Sides; i++)
            {
                var a = Outline(i);
                var b = Outline((i + 1) % Sides);
                Triangle(rings[0].Center, rings[0].Point(a), rings[0].Point(b), color);
                for (int j = 1; j < rings.Length; j++)
                {
                    var lower = rings[j - 1];
                    var upper = rings[j];
                    Triangle(lower.Point(a), upper.Point(a), upper.Point(b), color);
                    Triangle(lower.Point(a), upper.Point(b), lower.Point(b), color);
                }
                Triangle(rings[^1].Center, rings[^1].Point(b), rings[^1].Point(a), color);
            }
        }

        void Triangle(Vector3 a, Vector3 b, Vector3 c, Color color)
        {
            var normal = Vector3.Normalize(Vector3.Cross(b - a, c - a));
            float light = .81f + .19f * Vector3.Dot(normal, Light);
            var shade = new Color((byte)(color.R * light), (byte)(color.G * light), (byte)(color.B * light), color.A);
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            colors.Add(shade);
            colors.Add(shade);
            colors.Add(shade);
        }

        public Mesh Upload()
        {
            var mesh = new Mesh(vertices.Count, vertices.Count / 3);
            mesh.AllocVertices();
            mesh.AllocColors();
            vertices.CopyTo(mesh.VerticesAs<Vector3>());
            colors.CopyTo(mesh.ColorsAs<Color>());
            Raylib.UploadMesh(ref mesh, false);
            return mesh;
        }
    }
}
