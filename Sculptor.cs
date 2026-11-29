using System.Numerics;
using Raylib_cs;

namespace KachiKoshi;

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
